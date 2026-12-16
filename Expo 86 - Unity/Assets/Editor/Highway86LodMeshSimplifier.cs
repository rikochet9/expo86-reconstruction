using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Highway86LodMeshSimplifier
{
    const float MinimumAxisRetention = 0.8f;
    const float AxisEpsilon = 0.00001f;

    internal static Mesh Simplify(Mesh source, int targetTriangles)
    {
        if (!source || !source.isReadable || source.subMeshCount == 0)
            return source;

        var originalTriangles = new int[source.subMeshCount][];
        for (int i = 0; i < originalTriangles.Length; i++)
        {
            if (source.GetTopology(i) != MeshTopology.Triangles)
                return source;
            originalTriangles[i] = source.GetTriangles(i);
        }
        int bestCount = originalTriangles.Sum(indices => indices.Length) / 3;
        if (bestCount <= targetTriangles)
            return source;

        Vector3[] vertices = source.vertices;
        int[][] best = null;
        for (int divisions = 6; divisions >= 2; divisions--)
        {
            int[] representative = Cluster(vertices, source.bounds, divisions);
            int[][] candidate = RemapTriangles(vertices, originalTriangles, representative);
            if (candidate == null || !RetainsBounds(vertices, candidate, source.bounds))
                continue;

            int count = candidate.Sum(indices => indices.Length) / 3;
            if (count >= bestCount)
                continue;
            best = candidate;
            bestCount = count;
            if (count <= targetTriangles)
                break;
        }
        return best == null ? source : CreateMesh(source, vertices, best);
    }

    static int[] Cluster(Vector3[] vertices, Bounds bounds, int divisions)
    {
        var cells = new Dictionary<Vector3Int, (int index, float score)>();
        var keys = new Vector3Int[vertices.Length];
        Vector3 extent = bounds.size;
        Vector3 inverse = new Vector3(
            extent.x > AxisEpsilon ? 1f / extent.x : 0f,
            extent.y > AxisEpsilon ? 1f / extent.y : 0f,
            extent.z > AxisEpsilon ? 1f / extent.z : 0f);
        Vector3 min = bounds.min;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 normalised = Vector3.Scale(vertices[i] - min, inverse);
            var key = new Vector3Int(
                Mathf.Clamp((int)(normalised.x * divisions), 0, divisions - 1),
                Mathf.Clamp((int)(normalised.y * divisions), 0, divisions - 1),
                Mathf.Clamp((int)(normalised.z * divisions), 0, divisions - 1));
            keys[i] = key;

            // Prefer original points farther from the mesh center so outlines shrink less.
            float score = (normalised - Vector3.one * 0.5f).sqrMagnitude;
            if (!cells.TryGetValue(key, out var prior) || score > prior.score)
                cells[key] = (i, score);
        }

        var representative = new int[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            representative[i] = cells[keys[i]].index;
        return representative;
    }

    static int[][] RemapTriangles(Vector3[] positions, int[][] originals, int[] representative)
    {
        var result = new int[originals.Length][];
        for (int section = 0; section < originals.Length; section++)
        {
            int[] input = originals[section];
            var triangles = new List<int>(input.Length);
            var unique = new HashSet<(int, int, int)>();
            for (int i = 0; i < input.Length; i += 3)
            {
                int a = representative[input[i]];
                int b = representative[input[i + 1]];
                int c = representative[input[i + 2]];
                if (a == b || b == c || a == c ||
                    Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]).sqrMagnitude <= 1e-20f)
                    continue;

                int lo = Math.Min(a, Math.Min(b, c));
                int hi = Math.Max(a, Math.Max(b, c));
                if (!unique.Add((lo, a + b + c - lo - hi, hi)))
                    continue;
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }
            if (input.Length > 0 && triangles.Count == 0)
                return null;
            result[section] = triangles.ToArray();
        }
        return result;
    }

    static bool RetainsBounds(Vector3[] vertices, int[][] triangles, Bounds original)
    {
        var positions = triangles.SelectMany(indices => indices);
        Vector3 minimum = original.max;
        Vector3 maximum = original.min;
        foreach (int index in positions)
        {
            minimum = Vector3.Min(minimum, vertices[index]);
            maximum = Vector3.Max(maximum, vertices[index]);
        }
        for (int axis = 0; axis < 3; axis++)
        {
            float size = original.size[axis];
            if (size > AxisEpsilon && maximum[axis] - minimum[axis] < size * MinimumAxisRetention)
                return false;
        }
        return true;
    }

    static Mesh CreateMesh(Mesh source, Vector3[] vertices, int[][] triangles)
    {
        int[] used = triangles.SelectMany(indices => indices).Distinct().OrderBy(index => index).ToArray();
        var remap = new int[vertices.Length];
        for (int i = 0; i < used.Length; i++)
            remap[used[i]] = i;

        var result = new Mesh
        {
            name = source.name + " (distant)",
            indexFormat = used.Length > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16,
            vertices = SelectVertices(vertices, used),
            subMeshCount = source.subMeshCount
        };
        Vector3[] normals = source.normals;
        if (normals.Length == vertices.Length)
            result.normals = SelectVertices(normals, used);
        Vector4[] tangents = source.tangents;
        if (tangents.Length == vertices.Length)
            result.tangents = SelectVertices(tangents, used);
        Color[] colors = source.colors;
        if (colors.Length == vertices.Length)
            result.colors = SelectVertices(colors, used);
        Vector2[] uv = source.uv;
        if (uv.Length == vertices.Length)
            result.uv = SelectVertices(uv, used);

        for (int i = 0; i < triangles.Length; i++)
            result.SetTriangles(triangles[i].Select(index => remap[index]).ToArray(), i, false);
        if (normals.Length != vertices.Length)
            result.RecalculateNormals();
        result.RecalculateBounds();
        return result;
    }

    static T[] SelectVertices<T>(T[] source, int[] used) =>
        used.Select(index => source[index]).ToArray();
}
