using System;
using UnityEditor;
using UnityEngine;

internal static class ExpoFerryAuthor
{
    internal const string BoatPath = "Assets/Data/Fairgrounds/ExpoFerry.prefab";
    private const string BroadBoatPath = "Assets/Data/Fairgrounds/ExpoBroadFerryStudy.prefab";
    internal const string FleetPath = "Assets/Data/Fairgrounds/ExpoFerryFleet.prefab";
    private const string TransitPath = "Assets/Data/Fairgrounds/CrossZoneTransit.prefab";

    internal static void SaveBoat()
    {
        TransportPrefabAuthor.InTemporaryScene(scene =>
        {
            var root = TransportPrefabAuthor.CreateObject(scene, "Expo ferry - inferred exterior");
            Material ivory = Material("CentreStructure");
            Material dark = Material("CentreBase");

            root.AddComponent<MovingFloor>();
            var hull = new Mesh { name = "Expo ferry hull" };
            Vector2[] outline = {
                new(-1.55f, -8.2f), new(1.55f, -8.2f), new(2.3f, -5.7f),
                new(2.3f, 5.15f), new(1.85f, 6.7f), new(.63f, 8.2f),
                new(-.63f, 8.2f), new(-1.85f, 6.7f), new(-2.3f, 5.15f), new(-2.3f, -5.7f)
            };
            var vertices = new Vector3[outline.Length * 2 + 2];
            var indices = new System.Collections.Generic.List<int>();
            int count = outline.Length;
            vertices[count * 2] = new Vector3(0, .78f, 0);
            vertices[count * 2 + 1] = new Vector3(0, -.56f, 0);
            for (int i = 0; i < count; i++)
            {
                var point = outline[i];
                vertices[i] = new Vector3(point.x, .78f, point.y);
                vertices[i + count] = new Vector3(point.x * .78f, -.56f, point.y * .93f);
                int j = (i + 1) % count;
                indices.AddRange(new[] { i, j, j + count, i, j + count, i + count,
                    count * 2, j, i, count * 2 + 1, i + count, j + count });
            }
            hull.vertices = vertices;
            hull.triangles = indices.ToArray();
            hull.RecalculateNormals();
            hull.RecalculateBounds();
            const string hullPath = "Assets/Data/Fairgrounds/ExpoFerryHull.asset";
            var saved = AssetDatabase.LoadAssetAtPath<Mesh>(hullPath);
            if (saved)
            {
                EditorUtility.CopySerialized(hull, saved);
                UnityEngine.Object.DestroyImmediate(hull);
            }
            else
            {
                AssetDatabase.CreateAsset(hull, hullPath);
                saved = hull;
            }
            var hullObject = TransportPrefabAuthor.CreateChild(root.transform, "Tapered hull");
            hullObject.AddComponent<MeshFilter>().sharedMesh = saved;
            hullObject.AddComponent<MeshRenderer>().sharedMaterial = ivory;
            var hullCollider = hullObject.AddComponent<MeshCollider>();
            hullCollider.sharedMesh = saved;
            hullCollider.convex = true;

            void Box(string name, Material material, Vector3 position, Vector3 size)
            {
                var part = TransportPrefabAuthor.CreateCube(root.transform, name, material, false);
                part.transform.localPosition = position;
                part.transform.localScale = size;
            }

            BuildInterior(root);
            for (int side = -1; side <= 1; side += 2)
                Box("Rub rail " + side, dark, new(side * 2.29f, .66f, -.23f), new(.1f, .14f, 10.8f));
            foreach (int end in new[] {-1, 1})
            {
                float rail = end < 0 ? -7.82f : 6.23f;
                Box("End handrail " + end, ivory, new(0, 1.76f, rail), new(2.9f, .06f, .07f));
                foreach (int side in new[] {-1, 1})
                    Box("End rail post " + end + "/" + side, ivory, new(side * 1.41f, 1.26f, rail),
                        new(.06f, .98f, .06f));
            }
            TransportPrefabAuthor.Save(root, BoatPath);
        });
    }

