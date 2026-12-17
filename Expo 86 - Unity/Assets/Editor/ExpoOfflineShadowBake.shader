Shader "Hidden/Expo/OfflineStaticShadowBake"
{
    SubShader
    {
        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _ExpoBakeU, _ExpoBakeV, _ExpoBakeDepth;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float depth : TEXCOORD0;
            };

            Varyings Vertex(float3 positionOS : POSITION)
            {
                float4 world = float4(TransformObjectToWorld(positionOS), 1.0);
                float2 uv = float2(dot(_ExpoBakeU, world), dot(_ExpoBakeV, world));
                float depth = dot(_ExpoBakeDepth, world);
                #if UNITY_REVERSED_Z
                    float clipDepth = 1.0 - depth;
                #else
                    float clipDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, depth);
                #endif
                Varyings output;
                output.positionCS = float4(uv * 2.0 - 1.0, clipDepth, 1.0);
                output.depth = depth;
                return output;
            }

            float4 Fragment(Varyings input) : SV_Target
            {
                // Keep 1.0 reserved for the cleared no-caster value.
                float depth = clamp(input.depth, 0.0, 1.0 - 1.0 / 65025.0);
                float2 packed = frac(depth * float2(1.0, 255.0));
                packed.x -= packed.y / 255.0;
                return float4(packed, 0.0, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Cull Off
            ZWrite Off
            ZTest Always

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(uint id : SV_VertexID)
            {
                Varyings output;
                output.uv = float2((id << 1) & 2, id & 2);
                output.positionCS = float4(output.uv * 2.0 - 1.0, 0.5, 1.0);
                return output;
            }

            float4 Fragment(Varyings input) : SV_Target
            {
                return float4(input.uv, 0.0, 1.0);
            }
            ENDHLSL
        }
    }
}
