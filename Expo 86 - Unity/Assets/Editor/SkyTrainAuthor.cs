using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SkyTrainAuthor
{
    const string PrefabPath = "Assets/Data/SkyTrain.prefab";

    public static void Build() => TransportPrefabAuthor.InTemporaryScene(BuildPrefab);

    static void BuildPrefab(Scene temporary)
    {
        var source = EditorSceneManager.OpenPreviewScene(TransportPrefabAuthor.TrackScenePath);
        try
        {
            var root = Generate(source, temporary);
            var verificationCopy = Object.Instantiate(root, new InstantiateParameters { scene = temporary });
            try
            {
                Verify(verificationCopy);
            }
            finally
            {
                Object.DestroyImmediate(verificationCopy);
            }
            TransportPrefabAuthor.Save(root, PrefabPath);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(source);
        }
    }

    static GameObject Generate(Scene source, Scene temporary)
    {
        var rails = TransportPrefabAuthor.FindTrackObject<MeshFilter>(source,
            "SkyTrain running rails and reaction plates - inferred");
        var vertices = rails.sharedMesh.vertices;
        if (vertices.Length != 54296) throw new System.Exception("Review changed rail sweep topology");
        var stadium = TransportPrefabAuthor.FindTrackObject<Transform>(source,
            "Stadium station - regular service island").position;
        var island = TransportPrefabAuthor.FindTrackObject<Renderer>(source, "Main Street island - inferred");
        var main = island.transform.position;
        var root = TransportPrefabAuthor.CreateObject(temporary, "SkyTrain");
        var east = Read(40200);
        var west = Read(16080);
        foreach (bool outbound in new[] {true,false})
        {
            var train = TransportPrefabAuthor.CreateChild(root.transform, outbound ? "Outbound" : "Inbound")
                .AddComponent<SkyTrainService>();
            train.east = east;
            train.west = west;
            train.startsEast = outbound;
            train.cars = new[] {SkyTrainCars.Build(train.transform), SkyTrainCars.Build(train.transform)};
            train.Preview();
            var extra = Object.Instantiate(train.gameObject, root.transform).GetComponent<SkyTrainService>();
            extra.name = train.name + " 2";
            extra.initialInterstationOffset = Mathf.Abs(east.main - east.stadium) * .5f;
            extra.Preview();
            var line = outbound ? east : west;
            for (int i = -3; i <= 3; i++)
            {
                float d = line.main + i*4;
                var a = line.At(d-2);
                var b = line.At(d+2);
                var edge = TransportPrefabAuthor.CreateCube(root.transform, "Main Street boarding edge - provisional",
                    island.sharedMaterial, solid: true);
                edge.transform.rotation = Quaternion.LookRotation(b-a);
                edge.transform.position = (a+b)/2 + edge.transform.right * (outbound ? -1.82f : 1.82f) - Vector3.up*.08f;
                edge.transform.localScale = new Vector3(.76f,.16f,4.08f);
            }
        }
        return root;

        SkyTrainService.Track Read(int start)
        {
            // Each main line has two rails and a plate. Four quads per plate segment.
            var line = new SkyTrainService.Track {points = new Vector3[503], metres = new float[503]};
            float nearWest = float.MaxValue, nearEast = float.MaxValue;
            for (int i=0; i<503; i++)
            {
                int j = start + 4 + Mathf.Min(i,501)*16 + (i==502 ? 2 : 0);
                Vector3 p = rails.transform.TransformPoint((vertices[j]+vertices[j+1])*.5f);
                float blend = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-122,-42,p.x-main.x));
                p.y += .79f + .29f*blend;
                line.points[i] = p;
                if (i==0) continue;
                Vector3 a = line.points[i-1], delta = p-a;
                line.metres[i] = line.metres[i-1]+delta.magnitude;
                void Closest(Vector3 station, ref float best, ref float stop)
                {
                    float t = Mathf.Clamp01(Vector3.Dot(station-a,delta)/delta.sqrMagnitude);
                    float distance = Vector3.Distance(station,a+delta*t);
                    if (distance >= best) return;
                    best = distance;
                    stop = line.metres[i-1]+delta.magnitude*t;
                }
                Closest(stadium,ref nearWest,ref line.stadium);
                Closest(main,ref nearEast,ref line.main);
            }
            Debug.Log($"SkyTrain route {line.stadium} {line.main} {line.End} offsets {nearWest} {nearEast}");
            return line;
        }
    }

    static void Verify(GameObject root)
    {
        var trains = root.GetComponentsInChildren<SkyTrainService>();
        int regularCount = 0;
        foreach (var train in trains)
        {
            if (train.stadiumShuttle) continue;
            regularCount++;
            train.SendMessage("Awake");
            int reversals = 0, arrivals = 0;
            bool hidden = false, open = false;
            var leaf = train.cars[0].Find("Left+");
            var right = train.cars[0].Find("Right+");
            float leftZ = leaf.localPosition.z, rightZ = right.localPosition.z;
            for (int i=0; i<7200; i++)
            {
                train.Advance(.05f);
                bool stopped = leaf.localPosition.z-leftZ > .65f || right.localPosition.z-rightZ > .65f;
                if (stopped && !open) arrivals++;
                open = stopped;
                if (!train.cars[0].gameObject.activeSelf) hidden = true;
                else if (hidden) { reversals++; hidden = false; }
            }
            Debug.Log($"SkyTrain check {train.name} stops={arrivals} returns={reversals}");
            if (arrivals < 4 || reversals < 2) throw new System.Exception("Incomplete service");
        }
        if (regularCount != 4) throw new System.Exception("Missing fleet");
    }
}

