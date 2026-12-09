Shader "Expo86/Waterfront review surface" {
Properties {
    _Color ("Base color", Color) = (0.65,0.65,0.65,1)
    _Water ("Water surface", Range(0,1)) = 0
}
SubShader { Tags { "RenderType"="Opaque" }
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; };
float4 _Color;
float _Water;
v2f vert(appdata_base v) {
    v2f o;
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
    float wave = sin(p.x*1.8+p.y*0.7+t) + 0.55*sin(p.y*2.6-p.x*0.4-t*1.2);
    float fade = saturate(1-length(p-_WorldSpaceCameraPos.xz)/180);
    float3 water = _Color.rgb * (1+0.20*wave*fade) + 0.055*saturate(wave-0.45)*fade;
    return float4(lerp(land,water,_Water),1);
}
ENDCG
} } }

