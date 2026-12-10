Shader "Expo86/Waterfront review surface" {
Properties {
    _Color ("Base color", Color) = (0.65,0.65,0.65,1)
    [Toggle(FOUNTAIN)] _Fountain ("Fountain vertex effects", Float) = 0
    _Water ("Water surface", Range(0,1)) = 0
}
SubShader { Tags { "RenderType"="Opaque" }
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma shader_feature_local _ FOUNTAIN
#include "UnityCG.cginc"
#if defined(FOUNTAIN)
struct FountainVertex {
    float4 pos : SV_POSITION;
    float3 world : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 flow : TEXCOORD2;
    float4 tint : COLOR;
};
FountainVertex vert(appdata_full v) {
    FountainVertex o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal = UnityObjectToWorldNormal(v.normal);
    o.flow = v.texcoord.xy;
    o.tint = v.color;
    return o;
}
float4 frag(FountainVertex i) : SV_Target {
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
#else
struct v2f { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float2 spill : TEXCOORD2; };
float4 _Color;
float _Water;
v2f vert(appdata_base v) {
    v2f o;
    o.spill = v.texcoord.xy;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal = UnityObjectToWorldNormal(v.normal);
    return o;
}
float4 frag(v2f i) : SV_Target {
    float2 p = i.world.xz;
    float2 gridDistance = abs(frac(p/5.0 + 0.5)-0.5)/max(fwidth(p/5.0),0.001);
    float grid = 1-saturate(min(gridDistance.x,gridDistance.y));
    float3 land = _Color.rgb * (0.76 + 0.24*saturate(i.normal.y)) * (1-0.18*grid);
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
    float wave = sin(p.x*1.8+p.y*0.7+t) + 0.55*sin(p.y*2.6-p.x*0.4-t*1.2);
    float fade = saturate(1-length(p-_WorldSpaceCameraPos.xz)/180);
    float3 water = _Color.rgb * (1+0.20*wave*fade) + 0.055*saturate(wave-0.45)*fade;
    return float4(lerp(land,water,_Water),1);
}
#endif
ENDCG
} } }

