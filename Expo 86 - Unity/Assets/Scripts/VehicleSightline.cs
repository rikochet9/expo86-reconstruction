using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Refine the occupied car's broad passenger barriers using its authored glass and trim.
internal sealed class VehicleSightline
{
    Transform cachedVehicle;
    readonly List<PavilionIdentity.VisualMesh> glazing = new();
    readonly List<PavilionIdentity.VisualMesh> opaque = new();
    readonly RaycastHit[] hits = new RaycastHit[32];

    void Cache(Transform vehicle)
    {
        cachedVehicle = vehicle;
        glazing.Clear();
        opaque.Clear();
        foreach (var filter in vehicle.GetComponentsInChildren<MeshFilter>(true))
        {
            var mesh = filter.sharedMesh;
            if (!mesh || !filter.TryGetComponent(out MeshRenderer renderer) ||
                renderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly) continue;

            var materials = renderer.sharedMaterials;
            if (!mesh.isReadable || materials.Length < mesh.subMeshCount)
            {
                // Keep unknown geometry solid if we cannot inspect the cabin.
                glazing.Clear();
                return;
            }
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                if (mesh.GetIndexCount(i) == 0) continue;
                var material = materials[i];
                bool glass = material && material.HasProperty("_Surface") && material.GetFloat("_Surface") == 1f;
                (glass ? glazing : opaque).Add(new PavilionIdentity.VisualMesh(renderer, mesh, i));
            }
        }
    }

    public bool Cast(Ray ray, Transform vehicle, ref float distance, out RaycastHit hit)
    {
        if (!Physics.Raycast(ray, out hit, distance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore)) return false;
        if (!vehicle || !hit.collider.transform.IsChildOf(vehicle)) return true;

        if (cachedVehicle != vehicle) Cache(vehicle);
        float pane = distance;
        foreach (var mesh in glazing) mesh.TryIntersect(ray, ref pane);
        if (pane >= distance) return true;

        // A single wall collider can cover both the window and its opaque frame.
        float limit = distance;
        foreach (var mesh in opaque) mesh.TryIntersect(ray, ref limit);
        if (limit <= pane) return true;

        // Preserve the original camera origin and the range for visual-only targets.
        int count = Physics.RaycastNonAlloc(ray, hits, limit, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);
        if (count == hits.Length) return true;
        distance = limit;
        bool found = false;
        for (int i = 0; i < count; i++)
        {
            var candidate = hits[i];
            if (candidate.distance >= distance || candidate.collider.transform.IsChildOf(vehicle)) continue;
            hit = candidate;
            distance = candidate.distance;
            found = true;
        }
        return found;
    }
}
