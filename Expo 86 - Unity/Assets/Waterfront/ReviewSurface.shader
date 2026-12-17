Shader "Expo86/Waterfront review surface" {
Properties {
    _Color ("Base color", Color) = (0.65,0.65,0.65,1)
    [Toggle(FOUNTAIN)] _Fountain ("Fountain vertex effects", Float) = 0
    _Water ("Water surface", Range(0,1)) = 0
    [Toggle] _Paving ("Paving finish", Float) = 0
    [ToggleUI] _ReceiveSurfaceShadows ("Receive surface shadows", Float) = 0
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }

HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _Color;
    float _Fountain;
    float _Water;
    float _Paving;
    float _ReceiveSurfaceShadows;
CBUFFER_END

struct Attributes {
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    float4 color : COLOR;
};

float4 depthFrag() : SV_Target {
#if defined(FOUNTAIN)
    // The fountain stays out of camera depth prepasses and shadow maps.
    clip(-1);
#endif
    return 0;
}
ENDHLSL

Pass {
Name "Forward"
Tags { "LightMode"="UniversalForwardOnly" }
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
#pragma shader_feature_local _ FOUNTAIN
#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
#include "Assets/Rendering/ExpoBakedSunSampling.hlsl"

struct SurfaceVertex {
    float4 pos : SV_POSITION;
    float3 world : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 uv : TEXCOORD2;
#if defined(FOUNTAIN)
    float4 tint : COLOR;
#elif defined(_MAIN_LIGHT_SHADOWS_SCREEN)
    float4 shadowCoord : TEXCOORD3;
#endif
};

SurfaceVertex vert(Attributes v) {
    SurfaceVertex o;
    VertexPositionInputs position = GetVertexPositionInputs(v.positionOS.xyz);
    o.pos = position.positionCS;
    o.world = position.positionWS;
    o.normal = TransformObjectToWorldNormal(v.normalOS);
    o.uv = v.uv;
#if defined(FOUNTAIN)
    o.tint = v.color;
#elif defined(_MAIN_LIGHT_SHADOWS_SCREEN)
    o.shadowCoord = GetShadowCoord(position);
#endif
    return o;
}

#if defined(FOUNTAIN)
float4 fountainColor(SurfaceVertex i) {
    float3 n = normalize(i.normal);
    float3 view = normalize(_WorldSpaceCameraPos - i.world);
    float t = _Time.y;
    // UV.y distinguishes the pool (-1), painted forms (0) and staggered jet banks (1+).
    if (i.uv.y > 0.5) {
        // Delay the pulse down each arc so the tail lands after the nozzle closes.
        float travel = t - i.uv.x * 0.92 + i.uv.y * 0.8;
        clip(0.66 - frac(travel / 3.2));
        float edge = 1 - saturate(dot(view,n));
        return float4(lerp(float3(.16,.65,.91),float3(.93,1,1),
            saturate(edge + .18 + .15*sin(travel*24))),1);
    }
    if (i.uv.y < -0.5) {
        float2 p = i.world.xz;
        float2 ripple = sin(p*7 + p.yx*3 + t*2) + .5*sin(p.yx*17 - p*5 - t*3);
        n = normalize(float3(ripple.x*.075,1,ripple.y*.075));
        float3 r = reflect(-view,n);
        float3 sky = lerp(float3(.76,.88,.94),float3(.15,.39,.61),saturate(r.y));
        float fresnel = pow(1-saturate(dot(n,view)),3);
        float sun = pow(saturate(dot(r,normalize(float3(-.5,.7,.4)))),110);
        return float4(lerp(float3(.07,.29,.34),sky,.28+.68*fresnel)+sun*.8,1);
    }
    float3 light = normalize(float3(-.4,.8,-.45));
    float gloss = pow(saturate(dot(reflect(-light,n),view)),32);
    return float4(i.tint.rgb*(.62+.38*saturate(dot(light,n))) + .28*gloss,1);
}
#else
float4 surfaceColor(SurfaceVertex i) {
    float2 p = i.world.xz;
    float2 gridDistance = abs(frac(p/5.0 + 0.5)-0.5)/max(fwidth(p/5.0),0.001);
    float grid = 1-saturate(min(gridDistance.x,gridDistance.y));
    float distanceToCamera = distance(_WorldSpaceCameraPos, i.world);
    float nearPaving = 1 - smoothstep(15, 65, distanceToCamera);
    float variation = sin(dot(p, float2(.73, .41))) * sin(dot(p, float2(-.37, 1.13)));
    float pavingFinish = (1 - .09 * grid * nearPaving) * (1 + .025 * variation * nearPaving);
    float landFinish = lerp(1 - .18 * grid, pavingFinish, _Paving);
#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
    if (_ReceiveSurfaceShadows > 0) {
    #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
        float4 shadowCoord = i.shadowCoord;
    #else
        float4 shadowCoord = TransformWorldToShadowCoord(i.world);
    #endif
        float attenuation = ExpoApplyOfflineSun(MainLightRealtimeShadow(shadowCoord), i.world);
        float shadow = lerp(.52, 1, attenuation);
        shadow = lerp(shadow, 1, GetMainLightShadowFade(i.world));
        landFinish *= lerp(1, shadow, _ReceiveSurfaceShadows);
    }
#endif
    float3 land = _Color.rgb * (0.76 + 0.24*saturate(i.normal.y)) * landFinish;
    float t = _Time.y;
    // Only the cascade and its foam strip carry negative flow markers in UV0.
    if (_Water > 0.5 && i.uv.x < -0.5) {
        float across = i.uv.y;
        float strand = sin(across*37 + 1.4*sin(across*13));
        float pulse = sin(i.world.y*15 + t*26 + strand*3 + across*5);
        float mist = sin(across*19 + t*6)*sin(across*7 - t*4);
        float foam = i.uv.x < -1.5 ? .75 + .24*mist :
            saturate(.23 + .18*strand + .13*pulse + .6*smoothstep(1.12,1.52,-i.world.y));
        return float4(lerp(float3(.12,.42,.53),float3(.96,.99,1),foam),1);
    }
    float swell = sin(dot(p, float2(.44, .16)) + t * .55);
    float ripple = sin(dot(p, float2(-.64, 1.72)) - t * 1.15 + .45 * swell);
    float wave = swell + .4 * ripple;
    float fade = 1 - smoothstep(15, 145, distanceToCamera);
    float3 view = normalize(_WorldSpaceCameraPos - i.world);
    float grazing = pow(1 - saturate(dot(normalize(i.normal), view)), 3);
    float3 water = lerp(_Color.rgb, _Color.rgb * .6 + float3(.25,.3,.36), grazing * .65);
    water *= 1 + .075 * wave * fade;
    return float4(lerp(land,water,_Water),1);
}
#endif

float4 frag(SurfaceVertex i) : SV_Target {
#if defined(FOUNTAIN)
    float4 color = fountainColor(i);
#else
    float4 color = surfaceColor(i);
#endif
    float fog = InitializeInputDataFog(float4(i.world, 1), 0);
    color.rgb = MixFog(color.rgb, fog);
    return color;
}
ENDHLSL
}

Pass {
Name "ShadowCaster"
Tags { "LightMode"="ShadowCaster" }
ZWrite On
ColorMask 0
HLSLPROGRAM
#pragma vertex shadowVert
#pragma fragment depthFrag
#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
#pragma shader_feature_local_fragment _ FOUNTAIN
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

float3 _LightDirection;
float3 _LightPosition;

float4 shadowVert(Attributes v) : SV_POSITION {
    float3 position = TransformObjectToWorld(v.positionOS.xyz);
    float3 normal = TransformObjectToWorldNormal(v.normalOS);
#if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 lightDirection = normalize(_LightPosition - position);
#else
    float3 lightDirection = _LightDirection;
#endif
    float4 positionCS = TransformWorldToHClip(ApplyShadowBias(position, normal, lightDirection));
    return ApplyShadowClamping(positionCS);
}
ENDHLSL
}

Pass {
Name "DepthOnly"
Tags { "LightMode"="DepthOnly" }
ZWrite On
ColorMask 0
HLSLPROGRAM
#pragma vertex depthVert
#pragma fragment depthFrag
#pragma shader_feature_local_fragment _ FOUNTAIN

float4 depthVert(Attributes v) : SV_POSITION {
    return TransformObjectToHClip(v.positionOS.xyz);
}
ENDHLSL
}
} }
