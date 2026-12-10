using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SkyTrainAuthor
{
    public static void Build()
    {
        const string path = "Assets/Scenes/EasternWaterfront.unity";
        var scene = EditorSceneManager.OpenScene(path);
        var rails = GameObject.Find("SkyTrain running rails and reaction plates - inferred").GetComponent<MeshFilter>();
        var vertices = rails.sharedMesh.vertices;
        if (vertices.Length != 54296) throw new System.Exception("Review changed rail sweep topology");
        var stadium = GameObject.Find("Stadium station - regular service island").transform.position;
        var island = GameObject.Find("Main Street island - inferred");
        var main = island.transform.position;
        bool exists = GameObject.Find("SkyTrain") != null;
        var root = new GameObject("SkyTrain");
        var east = Read(40200);
        var west = Read(16080);
        foreach (bool outbound in new[] {true,false})
        {
            var train = new GameObject(outbound ? "Outbound" : "Inbound").AddComponent<SkyTrainService>();
            train.transform.SetParent(root.transform);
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
                var edge = GameObject.CreatePrimitive(PrimitiveType.Cube);
                edge.name = "Main Street boarding edge - provisional";
                edge.transform.SetParent(root.transform);
                edge.transform.rotation = Quaternion.LookRotation(b-a);
                edge.transform.position = (a+b)/2 + edge.transform.right * (outbound ? -1.82f : 1.82f) - Vector3.up*.08f;
                edge.transform.localScale = new Vector3(.76f,.16f,4.08f);
                edge.GetComponent<Renderer>().sharedMaterial = island.GetComponent<Renderer>().sharedMaterial;
            }
        }
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Data/SkyTrain.prefab");
        Object.DestroyImmediate(root);
        if (!exists)
        {
            PrefabUtility.InstantiatePrefab(prefab);
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Scene save failed");
        }
        EditorSceneManager.OpenScene(path);
        Verify();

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

    static void Verify()
    {
        var trains = Object.FindObjectsByType<SkyTrainService>(FindObjectsSortMode.None);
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
