using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
public sealed class ExpoBakedSunShadows : MonoBehaviour
{
    const float LiveCasterRadius = 165f;
    const float CasterUpdateDistance = 16f;
    const float CoverageMargin = .06f;
    const float ReceiverBiasMetres = .65f;

    static readonly int DepthTexture = Shader.PropertyToID("_ExpoOfflineSunDepth");
    static readonly int WorldU = Shader.PropertyToID("_ExpoOfflineSunU");
    static readonly int WorldV = Shader.PropertyToID("_ExpoOfflineSunV");
    static readonly int WorldDepth = Shader.PropertyToID("_ExpoOfflineSunDepthAxis");
    static readonly int Texel = Shader.PropertyToID("_ExpoOfflineSunTexel");
    static readonly int BakedEnabled = Shader.PropertyToID("_ExpoOfflineSunEnabled");

    [SerializeField] Texture2D atlas;
    [SerializeField] Light sun;
    [SerializeField] Vector3 bakedLightForward;
    [SerializeField] Vector4 u;
    [SerializeField] Vector4 v;
    [SerializeField] Vector4 depth;
    [SerializeField] Renderer[] bakedCasters;

    Camera view;
    UniversalAdditionalCameraData cameraData;
    Caster[] casters;
    Vector3 previousPosition;

    bool hybridActive;
    bool atlasBound;

    public bool BakedShadowsActive => hybridActive;

    public bool SupportsShadowToggle => isActiveAndEnabled && UseBakeOnPlatform() && HasCompatibleBake();

    struct Caster
    {
        internal Renderer Renderer;
        internal ShadowCastingMode OriginalMode;
        internal Vector2 Min;
        internal Vector2 Max;

        internal bool IsNear(Vector3 position)
        {
            float x = position.x - Mathf.Clamp(position.x, Min.x, Max.x);
            float z = position.z - Mathf.Clamp(position.z, Min.y, Max.y);
            return x * x + z * z <= LiveCasterRadius * LiveCasterRadius;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ResetShaderState()
    {
        Shader.SetGlobalTexture(DepthTexture, Texture2D.whiteTexture);
        Shader.SetGlobalFloat(BakedEnabled, 0f);
    }

#if UNITY_EDITOR
    public void Configure(Renderer[] renderers, Texture2D bakedAtlas, Light fixedSun,
        Vector4 worldU, Vector4 worldV, Vector4 worldDepth)
    {
        bakedCasters = renderers;
        atlas = bakedAtlas;
        sun = fixedSun;
        bakedLightForward = fixedSun.transform.forward;
        u = worldU;
        v = worldV;
        depth = worldDepth;
    }
#endif

    void LateUpdate()
    {
        if (!UseBakeOnPlatform()) return;

        if (!view)
        {
            RestoreHybridCasters();
            view = Camera.main;
            if (!view) return;
            cameraData = view.GetUniversalAdditionalCameraData();
        }

        var position = view.transform.position;
        if (!cameraData || !cameraData.renderShadows || !HasCompatibleBake() || !InsideCoverage(position))
        {
            RestoreHybridCasters();
            return;
        }

        if (hybridActive && (position - previousPosition).sqrMagnitude < CasterUpdateDistance * CasterUpdateDistance)
            return;
        if (casters == null) LoadCasters();

        foreach (var caster in casters)
        {
            if (!caster.Renderer) continue;
            var mode = caster.IsNear(position) ? caster.OriginalMode : ShadowCastingMode.Off;
            if (caster.Renderer.shadowCastingMode != mode)
                caster.Renderer.shadowCastingMode = mode;
        }

        previousPosition = position;
        if (!hybridActive) Shader.SetGlobalFloat(BakedEnabled, 1f);
        hybridActive = true;
    }

    bool HasCompatibleBake()
    {
        if (!atlas || !sun || bakedCasters == null || bakedCasters.Length == 0 ||
            !SystemInfo.SupportsTextureFormat(atlas.format) || !sun.enabled ||
            sun.shadows == LightShadows.None || Vector3.Dot(sun.transform.forward, bakedLightForward) <= .99999f)
            return false;

        var pipeline = UniversalRenderPipeline.asset;
        return pipeline && pipeline.shadowCascadeCount == 4 && Mathf.Approximately(pipeline.shadowDistance, 900f);
    }

    bool InsideCoverage(Vector3 position)
    {
        var point = new Vector4(position.x, position.y, position.z, 1f);
        float x = Vector4.Dot(point, u);
        float y = Vector4.Dot(point, v);
        return x > CoverageMargin && x < 1f - CoverageMargin && y > CoverageMargin && y < 1f - CoverageMargin;
    }

    void LoadCasters()
    {
        casters = new Caster[bakedCasters.Length];
        var horizontal = new Vector2(bakedLightForward.x, bakedLightForward.z);
        float downward = Mathf.Max(.15f, -bakedLightForward.y);
        for (int i = 0; i < bakedCasters.Length; i++)
        {
            var renderer = bakedCasters[i];
            if (!renderer) continue;
            var bounds = renderer.bounds;
            // Retain casters whose swept bounds can reach a nearby receiver.
            var sweep = horizontal * (Mathf.Max(0f, bounds.max.y + 5f) / downward);
            casters[i] = new Caster
            {
                Renderer = renderer,
                OriginalMode = renderer.shadowCastingMode,
                Min = new Vector2(bounds.min.x, bounds.min.z) + Vector2.Min(Vector2.zero, sweep),
                Max = new Vector2(bounds.max.x, bounds.max.z) + Vector2.Max(Vector2.zero, sweep)
            };
        }

        SetAtlasShaderProperties();
    }

    void SetAtlasShaderProperties()
    {
        atlasBound = true;
        Shader.SetGlobalTexture(DepthTexture, atlas);
        Shader.SetGlobalVector(WorldU, u);
        Shader.SetGlobalVector(WorldV, v);
        Shader.SetGlobalVector(WorldDepth, depth);
        Shader.SetGlobalVector(Texel, new Vector4(1f / atlas.width, 1f / atlas.height,
            ReceiverBiasMetres * new Vector3(depth.x, depth.y, depth.z).magnitude, 0f));
    }

    void RestoreHybridCasters()
    {
        if (!hybridActive) return;
        foreach (var caster in casters)
            if (caster.Renderer && caster.Renderer.shadowCastingMode != caster.OriginalMode)
                caster.Renderer.shadowCastingMode = caster.OriginalMode;
        Shader.SetGlobalFloat(BakedEnabled, 0f);
        hybridActive = false;
    }

    void OnDisable()
    {
        RestoreHybridCasters();
        if (atlasBound) ResetShaderState();
        atlasBound = false;
        casters = null;
    }

    static bool UseBakeOnPlatform()
    {
#if UNITY_EDITOR
        return UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.WebGL;
#elif UNITY_WEBGL
        return true;
#else
        return false;
#endif
    }
}
