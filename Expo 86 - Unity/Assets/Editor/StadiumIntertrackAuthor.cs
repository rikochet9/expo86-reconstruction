using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StadiumIntertrackAuthor
{
    const string Prefab = "Assets/Data/Fairgrounds/CrossZoneTransit.prefab";
    const string MeshPath = "Assets/Data/Fairgrounds/StadiumIntertrackSlab.asset";
    const string Slab = "Stadium intertrack slab - inferred";

    public static void Build()
    {
        var root = PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            var platform = Find(root, "Stadium station - Expo shuttle platform").transform;
            var rails = Find(root, "SkyTrain running rails and reaction plates - inferred").GetComponent<MeshFilter>();
            var vertices = rails.sharedMesh.vertices;
            if (vertices.Length != 54296) throw new InvalidOperationException("Review updated Stadium rail topology.");
            var axis = platform.forward;
            var origin = platform.position;
            Vector3 RailPoint(int start, int index)
            {
                int j = start + index * 16;
                return rails.transform.TransformPoint((vertices[j] + vertices[j + 1]) * .5f);
            }

            float Station(Vector3 point) => Vector3.Dot(point - origin, axis);

            Vector3 TrackAt(int start, int count, float station)
            {
                Vector3 a = RailPoint(start, 0);
                for (int i = 1; i < count; i++)
                {
                    var b = RailPoint(start, i);
                    float lo = Station(a), hi = Station(b);
                    if (station >= lo && station <= hi) return Vector3.Lerp(a, b, Mathf.InverseLerp(lo, hi, station));
                    a = b;
                }
                throw new InvalidOperationException($"No rail section at {station} m.");
            }

            var points = new List<Vector3>();
            var indices = new List<int>();
            const int shuttleRail = 52612;
            const int shuttleSamples = 106;
            const int outboundRail = 40204;
            const int outboundSamples = 502;
            // Stop within the physical reaction plate as the platform position changes.
            float startLimit = Mathf.Max(-44, Station(RailPoint(shuttleRail, 0)) + .025f);
            float endLimit = Mathf.Min(66, Station(RailPoint(shuttleRail, shuttleSamples - 1)) - .025f);
            // Keep a continuous slab and leave the converging rail ends clear.
            for (float probe = startLimit; probe <= endLimit; probe += .25f)
            {
                var shuttle = TrackAt(shuttleRail, shuttleSamples, probe);
                var outbound = TrackAt(outboundRail, outboundSamples, probe);
                if (Vector3.Distance(shuttle, outbound) >= 2.36f) continue;
                endLimit = probe - .25f;
                break;
            }
            if (endLimit <= startLimit) throw new InvalidOperationException("Insufficient intertrack slab clearance.");
            float Width(float station) =>
                Mathf.Lerp(1.48f, .28f, Mathf.InverseLerp(endLimit - 20, endLimit, station));
            for (float start = startLimit; start < endLimit; start += 4)
            {
                float end = Mathf.Min(start + 3.975f, endLimit);
                int first = points.Count;
                foreach (float station in new[] { start, end })
                {
                    var shuttle = TrackAt(shuttleRail, shuttleSamples, station);
                    var outbound = TrackAt(outboundRail, outboundSamples, station);
                    var centre = (shuttle + outbound) * .5f;
                    var across = (outbound - shuttle).normalized;
                    float width = Mathf.Min(Width(station), Vector3.Distance(shuttle, outbound) - 2.08f);
                    if (width <= 0) throw new InvalidOperationException("Insufficient slab clearance.");
                    foreach (float y in new[] { 5.48f, 6.88f })
                    foreach (int side in new[] { -1, 1 })
                    {
                        var p = centre + across * (side * width * .5f);
                        p.y = y;
                        points.Add(rails.transform.parent.InverseTransformPoint(p));
                    }
                }

                void Face(int a, int b, int c, int d)
                {
                    foreach (int i in new[] { a, b, c, a, c, d }) indices.Add(first+i);
                }
                Face(2, 3, 7, 6);
                Face(0, 4, 5, 1);
                Face(0, 2, 6, 4);
                Face(1, 5, 7, 3);
                Face(0, 1, 3, 2);
                Face(4, 6, 7, 5);
            }

            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            bool create = !mesh;
            if (create) mesh = new Mesh { name = Slab };
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (create) AssetDatabase.CreateAsset(mesh, MeshPath);
            else EditorUtility.SetDirty(mesh);

            var existing = Array.Find(root.GetComponentsInChildren<MeshFilter>(true), m => m.name == Slab);
            if (!existing)
            {
                var slab = new GameObject(Slab, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
                slab.transform.SetParent(rails.transform.parent, false);
                existing = slab.GetComponent<MeshFilter>();
            }
            existing.sharedMesh = mesh;
            existing.GetComponent<MeshCollider>().sharedMesh = mesh;
            existing.GetComponent<MeshRenderer>().sharedMaterial =
                Find(root, "SkyTrain edge upstands and concrete beams").GetComponent<Renderer>().sharedMaterial;
            PrefabUtility.SaveAsPrefabAsset(root, Prefab);
            AssetDatabase.SaveAssets();
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        EditorSceneManager.OpenScene("Assets/Scenes/Expo86.unity");
        var saved = GameObject.Find(Slab);
        if (!saved || !saved.GetComponent<MeshCollider>().sharedMesh)
            throw new InvalidOperationException("Slab missing from playable scene.");
        Debug.Log("SLAB saved " + saved.GetComponent<Renderer>().bounds);
    }

    static GameObject Find(GameObject root, string name) =>
        Array.Find(root.GetComponentsInChildren<Transform>(true), t => t.name == name).gameObject;
}
