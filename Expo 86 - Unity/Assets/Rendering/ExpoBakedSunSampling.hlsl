#ifndef EXPO_BAKED_SUN_SAMPLING_INCLUDED
#define EXPO_BAKED_SUN_SAMPLING_INCLUDED

TEXTURE2D(_ExpoOfflineSunDepth);
SAMPLER(sampler_ExpoOfflineSunDepth);
float4 _ExpoOfflineSunU, _ExpoOfflineSunV, _ExpoOfflineSunDepthAxis, _ExpoOfflineSunTexel;
float _ExpoOfflineSunEnabled;

half ExpoOfflineDepthTest(float2 uv, float receiver)
{
    float2 encoded = SAMPLE_TEXTURE2D_LOD(_ExpoOfflineSunDepth, sampler_ExpoOfflineSunDepth, uv, 0).rg;
    return half(receiver <= dot(encoded, float2(1.0, 1.0 / 255.0)));
}

half ExpoApplyOfflineSun(half realtimeShadow, float3 positionWS)
{
#if defined(_MAIN_LIGHT_SHADOWS_CASCADE)
    UNITY_BRANCH
    if (_ExpoOfflineSunEnabled > 0.5)
    {
        float2 fromCamera = positionWS.xz - _WorldSpaceCameraPos.xz;
        float cameraDistanceSq = dot(fromCamera, fromCamera);
        UNITY_BRANCH
        if (cameraDistanceSq > 100.0 * 100.0)
        {
            float4 world = float4(positionWS, 1);
            float2 uv = float2(dot(_ExpoOfflineSunU, world), dot(_ExpoOfflineSunV, world));
            float receiver = dot(_ExpoOfflineSunDepthAxis, world) - _ExpoOfflineSunTexel.z;
            float2 texel = _ExpoOfflineSunTexel.xy;
            if (all(uv >= texel) && all(uv <= 1 - texel) && receiver > 0 && receiver < 1)
            {
                float2 center = uv * rcp(texel) - .5;
                float2 weight = frac(center);
                float2 tap = (floor(center) + .5) * texel;
                half staticLight = lerp(
                    lerp(ExpoOfflineDepthTest(tap, receiver), ExpoOfflineDepthTest(tap + float2(texel.x, 0), receiver), weight.x),
                    lerp(ExpoOfflineDepthTest(tap + float2(0, texel.y), receiver), ExpoOfflineDepthTest(tap + texel, receiver), weight.x),
                    weight.y);
                half blended = saturate((cameraDistanceSq - 100.0 * 100.0) /
                    (130.0 * 130.0 - 100.0 * 100.0));
                return min(realtimeShadow, lerp(1, staticLight, blended * GetMainLightShadowParams().x));
            }
        }
    }
#endif
    return realtimeShadow;
}


#endif

