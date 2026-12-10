Shader "Expo86/Waterfront review surface" {
Properties {
    _Color ("Base color", Color) = (0.65,0.65,0.65,1)
    [Toggle(FOUNTAIN)] _Fountain ("Fountain vertex effects", Float) = 0
    _Water ("Water surface", Range(0,1)) = 0
    [Toggle] _Paving ("Paving finish", Float) = 0
    [ToggleUI] _ReceiveSurfaceShadows ("Receive surface shadows", Float) = 0
}
SubShader { Tags { "RenderType"="Opaque" }
Pass {
Tags { "LightMode"="ForwardBase" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
#pragma multi_compile_fog
#pragma shader_feature_local _ FOUNTAIN
#include "UnityCG.cginc"
#include "AutoLight.cginc"
#if defined(FOUNTAIN)
struct FountainVertex {
    float4 pos : SV_POSITION;
    float3 world : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 flow : TEXCOORD2;
    float4 tint : COLOR;
    UNITY_FOG_COORDS(3)
};
FountainVertex vert(appdata_full v) {
    FountainVertex o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal = UnityObjectToWorldNormal(v.normal);
    o.flow = v.texcoord.xy;
    o.tint = v.color;
    UNITY_TRANSFER_FOG(o, o.pos);
    return o;
}
float4 fountainColor(FountainVertex i) {
    float3 n = normalize(i.normal);
    float3 view = normalize(_WorldSpaceCameraPos - i.world);
    float t = _Time.y;
    // UV.y distinguishes the pool (-1), painted forms (0) and staggered jet banks (1+).
    if (i.flow.y > 0.5) {
        // Delay the pulse down each arc so the tail lands after the nozzle closes.
        float travel = t - i.flow.x * 0.92 + i.flow.y * 0.8;
        clip(0.66 - frac(travel / 3.2));
        float edge = 1 - saturate(dot(view,n));
        return float4(lerp(float3(.16,.65,.91),float3(.93,1,1),
            saturate(edge + .18 + .15*sin(travel*24))),1);
    }
    if (i.flow.y < -0.5) {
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
float4 frag(FountainVertex i) : SV_Target {
    float4 color = fountainColor(i);
    UNITY_APPLY_FOG(i.fogCoord, color);
    return color;
}
#else
struct v2f {
    float4 pos : SV_POSITION;
    float3 world : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 spill : TEXCOORD2;
    SHADOW_COORDS(3)
    UNITY_FOG_COORDS(4)
};
float4 _Color;
float _Water;
float _Paving;
float _ReceiveSurfaceShadows;
v2f vert(appdata_base v) {
    v2f o;
    o.spill = v.texcoord.xy;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal = UnityObjectToWorldNormal(v.normal);
    TRANSFER_SHADOW(o);
    UNITY_TRANSFER_FOG(o, o.pos);
    return o;
}
float4 surfaceColor(v2f i) {
    float2 p = i.world.xz;
    float2 gridDistance = abs(frac(p/5.0 + 0.5)-0.5)/max(fwidth(p/5.0),0.001);
    float grid = 1-saturate(min(gridDistance.x,gridDistance.y));
    float distanceToCamera = distance(_WorldSpaceCameraPos, i.world);
    float nearPaving = 1 - smoothstep(15, 65, distanceToCamera);
    float variation = sin(dot(p, float2(.73, .41))) * sin(dot(p, float2(-.37, 1.13)));
    float pavingFinish = (1 - .09 * grid * nearPaving) * (1 + .025 * variation * nearPaving);
    float shadow = lerp(.52, 1, SHADOW_ATTENUATION(i));
#if defined(SHADOWS_SCREEN)
    // Match the forward renderer's fade before the quality preset's shadow cutoff.
    float viewDepth = dot(_WorldSpaceCameraPos - i.world, UNITY_MATRIX_V[2].xyz);
    float shadowFade = UnityComputeShadowFade(UnityComputeShadowFadeDistance(i.world, viewDepth));
    shadow = lerp(shadow, 1, shadowFade);
#endif
    float landFinish = lerp(1 - .18 * grid, pavingFinish, _Paving);
    landFinish *= lerp(1, shadow, _ReceiveSurfaceShadows);
    float3 land = _Color.rgb * (0.76 + 0.24*saturate(i.normal.y)) * landFinish;
    float t = _Time.y;
    // Only the cascade and its foam strip carry negative flow markers in UV0.
    if (_Water > 0.5 && i.spill.x < -0.5) {
        float across = i.spill.y;
        float strand = sin(across*37 + 1.4*sin(across*13));
        float pulse = sin(i.world.y*15 + t*26 + strand*3 + across*5);
        float mist = sin(across*19 + t*6)*sin(across*7 - t*4);
        float foam = i.spill.x < -1.5 ? .75 + .24*mist :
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
float4 frag(v2f i) : SV_Target {
    float4 color = surfaceColor(i);
    UNITY_APPLY_FOG(i.fogCoord, color);
    return color;
}
#endif
ENDCG
}
Pass {
Tags { "LightMode"="ShadowCaster" }
ZWrite On
CGPROGRAM
#pragma vertex shadowVert
#pragma fragment shadowFrag
#pragma multi_compile_shadowcaster
#pragma shader_feature_local _ FOUNTAIN
#include "UnityCG.cginc"

struct ShadowVertex {
    V2F_SHADOW_CASTER;
};

ShadowVertex shadowVert(appdata_base v) {
    ShadowVertex o;
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
}

float4 shadowFrag(ShadowVertex i) : SV_Target {
    #if defined(FOUNTAIN)
    // The animated fountain keeps its existing exclusion from depth and shadows.
    clip(-1);
    #endif
    SHADOW_CASTER_FRAGMENT(i)
}
ENDCG
}
} }

