Shader "Expo86/Flag cloth"
{
    Properties
    {
        _MainTex ("Flag artwork", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Glossiness ("Smoothness", Range(0, 1)) = 0.08
        [HideInInspector] _FlagWind ("Wind enabled", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "DisableBatching"="True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            half4 _Color;
            half _Glossiness;
            float _FlagWind;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            float4 windData : TEXCOORD1;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct DepthVaryings
        {
            float4 positionCS : SV_POSITION;
            float3 normalWS : TEXCOORD0;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        void DeformFlag(inout Attributes vertex)
        {
            if (_FlagWind <= 0)
                return;

            const float3 hoistToFly = float3(-0.74, 0, 0.6726);
            const float3 acrossCloth = float3(0.6726, 0, 0.74);
            const float3 downCloth = float3(0, -1, 0);

            // UV1 stores distance from the hoist, pole phase, inverse length, and height fraction.
            float u = vertex.windData.x;
            float phase = vertex.windData.y;
            float inverseLength = vertex.windData.z;
            float v = vertex.windData.w;
            float time = _Time.y;
            // Ease only beside the attachment, then grow motion linearly across the cloth.
            const float hoistEase = 0.125;
            float t = saturate(u / hoistEase);
            float ease = t * t * (3.0 - 2.0 * t);
            float envelope = u * ease;
            float envelopeSlope = ease + u * 6.0 * t * (1.0 - t) / hoistEase;
            float mainWave = 7.5 * u + 4.1 * v + phase - 3.1415927 * time;
            float ripple = 17.0 * u - 5.4 * v + 1.7 * phase - 7.2 * time;
            float flutter = 9.8 * u - 3.5 * v + phase - 4.8 * time;
            float mainSin, mainCos, rippleSin, rippleCos, flutterSin, flutterCos;
            sincos(mainWave, mainSin, mainCos);
            sincos(ripple, rippleSin, rippleCos);
            sincos(flutter, flutterSin, flutterCos);

            float lateral = 0.22 * mainSin + 0.07 * rippleSin;
            float lift = 0.12 * flutterSin;
            vertex.positionOS.xyz += envelope * (lateral * acrossCloth - lift * downCloth);

            // Rebuild the surface normal from both directions of the deformed cloth.
            float face = dot(vertex.normalOS, acrossCloth) < 0 ? -1.0 : 1.0;
            float authoredSlope = -dot(vertex.normalOS, hoistToFly) / dot(vertex.normalOS, acrossCloth);
            float lateralU = envelopeSlope * lateral + envelope * (1.65 * mainCos + 1.19 * rippleCos);
            float liftU = envelopeSlope * lift + envelope * 1.176 * flutterCos;
            float lateralV = envelope * (0.902 * mainCos - 0.378 * rippleCos);
            float liftV = -envelope * 0.42 * flutterCos;
            float3 along = hoistToFly + (authoredSlope + lateralU * inverseLength) * acrossCloth
                + (0.10 - liftU) * inverseLength * downCloth;
            float3 down = (0.8 - liftV) * downCloth + lateralV * acrossCloth;
            vertex.normalOS = face * normalize(cross(along, down));
        }

        DepthVaryings DepthVert(Attributes input)
        {
            DepthVaryings output;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            DeformFlag(input);
            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            return output;
        }

        half4 DepthFrag(DepthVaryings input) : SV_Target
        {
            return input.positionCS.z;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ForwardVert
            #pragma fragment ForwardFrag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct ForwardVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half4 fogAndVertexLight : TEXCOORD3;
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                float4 shadowCoord : TEXCOORD4;
                #endif
                UNITY_VERTEX_OUTPUT_STEREO
            };

            ForwardVaryings ForwardVert(Attributes input)
            {
                ForwardVaryings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                DeformFlag(input);

                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.fogAndVertexLight = half4(ComputeFogFactor(position.positionCS.z),
                    VertexLighting(output.positionWS, output.normalWS));
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                output.shadowCoord = GetShadowCoord(position);
                #endif
                return output;
            }

            half4 ForwardFrag(ForwardVaryings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                InputData lighting = (InputData)0;
                lighting.positionWS = input.positionWS;
                lighting.positionCS = input.positionCS;
                lighting.normalWS = NormalizeNormalPerPixel(input.normalWS);
                lighting.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                lighting.shadowCoord = input.shadowCoord;
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                lighting.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #endif
                lighting.vertexLighting = input.fogAndVertexLight.yzw;
                lighting.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1), input.fogAndVertexLight.x);
                lighting.bakedGI = EvaluateAmbientProbeSRGB(lighting.normalWS);
                lighting.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                lighting.shadowMask = unity_ProbesOcclusion;

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb * _Color.rgb;
                surface.smoothness = _Glossiness;
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = 1;
                surface.alpha = 1;
                half4 color = UniversalFragmentPBR(lighting, surface);
                color.rgb = MixFog(color.rgb, lighting.fogCoord);
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment DepthFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            DepthVaryings ShadowVert(Attributes input)
            {
                DepthVaryings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                DeformFlag(input);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                float3 lightDirectionWS = _LightDirection;
                #endif
                float3 biasedPosition = ApplyShadowBias(positionWS, output.normalWS, lightDirectionWS);
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(biasedPosition));
                return output;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthNormalsFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"

            half4 DepthNormalsFrag(DepthVaryings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 normalWS = NormalizeNormalPerPixel(input.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                float2 octNormal = PackNormalOctQuadEncode(normalWS);
                return half4(PackFloat2To888(saturate(octNormal * 0.5 + 0.5)), 0);
                #else
                return half4(normalWS, 0);
                #endif
            }
            ENDHLSL
        }
    }
}
