using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class Highway86VehicleLodAuthor
{
    const string PrefabPath = "Assets/Data/Highway86/Highway86.prefab";
    const string MeshPath = "Assets/Data/Highway86/Highway86VehicleLods.asset";
    const string VehicleRootName = "Vehicles - approximate placement";
    const string ClusterPrefix = "Vehicle LOD - ";
    const string ProxyName = "Distant meshes";
    const float CellSize = 16f;
    const float ReferenceDistance = 40f;
    const float CameraHalfFovTangent = 0.57735027f;
    const int MainPartsPerVehicle = 8;
    const int DistantPartTriangleTarget = 32;
    const string DisplayShader = "Expo86/Faceted metal";

    readonly struct Surface : IEquatable<Surface>
    {
        public readonly Material Material;
        public readonly int Layer;
        public readonly uint RenderingLayers;
        public readonly ShadowCastingMode Shadows;
        public readonly bool ReceiveShadows;

        public Surface(MeshRenderer renderer, Material material)
        {
            Material = material;
            Layer = renderer.gameObject.layer;
            RenderingLayers = renderer.renderingLayerMask;
            Shadows = renderer.shadowCastingMode;
            ReceiveShadows = renderer.receiveShadows;
        }

        public bool Equals(Surface other) =>
            Material == other.Material && Layer == other.Layer && RenderingLayers == other.RenderingLayers &&
            Shadows == other.Shadows && ReceiveShadows == other.ReceiveShadows;

        public override bool Equals(object obj) => obj is Surface other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Material, Layer, RenderingLayers, Shadows, ReceiveShadows);
    }

    [MenuItem("Tools/Expo 86/Rebuild Highway 86 Vehicle LODs")]
    public static void Rebuild()
    {
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var simplifiedParts = new Dictionary<Mesh, Mesh>();
        try
        {
            var vehicles = root.GetComponentsInChildren<Transform>(true)
                .Single(t => t.name == VehicleRootName);
            var oldClusters = vehicles.Cast<Transform>()
                .Where(t => t.name.StartsWith(ClusterPrefix, StringComparison.Ordinal))
                .ToDictionary(t => t.name);
            var placed = vehicles.Cast<Transform>().Where(t => !oldClusters.ContainsKey(t.name))
                .Concat(oldClusters.Values.SelectMany(t => t.Cast<Transform>().Where(c => c.name != ProxyName)))
                .Where(t => t.gameObject.activeSelf).ToArray();
            if (placed.Length == 0) throw new InvalidOperationException("No Highway 86 display vehicles found.");
            if (placed.Any(t => t.GetComponentsInChildren<MonoBehaviour>(true).Any(b => !b || !(b is PavilionIdentity)) ||
                                t.GetComponentInChildren<Rigidbody>(true) || t.GetComponentInChildren<Animator>(true) ||
                                t.GetComponentInChildren<Animation>(true)))
                throw new InvalidOperationException("The Highway 86 display group contains unverified moving or scripted objects.");

            var oldMeshes = AssetDatabase.LoadAllAssetsAtPath(MeshPath).OfType<Mesh>().ToDictionary(m => m.name);
            var usedMeshes = new HashSet<Mesh>();
            int nearRenderers = 0, farRenderers = 0, nearTris = 0, farTris = 0, groups = 0;
            foreach (var cell in placed.GroupBy(t => Cell(vehicles.InverseTransformPoint(t.position)))
                         .OrderBy(g => g.Key.x).ThenBy(g => g.Key.y))
            {
                string name = $"{ClusterPrefix}{cell.Key.x}, {cell.Key.y}";
                var near = cell.SelectMany(v => v.GetComponentsInChildren<MeshRenderer>(false))
                    .Where(r => r.enabled).ToArray();
                var parts = cell.SelectMany(v => v.GetComponentsInChildren<MeshRenderer>(false)
                    .Where(r => r.enabled && r.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh)
                    .OrderByDescending(PartSize).Take(MainPartsPerVehicle)).ToArray();
                var meshSpace = oldClusters.TryGetValue(name, out var existing) ? existing : vehicles;
                var surfaces = CollectSurfaces(meshSpace, parts, simplifiedParts);
                int nearSlots = near.Sum(r => r.sharedMaterials.Length);
                if (surfaces.Count == 0 || surfaces.Count * 2 > nearSlots ||
                    near.Any(r => !r.TryGetComponent<MeshFilter>(out var filter) || !filter.sharedMesh))
                {
                    foreach (var vehicle in cell)
                        if (vehicle.parent != vehicles) vehicle.SetParent(vehicles, true);
                    continue;
                }
                if (!oldClusters.Remove(name, out var cluster))
                {
                    cluster = new GameObject(name).transform;
                    cluster.SetParent(vehicles, false);
                }
                foreach (var vehicle in cell)
                    if (vehicle.parent != cluster) vehicle.SetParent(cluster, true);
                var proxy = cluster.Find(ProxyName);
                if (!proxy)
                {
                    proxy = new GameObject(ProxyName).transform;
                    proxy.SetParent(cluster, false);
                }
                proxy.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                proxy.localScale = Vector3.one;
                var oldParts = proxy.Cast<Transform>().ToDictionary(part => part.name);
                var far = new List<Renderer>(surfaces.Count);
                foreach (var entry in surfaces)
                {
                    string meshName = $"{name} - surface {far.Count + 1}";
                    var format = entry.Value.Sum(instance => instance.mesh.vertexCount) > ushort.MaxValue
                        ? IndexFormat.UInt32 : IndexFormat.UInt16;
                    var mesh = new Mesh { name = meshName, indexFormat = format };
                    mesh.CombineMeshes(entry.Value.ToArray(), true, true);
                    mesh.RecalculateBounds();
                    mesh = SaveMesh(mesh, oldMeshes);
                    usedMeshes.Add(mesh);
                    GameObject part;
                    if (oldParts.Remove(meshName, out var existingPart))
                    {
                        part = existingPart.gameObject;
                        existingPart.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                        existingPart.localScale = Vector3.one;
                    }
                    else
                    {
                        part = new GameObject(meshName);
                        part.transform.SetParent(proxy, false);
                        part.AddComponent<MeshFilter>();
                        part.AddComponent<MeshRenderer>();
                    }
                    part.layer = entry.Key.Layer;
                    part.GetComponent<MeshFilter>().sharedMesh = mesh;
                    var renderer = part.GetComponent<MeshRenderer>();
                    renderer.sharedMaterial = entry.Key.Material;
                    renderer.renderingLayerMask = entry.Key.RenderingLayers;
                    renderer.shadowCastingMode = entry.Key.Shadows;
                    renderer.receiveShadows = entry.Key.ReceiveShadows;
                    far.Add(renderer);
                    farTris += (int)mesh.GetIndexCount(0) / 3;
                }
                foreach (var obsoletePart in oldParts.Values)
                    UnityEngine.Object.DestroyImmediate(obsoletePart.gameObject);
                if (!cluster.TryGetComponent<LODGroup>(out var lod))
                    lod = cluster.gameObject.AddComponent<LODGroup>();
                lod.fadeMode = LODFadeMode.None;
                lod.SetLODs(new[] {new LOD(0.5f, near), new LOD(0f, far.ToArray())});
                lod.RecalculateBounds();
                float threshold = Mathf.Clamp(lod.size / (2f * ReferenceDistance * CameraHalfFovTangent), 0.01f, 0.9f);
                lod.SetLODs(new[] {new LOD(threshold, near), new LOD(0f, far.ToArray())});
                nearRenderers += near.Length;
                farRenderers += far.Count;
                nearTris += near.Sum(TriangleCount);
                groups++;
            }
            foreach (var cluster in oldClusters.Values)
            {
                foreach (var vehicle in cluster.Cast<Transform>().Where(c => c.name != ProxyName).ToArray())
                    vehicle.SetParent(vehicles, true);
                UnityEngine.Object.DestroyImmediate(cluster.gameObject);
            }
            if (groups == 0) throw new InvalidOperationException("No eligible Highway 86 vehicle clusters.");
            if (!PrefabUtility.SaveAsPrefabAsset(root, PrefabPath))
                throw new InvalidOperationException("Could not save the Highway 86 prefab.");
            var main = AssetDatabase.LoadMainAssetAtPath(MeshPath);
            foreach (var obsolete in oldMeshes.Values.Where(m => m != main && !usedMeshes.Contains(m)))
                UnityEngine.Object.DestroyImmediate(obsolete, true);
            AssetDatabase.SaveAssets();
            Debug.Log($"HIGHWAYLOD groups={groups} vehicles={placed.Length} nearRenderers={nearRenderers} farRenderers={farRenderers} nearTriangles={nearTris} farTriangles={farTris}");
        }
        finally
        {
            foreach (var pair in simplifiedParts)
                if (pair.Value != pair.Key) UnityEngine.Object.DestroyImmediate(pair.Value);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static Vector2Int Cell(Vector3 position) =>
        new Vector2Int(Mathf.FloorToInt(position.x / CellSize), Mathf.FloorToInt(position.z / CellSize));

    static float PartSize(MeshRenderer renderer)
    {
        Vector3 s = renderer.bounds.size;
        return s.x * s.y + s.y * s.z + s.z * s.x;
    }

    static int TriangleCount(MeshRenderer renderer)
    {
        var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
        int count = 0;
        for (int i = 0; i < mesh.subMeshCount; i++) count += (int)mesh.GetIndexCount(i) / 3;
        return count;
    }

    static Dictionary<Surface, List<CombineInstance>> CollectSurfaces(Transform root,
        IEnumerable<MeshRenderer> parts, Dictionary<Mesh, Mesh> simplifiedParts)
    {
        var result = new Dictionary<Surface, List<CombineInstance>>();
        foreach (var renderer in parts)
        {
            var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            var materials = renderer.sharedMaterials;
            if (!mesh.isReadable || materials.Length != mesh.subMeshCount || materials.Any(m => !m))
                return new Dictionary<Surface, List<CombineInstance>>();
            if (materials.All(material => material.shader && material.shader.name == DisplayShader))
            {
                if (!simplifiedParts.TryGetValue(mesh, out var simplified))
                {
                    simplified = Highway86LodMeshSimplifier.Simplify(mesh, DistantPartTriangleTarget);
                    simplifiedParts.Add(mesh, simplified);
                }
                mesh = simplified;
            }
            for (int i = 0; i < materials.Length; i++)
            {
                var surface = new Surface(renderer, materials[i]);
                if (!result.TryGetValue(surface, out var instances))
                {
                    instances = new List<CombineInstance>();
                    result.Add(surface, instances);
                }
                instances.Add(new CombineInstance
                {
                    mesh = mesh,
                    subMeshIndex = i,
                    transform = root.worldToLocalMatrix * renderer.localToWorldMatrix
                });
            }
        }
        return result;
    }

    static Mesh SaveMesh(Mesh mesh, Dictionary<string, Mesh> oldMeshes)
    {
        if (oldMeshes.TryGetValue(mesh.name, out var previous))
        {
            EditorUtility.CopySerialized(mesh, previous);
            EditorUtility.SetDirty(previous);
            UnityEngine.Object.DestroyImmediate(mesh);
            return previous;
        }
        if (AssetDatabase.LoadMainAssetAtPath(MeshPath))
            AssetDatabase.AddObjectToAsset(mesh, MeshPath);
        else
            AssetDatabase.CreateAsset(mesh, MeshPath);
        return mesh;
    }
}
