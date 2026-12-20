using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PavilionIdentity : MonoBehaviour
{
    [SerializeField, Tooltip("Use the pavilion's primary identity for a separate collider object.")]
    PavilionIdentity primaryIdentity;
    [SerializeField] string displayName;
    [SerializeField, TextArea] string description;
    [SerializeField, Min(1f)] float viewingDistance = 90f;
    [SerializeField, Tooltip("Optional list of colliders that can show this label.")]
    Collider[] lookAtColliders;
    [SerializeField, Tooltip("Optional surface regions in this object's local space that use a different identity.")]
    SurfaceRegion[] lookAtRegions;
    [SerializeField, Tooltip("Optional visible meshes the HUD can select without physics colliders.")]
    MeshFilter[] lookAtMeshes;
    [SerializeField] TaperedTarget lookAtTaper;

    static readonly List<PavilionIdentity> visualTargets = new();
    List<VisualMesh> visualMeshes;

    public string DisplayName => displayName;
    public string Description => description;
    public float ViewingDistance => viewingDistance;
    public PavilionIdentity PrimaryIdentity => primaryIdentity ? primaryIdentity : this;

    public bool AcceptsCollider(Collider hit) =>
        lookAtColliders == null || lookAtColliders.Length == 0 ||
        System.Array.IndexOf(lookAtColliders, hit) >= 0;

    public PavilionIdentity ResolveSurface(RaycastHit hit)
    {
        if (lookAtRegions == null || lookAtRegions.Length == 0) return PrimaryIdentity;

        Vector3 point = transform.InverseTransformPoint(hit.point);
        Vector3 normal = transform.InverseTransformDirection(hit.normal);
        foreach (var region in lookAtRegions)
        {
            if (region.collider == hit.collider && region.identity && region.identity.isActiveAndEnabled &&
                region.bounds.Contains(point) && Vector3.Dot(normal, region.outwardNormal.normalized) > .5f)
                return region.identity.PrimaryIdentity;
        }
        return PrimaryIdentity;
    }

    [System.Serializable]
    struct SurfaceRegion
    {
        public Collider collider;
        public Bounds bounds;
        public Vector3 outwardNormal;
        public PavilionIdentity identity;
    }

    void OnEnable()
    {
        if (!lookAtTaper.IsConfigured && (lookAtMeshes == null || lookAtMeshes.Length == 0)) return;

        visualMeshes = new List<VisualMesh>(lookAtMeshes?.Length ?? 0);
        foreach (var filter in lookAtMeshes ?? System.Array.Empty<MeshFilter>())
        {
            if (filter && filter.sharedMesh && filter.sharedMesh.isReadable &&
                filter.TryGetComponent(out MeshRenderer renderer))
                visualMeshes.Add(new VisualMesh(renderer, filter.sharedMesh));
        }
        if (visualMeshes.Count != 0 || lookAtTaper.IsConfigured) visualTargets.Add(this);
    }

    void OnDisable()
    {
        if (visualMeshes == null) return;
        visualTargets.Remove(this);
        visualMeshes = null;
    }

    public static PavilionIdentity FindVisualTarget(Ray ray, float distance)
    {
        PavilionIdentity closest = null;
        foreach (var target in visualTargets)
        {
            var identity = target.PrimaryIdentity;
            float limit = Mathf.Min(distance, identity.ViewingDistance);
            if (target.lookAtTaper.IsConfigured &&
                target.lookAtTaper.TryIntersect(ray, target.transform, ref limit))
            {
                distance = limit;
                closest = identity;
            }
            foreach (var visualMesh in target.visualMeshes)
            {
                if (!visualMesh.TryIntersect(ray, ref limit)) continue;
                distance = limit;
                closest = identity;
            }
        }
        return closest;
    }

    [System.Serializable]
    struct TaperedTarget
    {
        [SerializeField, Min(0f)] float height;
        [SerializeField, Min(0f)] float baseRadius;
        [SerializeField, Min(0f)] float topRadius;

        public bool IsConfigured => height > 0f && baseRadius > 0f;

        public bool TryIntersect(Ray ray, Transform anchor, ref float distance)
        {
            Matrix4x4 toLocal = anchor.worldToLocalMatrix;
            Vector3 origin = toLocal.MultiplyPoint3x4(ray.origin);
            Vector3 direction = toLocal.MultiplyVector(ray.direction);
            float start = 0f;
            float end = distance;
            if (Mathf.Abs(direction.y) > 0.000001f)
            {
                float bottom = -origin.y / direction.y;
                float top = (height - origin.y) / direction.y;
                start = Mathf.Max(start, Mathf.Min(bottom, top));
                end = Mathf.Min(end, Mathf.Max(bottom, top));
                if (start >= end) return false;
            }
            else if (origin.y < 0f || origin.y > height)
            {
                return false;
            }

            // The radial distance squared minus the taper radius squared is quadratic along the ray.
            float slope = (topRadius - baseRadius) / height;
            float radius = baseRadius + slope * origin.y;
            float radiusRate = slope * direction.y;
            float a = direction.x * direction.x + direction.z * direction.z - radiusRate * radiusRate;
            float b = 2f * (origin.x * direction.x + origin.z * direction.z - radius * radiusRate);
            float c = origin.x * origin.x + origin.z * origin.z - radius * radius;
            float Evaluate(float t) => (a * t + b) * t + c;

            if (Evaluate(start) <= 0f)
            {
                distance = start;
                return true;
            }

            if (a > 0f) end = Mathf.Clamp(-b / (2f * a), start, end);
            if (Evaluate(end) > 0f) return false;

            // Bisect the first entry between the outside start and the point inside the taper.
            for (int i = 0; i < 16; i++)
            {
                float middle = (start + end) * .5f;
                if (Evaluate(middle) > 0f) start = middle;
                else end = middle;
            }
            if (end >= distance) return false;
            distance = end;
            return true;
        }
    }

    internal sealed class VisualMesh
    {
        readonly MeshRenderer renderer;
        readonly Vector3[] vertices;
        readonly int[] triangles;

        public VisualMesh(MeshRenderer renderer, Mesh mesh, int submesh = -1)
        {
            this.renderer = renderer;
            vertices = mesh.vertices;
            triangles = submesh < 0 ? mesh.triangles : mesh.GetTriangles(submesh);
        }

        public bool TryIntersect(Ray ray, ref float distance)
        {
            if (!renderer || !renderer.enabled || !renderer.gameObject.activeInHierarchy ||
                !renderer.bounds.IntersectRay(ray, out float boundsDistance) || boundsDistance > distance)
                return false;

            // Keep the transformed direction unnormalized so distances remain in world metres.
            Matrix4x4 toLocal = renderer.transform.worldToLocalMatrix;
            Vector3 origin = toLocal.MultiplyPoint3x4(ray.origin);
            Vector3 direction = toLocal.MultiplyVector(ray.direction);
            bool hit = false;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 a = vertices[triangles[i]];
                Vector3 edge1 = vertices[triangles[i + 1]] - a;
                Vector3 edge2 = vertices[triangles[i + 2]] - a;
                Vector3 p = Vector3.Cross(direction, edge2);
                float determinant = Vector3.Dot(edge1, p);
                if (Mathf.Abs(determinant) < 0.000001f) continue;

                Vector3 offset = origin - a;
                float u = Vector3.Dot(offset, p) / determinant;
                if (u < 0f || u > 1f) continue;

                Vector3 q = Vector3.Cross(offset, edge1);
                float v = Vector3.Dot(direction, q) / determinant;
                if (v < 0f || u + v > 1f) continue;

                float candidate = Vector3.Dot(edge2, q) / determinant;
                if (candidate <= 0f || candidate >= distance) continue;
                distance = candidate;
                hit = true;
            }
            return hit;
        }
    }
}