    [MenuItem("Expo 86/Transportation/Update Ferry Interior")]
    internal static void UpdateInterior()
    {
        var root = PrefabUtility.LoadPrefabContents(BoatPath);
        try
        {
            BuildInterior(root);
            if (!PrefabUtility.SaveAsPrefabAsset(root, BoatPath, out bool success) || !success)
                throw new InvalidOperationException("Ferry interior save failed.");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static void BuildInterior(GameObject root)
    {
        // Remove only the superseded single solid cabin and its visual proxies.
        var solid = root.GetComponent<BoxCollider>();
        if (solid) UnityEngine.Object.DestroyImmediate(solid);
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            var child = root.transform.GetChild(i);
            string name = child.name;
            if (name == "Passenger cabin" || name == "Cabin lower sides" ||
                name == "Cabin glazing" || name == "Light cabin roof" ||
                name.StartsWith("Window post ", StringComparison.Ordinal) ||
                name.StartsWith("Wheelhouse front pane ", StringComparison.Ordinal))
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        }

        var cabin = TransportPrefabAuthor.CreateChild(root.transform, "Passenger cabin").transform;
        var ivory = Material("CentreStructure");
        var bench = Material("CentreBase");
        var glass = AssetDatabase.LoadAssetAtPath<Material>("Assets/Data/Monorail/Shell Transit glass.mat");
        if (!glass) throw new InvalidOperationException("Missing ferry glazing material.");

        void Part(string name, Material material, Vector3 centre, Vector3 size, bool collision = true)
        {
            var item = TransportPrefabAuthor.CreateCube(cabin, name, material, collision);
            item.transform.localPosition = centre;
            item.transform.localScale = size;
        }

        Part("Cabin roof", ivory, new(0, 2.85f, -.22f), new(3.93f, .22f, 11.12f));
        for (int side = -1; side <= 1; side += 2)
        {
            float wall = side * 1.75f;
            Part("Lower wall " + side, ivory, new(wall, 1.12f, -.22f), new(.1f, .68f, 10.9f));
            Part("Window band " + side, glass, new(wall, 2.03f, -.22f), new(.035f, 1.14f, 10.9f));
            Part("Upper rail " + side, ivory, new(wall, 2.66f, -.22f), new(.12f, .12f, 10.9f));
            for (int bay = 0; bay < 10; bay++)
                Part($"Window post {side}/{bay}", ivory,
                    new(wall, 2.03f, -5.59f + bay * 1.194f), new(.12f, 1.14f, .105f), false);
            foreach (int section in new[] {-1, 1})
            {
                Part($"Bench base {side}/{section}", ivory,
                    new(side * 1.34f, .978f, section * 2.42f - .22f), new(.47f, .395f, 4.17f));
                Part($"Bench cushion {side}/{section}", bench,
                    new(side * 1.34f, 1.216f, section * 2.42f - .22f), new(.54f, .08f, 4.25f));
                Part($"Bench back {side}/{section}", bench,
                    new(side * 1.60f, 1.44f, section * 2.42f - .22f), new(.11f, .38f, 4.25f));
            }
        }
        foreach (int end in new[] {-1, 1})
        {
            float z = end * 5.4f - .22f;
            foreach (int side in new[] {-1, 1})
            {
                Part($"End lower panel {end}/{side}", ivory, new(side * 1.19f, 1.12f, z),
                    new(1.22f, .68f, .10f));
                Part($"End window {end}/{side}", glass, new(side * 1.19f, 2.03f, z),
                    new(1.22f, 1.14f, .05f));
                Part($"Door jamb {end}/{side}", ivory, new(side * .60f, 1.76f, z),
                    new(.08f, 1.96f, .12f));
            }
            Part("Door header " + end, ivory, new(0, 2.67f, z), new(3.6f, .14f, .12f));
        }
    }

    internal static void SaveFleet()
    {
        TransportPrefabAuthor.InTemporaryScene(scene =>
        {
            var root = TransportPrefabAuthor.CreateObject(scene, "ExpoFerryFleet");
            var boat = AssetDatabase.LoadAssetAtPath<GameObject>(BoatPath);
            var broadBoat = AssetDatabase.LoadAssetAtPath<GameObject>(BroadBoatPath);
            if (!boat || !broadBoat) throw new InvalidOperationException("Missing a ferry fleet source prefab.");
            var ferries = new Transform[ExpoFerryFleet.AuthoredFleetSize];
            for (int i = 0; i < ferries.Length; i++)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(i % 2 == 0 ? broadBoat : boat, scene);
                instance.name = $"Expo ferry {i + 1}";
                ferries[i] = instance.transform;
                instance.transform.SetParent(root.transform, false);
            }
            root.AddComponent<ExpoFerryFleet>().SetFleet(ferries);
            PrefabUtility.SaveAsPrefabAsset(root, FleetPath, out bool success);
            if (!success) throw new InvalidOperationException("Fleet prefab save failed.");
        });

        var transit = PrefabUtility.LoadPrefabContents(TransitPath);
        try
        {
            if (transit.transform.Find("ExpoFerryFleet") || transit.transform.Find("Expo ferry fleet")) return;
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(FleetPath), transit.transform);
            PrefabUtility.SaveAsPrefabAsset(transit, TransitPath, out bool success);
            if (!success) throw new InvalidOperationException("Ferry fleet integration failed.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(transit);
        }
        AssetDatabase.SaveAssets();
    }

    private static Material Material(string name) =>
        AssetDatabase.LoadAssetAtPath<Material>($"Assets/Waterfront/{name}.mat");
}

