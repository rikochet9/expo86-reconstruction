using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class SkyrideCabinShellAuthor
{
    internal const string CabinPath = "Assets/Waterfront/SkyrideBoardingCabin.prefab";
    internal const string LinePath = "Assets/Waterfront/Skyride.prefab";
    internal const string ShellName = "Fixed opaque shell";

    // These slots are body paint, fixed red trim, and silver. The line prefab
    // overrides slot zero on navy cabins, so keep all three slots in this order.
    static readonly string[][] PieceNames =
    {
        new[] { "Corner frame", "Door jamb", "End panel", "Back panel", "Roof" },
        new[] { "Lower door panel", "Door lintel" },
        new[] { "Floor", "Grip and hanger" }
    };

    internal static MeshFilter[][] Pieces(Transform cabin) => PieceNames.Select(names => cabin.Cast<Transform>()
        .Where(child => names.Contains(child.name)).Select(child => child.GetComponent<MeshFilter>()).ToArray()).ToArray();

    internal static Transform CabinRoot(Transform carrier)
    {
        var cabin = carrier.Find("SkyrideBoardingCabin");
        if (!cabin) throw new InvalidOperationException($"Could not find the shared cabin below {carrier.name}.");
        return cabin;
    }

    [MenuItem("Tools/Expo 86/Rebuild Skyride Cabin Shell")]
    public static void Rebuild()
    {
        var root = PrefabUtility.LoadPrefabContents(CabinPath);
        try
        {
            var shell = root.transform.Find(ShellName);
            var filter = shell ? shell.GetComponent<MeshFilter>() : null;
            var renderer = shell ? shell.GetComponent<MeshRenderer>() : null;
            var asset = filter ? filter.sharedMesh : null;
            var pieces = Pieces(root.transform);
            if (!asset || !AssetDatabase.Contains(asset) || !renderer || renderer.sharedMaterials.Length != pieces.Length)
                throw new InvalidOperationException("The shared Skyride cabin shell mesh or material slots are missing.");
            if (pieces.Any(group => group.Length == 0) || pieces.SelectMany(group => group).Any(piece =>
                    !piece || piece.GetComponent<MeshRenderer>() || !piece.sharedMesh || !piece.sharedMesh.isReadable ||
                    piece.sharedMesh.subMeshCount != 1 || piece.sharedMesh.GetTopology(0) != MeshTopology.Triangles))
                throw new InvalidOperationException("The Skyride cabin shell source parts must be readable meshes with one triangle submesh and no renderer.");

            RebuildMesh(asset, pieces, shell);
            AssetDatabase.SaveAssetIfDirty(asset);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void RebuildMesh(Mesh asset, MeshFilter[][] pieces, Transform space)
    {
        var sections = new List<Mesh>();
        var combined = new Mesh { name = asset.name };
        try
        {
            foreach (var group in pieces)
            {
                var section = new Mesh();
                sections.Add(section);
                section.CombineMeshes(group.Select(piece => new CombineInstance
                {
                    mesh = piece.sharedMesh,
                    transform = space.worldToLocalMatrix * piece.transform.localToWorldMatrix
                }).ToArray(), true, true);
            }
            combined.CombineMeshes(sections.Select(section => new CombineInstance { mesh = section }).ToArray(), false, false);
            combined.RecalculateBounds();
            EditorUtility.CopySerialized(combined, asset);
            EditorUtility.SetDirty(asset);
        }
        finally
        {
            foreach (var section in sections) UnityEngine.Object.DestroyImmediate(section);
            UnityEngine.Object.DestroyImmediate(combined);
        }
    }
}