internal static class TransportPrefabAuthor
{
    public const string TrackScenePath = "Assets/Scenes/Expo86.unity";

    public static void InTemporaryScene(System.Action<Scene> build)
    {
        var temporary = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            build(temporary);
        }
        finally
        {
            EditorSceneManager.CloseScene(temporary, true);
        }
    }

    public static GameObject CreateObject(Scene scene, string name)
    {
        var created = ObjectFactory.CreateGameObject(scene, HideFlags.None, name);
        if (created.scene == scene) return created;

        // The factory can fall back to the active scene for a preview destination.
        try
        {
            SceneManager.MoveGameObjectToScene(created, scene);
            return created;
        }
        catch
        {
            Object.DestroyImmediate(created);
            throw;
        }
    }

    public static GameObject CreateChild(Transform parent, string name)
    {
        var child = CreateObject(parent.gameObject.scene, name);
        child.transform.SetParent(parent, false);
        return child;
    }

    public static GameObject CreateCube(Transform parent, string name, Material material, bool solid)
    {
        var cube = CreateChild(parent, name);
        cube.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var renderer = cube.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        // Match the UV setting of a cube made with GameObject.CreatePrimitive.
        using var serializedRenderer = new SerializedObject(renderer);
        using var preserveUvs = serializedRenderer.FindProperty("m_PreserveUVs");
        preserveUvs.boolValue = true;
        serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
        if (solid) cube.AddComponent<BoxCollider>();
        return cube;
    }

    public static T FindTrackObject<T>(Scene source, string name) where T : Component
    {
        foreach (var root in source.GetRootGameObjects())
        {
            foreach (var component in root.GetComponentsInChildren<T>())
            {
                if (component.name == name) return component;
            }
        }
        throw new System.InvalidOperationException($"Missing {typeof(T).Name} on {name} in {source.path}.");
    }

    public static void Save(GameObject root, string prefabPath)
    {
        if (!AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath))
        {
            Write(root, prefabPath);
            return;
        }

        var contents = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            // Reusing authored objects avoids Unity's ambiguous name matching when
            // saving over a prefab whose generated cars and parts have repeated names.
            var update = new PrefabUpdate();
            update.Match(root, contents);
            if (update.CopyComponentValues()) Write(contents, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    static void Write(GameObject root, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(root, path, out bool success);
        if (!success) throw new System.InvalidOperationException($"Prefab save failed for {path}.");
    }

    sealed class PrefabUpdate
    {
        readonly Dictionary<Object, Object> targets = new();
        readonly List<(Component generated, Component authored)> componentPairs = new();
        bool changed;

        public void Match(GameObject generated, GameObject authored)
        {
            targets.Add(generated, authored);
            targets.Add(generated.transform, authored.transform);
            var source = generated.transform;
            var destination = authored.transform;
            if (!source.localPosition.Equals(destination.localPosition) ||
                !source.localRotation.Equals(destination.localRotation) ||
                !source.localScale.Equals(destination.localScale))
            {
                destination.SetLocalPositionAndRotation(source.localPosition, source.localRotation);
                destination.localScale = source.localScale;
                changed = true;
            }
            if (authored.activeSelf != generated.activeSelf)
            {
                authored.SetActive(generated.activeSelf);
                changed = true;
            }

            var remainingComponents = new List<Component>(authored.GetComponents<Component>());
            remainingComponents.Remove(destination);
            foreach (var component in generated.GetComponents<Component>())
            {
                if (component is Transform) continue;
                int index = remainingComponents.FindIndex(match => match && match.GetType() == component.GetType());
                var target = index < 0 ? authored.AddComponent(component.GetType()) : remainingComponents[index];
                if (index < 0) changed = true;
                else remainingComponents.RemoveAt(index);
                targets.Add(component, target);
                componentPairs.Add((component, target));
            }
            foreach (var obsolete in remainingComponents)
            {
                Object.DestroyImmediate(obsolete);
                changed = true;
            }

            var remainingChildren = new List<Transform>();
            foreach (Transform child in destination) remainingChildren.Add(child);
            foreach (Transform child in source)
            {
                int index = remainingChildren.FindIndex(match => match.name == child.name);
                var target = index < 0 ? AddChild(child, destination) : remainingChildren[index];
                if (index < 0) changed = true;
                else remainingChildren.RemoveAt(index);
                if (child.GetSiblingIndex() != target.GetSiblingIndex())
                {
                    target.SetSiblingIndex(child.GetSiblingIndex());
                    changed = true;
                }
                Match(child.gameObject, target.gameObject);
            }
            foreach (var obsolete in remainingChildren)
            {
                Object.DestroyImmediate(obsolete.gameObject);
                changed = true;
            }
        }

        static Transform AddChild(Transform generated, Transform destination)
        {
            // Create new parts in the same additive scene as the generated hierarchy.
            // The prefab contents are loaded in a preview scene, where the factory can fall back.
            var child = CreateObject(generated.gameObject.scene, generated.name);
            SceneManager.MoveGameObjectToScene(child, destination.gameObject.scene);
            child.transform.SetParent(destination, false);
            return child.transform;
        }

        public bool CopyComponentValues()
        {
            foreach (var (generated, authored) in componentPairs)
            {
                if (generated is MeshRenderer renderer && authored is MeshRenderer targetRenderer)
                {
                    if (renderer.sharedMaterial != targetRenderer.sharedMaterial)
                    {
                        targetRenderer.sharedMaterial = renderer.sharedMaterial;
                        changed = true;
                    }
                    continue;
                }
                using var source = new SerializedObject(generated);
                using var destination = new SerializedObject(authored);
                using var property = source.GetIterator();
                bool enterChildren = true;
                while (property.Next(enterChildren))
                {
                    enterChildren = false;
                    if (property.name is "m_ObjectHideFlags" or "m_CorrespondingSourceObject" or
                        "m_PrefabInstance" or "m_PrefabAsset" or "m_GameObject" or "m_Script") continue;

                    using var target = destination.FindProperty(property.propertyPath);
                    if (property.isArray && property.propertyType != SerializedPropertyType.String)
                    {
                        if (target.arraySize != property.arraySize) target.arraySize = property.arraySize;
                        enterChildren = true;
                    }
                    else if (property.propertyType == SerializedPropertyType.Generic)
                    {
                        enterChildren = true;
                    }
                    else if (property.propertyType == SerializedPropertyType.ObjectReference)
                    {
                        var reference = property.objectReferenceValue;
                        if (reference && targets.TryGetValue(reference, out var mapped)) reference = mapped;
                        if (target.objectReferenceValue != reference) target.objectReferenceValue = reference;
                    }
                    else
                    {
                        destination.CopyFromSerializedPropertyIfDifferent(property);
                    }
                }
                if (destination.ApplyModifiedPropertiesWithoutUndo()) changed = true;
            }
            return changed;
        }
    }
}
