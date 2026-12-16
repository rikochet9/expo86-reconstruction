using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class AirPlazaSteelAuthor
{
    internal const string PrefabPath = "Assets/Data/AirPlaza/PeruAndSriLanka.prefab";
    internal const string GroupName = "Combined steelwork";
    const string MeshPath = "Assets/Data/AirPlaza/Air Plaza steelwork.asset";
    const float RoofSectionSize = 6f;

    internal static MeshRenderer[] Sources(Transform plaza) => plaza.GetComponentsInChildren<MeshRenderer>(true)
        .Where(renderer => renderer.name == "Steel member").ToArray();

    [MenuItem("Tools/Expo 86/Rebuild Air Plaza Steelwork")]
    public static void Rebuild()
    {
        var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var plaza = prefab.transform.Find("Air Plaza");
            if (!plaza) throw new InvalidOperationException("The Air Plaza group is missing from the prefab.");
            var sources = Sources(plaza);
            if (sources.Length == 0) throw new InvalidOperationException("Air Plaza has no authored steel members.");
            var groups = sources.GroupBy(renderer => Section(plaza, renderer.transform))
                .OrderBy(group => group.Key, StringComparer.Ordinal).ToArray();
            var assetMeshes = AssetDatabase.LoadAllAssetsAtPath(MeshPath).OfType<Mesh>().ToDictionary(mesh => mesh.name);
            var usedMeshes = new HashSet<Mesh>();

            var generated = plaza.Find(GroupName);
            if (!generated)
            {
                generated = new GameObject(GroupName).transform;
                generated.SetParent(plaza, false);
            }
            var existing = generated.Cast<Transform>().ToDictionary(child => child.name);

            foreach (var group in groups)
            {
                var members = group.ToArray();
                ValidateMembers(members);
                if (!existing.Remove(group.Key, out var section))
                {
                    section = new GameObject(group.Key).transform;
                    section.SetParent(generated, false);
                    section.gameObject.AddComponent<MeshFilter>();
                    section.gameObject.AddComponent<MeshRenderer>();
                }
                section.SetLocalPositionAndRotation(plaza.InverseTransformPoint(members[0].transform.position), Quaternion.identity);
                section.localScale = Vector3.one;
                var mesh = CreateSectionMesh(section, members, out var materials);
                mesh = SaveMesh(mesh, assetMeshes);
                usedMeshes.Add(mesh);
                section.GetComponent<MeshFilter>().sharedMesh = mesh;
                Configure(section.GetComponent<MeshRenderer>(), members[0], materials);
            }

            foreach (var orphan in existing.Values) UnityEngine.Object.DestroyImmediate(orphan.gameObject);
            foreach (var member in sources) member.enabled = false;

            if (!PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath))
                throw new InvalidOperationException("Could not save the combined Air Plaza steelwork.");

            var main = AssetDatabase.LoadMainAssetAtPath(MeshPath);
            foreach (var unused in assetMeshes.Values.Where(mesh => mesh != main && !usedMeshes.Contains(mesh)))
                UnityEngine.Object.DestroyImmediate(unused, true);
            AssetDatabase.SaveAssets();
            Debug.Log($"AIR_PLAZA_STEEL built sourceRenderers={sources.Length} sectionRenderers={groups.Length}");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefab);
        }
    }

    static string Section(Transform plaza, Transform member)
    {
        if (member.parent == plaza)
        {
            var center = member.localPosition;
            return $"Roof section {Mathf.FloorToInt(center.x / RoofSectionSize)}, {Mathf.FloorToInt(center.z / RoofSectionSize)}";
        }
        if (member.parent.parent == plaza && member.parent.name.StartsWith("Tower ", StringComparison.Ordinal))
            return member.parent.name + " steelwork";
        throw new InvalidOperationException($"Unexpected Air Plaza steel hierarchy below {member.parent.name}.");
    }

    static void ValidateMembers(MeshRenderer[] members)
    {
        var sample = members[0];
        foreach (var member in members)
        {
            var filter = member.GetComponent<MeshFilter>();
            var mesh = filter ? filter.sharedMesh : null;
            var material = member.sharedMaterial;
            if (!mesh || !mesh.isReadable || mesh.subMeshCount != 1 || mesh.GetTopology(0) != MeshTopology.Triangles ||
                member.sharedMaterials.Length != 1 || !material || material.renderQueue >= 2501 ||
                member.HasPropertyBlock() || member.additionalVertexStreams || member.lightmapIndex >= 0 ||
                member.shadowCastingMode != sample.shadowCastingMode || member.receiveShadows != sample.receiveShadows ||
                member.lightProbeUsage != sample.lightProbeUsage || member.reflectionProbeUsage != sample.reflectionProbeUsage ||
                member.motionVectorGenerationMode != sample.motionVectorGenerationMode || member.probeAnchor != sample.probeAnchor ||
                member.allowOcclusionWhenDynamic != sample.allowOcclusionWhenDynamic ||
                member.rendererPriority != sample.rendererPriority || member.renderingLayerMask != sample.renderingLayerMask ||
                member.sortingLayerID != sample.sortingLayerID || member.sortingOrder != sample.sortingOrder ||
                member.gameObject.layer != sample.gameObject.layer)
                throw new InvalidOperationException($"An Air Plaza steel member has unsupported render settings in {member.transform.parent.name}.");
        }
    }

    static Mesh CreateSectionMesh(Transform section, MeshRenderer[] members, out Material[] materials)
    {
        var surfaces = members.GroupBy(renderer => renderer.sharedMaterial)
            .OrderBy(group => AssetDatabase.GetAssetPath(group.Key), StringComparer.Ordinal).ToArray();
        materials = surfaces.Select(group => group.Key).ToArray();
        var sections = new List<Mesh>();
        try
        {
            foreach (var surface in surfaces)
            {
                var mesh = new Mesh();
                sections.Add(mesh);
                mesh.CombineMeshes(surface.Select(renderer => new CombineInstance
                {
                    mesh = renderer.GetComponent<MeshFilter>().sharedMesh,
                    transform = section.worldToLocalMatrix * renderer.transform.localToWorldMatrix
                }).ToArray(), true, true);
            }
            var combined = new Mesh { name = section.name };
            combined.CombineMeshes(sections.Select(mesh => new CombineInstance { mesh = mesh }).ToArray(), false, false);
            combined.RecalculateBounds();
            return combined;
        }
        finally
        {
            foreach (var mesh in sections) UnityEngine.Object.DestroyImmediate(mesh);
        }
    }

    static Mesh SaveMesh(Mesh mesh, Dictionary<string, Mesh> existing)
    {
        if (existing.TryGetValue(mesh.name, out var asset))
        {
            EditorUtility.CopySerialized(mesh, asset);
            EditorUtility.SetDirty(asset);
            UnityEngine.Object.DestroyImmediate(mesh);
            return asset;
        }
        if (AssetDatabase.LoadMainAssetAtPath(MeshPath)) AssetDatabase.AddObjectToAsset(mesh, MeshPath);
        else AssetDatabase.CreateAsset(mesh, MeshPath);
        return mesh;
    }

    static void Configure(MeshRenderer renderer, MeshRenderer sample, Material[] materials)
    {
        renderer.gameObject.layer = sample.gameObject.layer;
        // The original members are already in the bake. New sections can be
        // occluded against that data as dynamic occludees.
        GameObjectUtility.SetStaticEditorFlags(renderer.gameObject, StaticEditorFlags.BatchingStatic);
        renderer.sharedMaterials = materials;
        renderer.shadowCastingMode = sample.shadowCastingMode;
        renderer.receiveShadows = sample.receiveShadows;
        renderer.allowOcclusionWhenDynamic = true;
        renderer.motionVectorGenerationMode = sample.motionVectorGenerationMode;
        renderer.lightProbeUsage = sample.lightProbeUsage;
        renderer.reflectionProbeUsage = sample.reflectionProbeUsage;
        renderer.probeAnchor = sample.probeAnchor;
        renderer.renderingLayerMask = sample.renderingLayerMask;
        renderer.rendererPriority = sample.rendererPriority;
        renderer.sortingLayerID = sample.sortingLayerID;
        renderer.sortingOrder = sample.sortingOrder;
    }
}
