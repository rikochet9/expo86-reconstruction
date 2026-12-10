Shader "Expo86/Faceted metal" {
SubShader { Tags { "RenderType"="Opaque" }
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 world:TEXCOORD1;};
v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.normal=UnityObjectToWorldNormal(v.normal);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
fixed4 frag(v2f i):SV_Target{
 float3 n=normalize(i.normal);float3 r=reflect(normalize(i.world-_WorldSpaceCameraPos),n);
 float sky=smoothstep(-.1,.16,r.y);
 float3 tint=lerp(float3(.09,.14,.16),lerp(float3(.74,.83,.85),float3(.20,.42,.56),saturate(r.y)),sky);
 float highlight=pow(saturate(dot(r,normalize(float3(-.65,.6,.4)))),18);
 return float4(tint*(.78+.22*saturate(n.y))+.82*highlight,1);
}
ENDCG
}

Pass {
    Tags { "LightMode"="ShadowCaster" }
    ZWrite On

    CGPROGRAM
    #pragma vertex shadowVert
    #pragma fragment shadowFrag
    #pragma multi_compile_shadowcaster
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
        SHADOW_CASTER_FRAGMENT(i)
    }
    ENDCG
}
} }
