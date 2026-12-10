using UnityEditor;
using UnityEngine;

// Provisional Mark I study. Local Y=0 is the finished floor, +Z is forward.
public static class SkyTrainCars
{
    public static Transform Build(Transform parent)
    {
        Material Shell(string name) => AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Data/Monorail/Shell " + name + ".mat");
        var white = Shell("Silver");
        var blue = Shell("Blue");
        var dark = Shell("Rubber");
        var glass = Shell("Tinted glass");
        var light = Shell("Lamp");
        var red = AssetDatabase.LoadAssetAtPath<Material>("Assets/Data/SwissPavilion/Red cladding.mat");
        var aisle = AssetDatabase.LoadAssetAtPath<Material>("Assets/Data/Monorail/Aisle.mat");
        var car = new GameObject("Mark I - provisional").transform;
        car.SetParent(parent, false);

        Transform Box(string name, Material mat, float x, float y, float z,
            float width, float height, float length, bool solid = false, Transform owner = null)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(owner ? owner : car, false);
            part.transform.localPosition = new Vector3(x, y, z);
            part.transform.localScale = new Vector3(width, height, length);
            part.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!solid) Object.DestroyImmediate(part.GetComponent<BoxCollider>());
            return part.transform;
        }

        Box("Deck", aisle, 0, -.08f, 0, 2.64f, .16f, 12.4f, true)
            .gameObject.AddComponent<MovingFloor>();
        Box("Underframe", dark, 0, -.32f, 0, 2.34f, .32f, 11.95f);
        Box("Equipment", aisle, 0, -.58f, 0, 2.15f, .25f, 5.2f);
        Box("Roof", white, 0, 2.29f, 0, 2.62f, .18f, 12.4f, true);
        Box("Roof crown", white, 0, 2.42f, 0, 2.28f, .08f, 12.1f);
        foreach (int side in new[] { -1, 1 })
        {
            Box("Truck", dark, 0, -.65f, side * 4, 1.92f, .46f, 2.35f);
            Box("Ceiling light", light, side * .67f, 2.185f, 0, .14f, .03f, 11.7f);
            Box("Cornice", white, side * 1.26f, 2.125f, 0, .12f, .15f, 12.4f);
            Box("Sill", blue, side * 1.305f, -.19f, 0, .03f, .24f, 12.36f);
            Box("Bench", blue, side * .98f, .41f, 0, .48f, .16f, 4.32f, true);
            Box("Seat back", blue, side * 1.16f, .75f, 0, .09f, .54f, 4.32f);
            Box("Seat base", aisle, side * 1.02f, .165f, 0, .32f, .33f, 4.1f);
            Box("End panel", white, 0, .43f, side * 6.14f, 2.52f, .86f, .12f);
            Box("End glazing", glass, 0, 1.46f, side * 6.14f, 2.4f, 1.2f, .1f);
            Box("Brow", dark, 0, 2.13f, side * 6.14f, 2.52f, .14f, .12f);
            Box("Windscreen divider", dark, 0, 1.46f, side * 6.14f, .06f, 1.2f, .12f);
            Box("End stripe", red, 0, .74f, side * 6.19f, 2.52f, .14f, .03f);
            Box("Apron", blue, 0, .18f, side * 6.19f, 2.52f, .36f, .03f);
            Box("Bumper", dark, 0, -.1f, side * 6.12f, 2.52f, .2f, .16f);
            var end = car.gameObject.AddComponent<BoxCollider>();
            end.center = new Vector3(0, 1.1f, side * 6.14f);
            end.size = new Vector3(2.52f, 2.2f, .12f);

            foreach (int bay in new[] { -1, 0, 1 })
            {
                float z = bay * 5.075f, span = bay == 0 ? 5.1f : 2.25f;
                float x = side * 1.245f;
                Box("Side panel", white, x, .45f, z, .09f, .9f, span);
                Box("Belt stripe", red, side * 1.292f, .74f, z, .01f, .14f, span);
                Box("Lower stripe", blue, side * 1.292f, .18f, z, .01f, .36f, span);
                Box("Window", glass, x, 1.475f, z, .045f, 1.15f, span);
                Box("Mullion", dark, x, 1.475f, z, .09f, 1.15f, .065f);
                var wall = car.gameObject.AddComponent<BoxCollider>();
                wall.center = new Vector3(x, 1.1f, z);
                wall.size = new Vector3(.09f, 2.2f, span);
                foreach (int sign in new[] { -1, 1 })
                    Box("Pillar", white, x, 1.475f, z + sign * (span / 2 - .085f), .09f, 1.15f, .17f);
            }

            foreach (int door in new[] { -1, 1 })
            foreach (int sign in new[] { -1, 1 })
            {
                var leaf = new GameObject((side < 0 ? "Left" : "Right") + (sign < 0 ? "-" : "+")).transform;
                leaf.SetParent(car, false);
                leaf.localPosition = new Vector3(side * 1.303f, 0, door * 3.25f + sign * .35f);
                var panel = leaf.gameObject.AddComponent<BoxCollider>();
                panel.center = Vector3.up * 1.025f;
                panel.size = new Vector3(.055f, 2.05f, .7f);
                Box("Door panel", white, 0, .45f, 0, .025f, .9f, .7f, false, leaf);
                Box("Door glass", glass, 0, 1.43f, 0, .018f, 1.06f, .7f, false, leaf);
                Box("Header", white, 0, 2.005f, 0, .025f, .09f, .7f, false, leaf);
                Box("Seal", dark, 0, 1.025f, -sign * .33f, .03f, 2.05f, .04f, false, leaf);
                Box("Frame", white, 0, 1.43f, sign * .31f, .025f, 1.06f, .08f, false, leaf);
            }
        }
        return car;
    }
}
