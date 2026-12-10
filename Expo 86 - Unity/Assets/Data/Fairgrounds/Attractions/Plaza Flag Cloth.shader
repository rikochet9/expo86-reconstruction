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
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard vertex:DeformFlag addshadow

        sampler2D _MainTex;
        fixed4 _Color;
        half _Glossiness;
        float _FlagWind;

        struct Input
        {
            float2 uv_MainTex;
        };

        void DeformFlag(inout appdata_full vertex)
        {
            if (_FlagWind <= 0)
                return;

            const float3 hoistToFly = float3(-0.74, 0, 0.6726);
            const float3 acrossCloth = float3(0.6726, 0, 0.74);
            const float3 downCloth = float3(0, -1, 0);

            // UV1 stores distance from the hoist, pole phase, inverse length, and height fraction.
            float u = vertex.texcoord1.x;
            float phase = vertex.texcoord1.y;
            float inverseLength = vertex.texcoord1.z;
            float v = vertex.texcoord1.w;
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
            vertex.vertex.xyz += envelope * (lateral * acrossCloth - lift * downCloth);

            // Rebuild the surface normal from both directions of the deformed cloth.
            float face = dot(vertex.normal, acrossCloth) < 0 ? -1.0 : 1.0;
            float authoredSlope = -dot(vertex.normal, hoistToFly) / dot(vertex.normal, acrossCloth);
            float lateralU = envelopeSlope * lateral + envelope * (1.65 * mainCos + 1.19 * rippleCos);
            float liftU = envelopeSlope * lift + envelope * 1.176 * flutterCos;
            float lateralV = envelope * (0.902 * mainCos - 0.378 * rippleCos);
            float liftV = -envelope * 0.42 * flutterCos;
            float3 along = hoistToFly + (authoredSlope + lateralU * inverseLength) * acrossCloth
                + (0.10 - liftU) * inverseLength * downCloth;
            float3 down = (0.8 - liftV) * downCloth + lateralV * acrossCloth;
            vertex.normal = face * normalize(cross(along, down));
        }

        void surf(Input input, inout SurfaceOutputStandard surface)
        {
            surface.Albedo = tex2D(_MainTex, input.uv_MainTex).rgb * _Color.rgb;
            surface.Smoothness = _Glossiness;
            surface.Alpha = 1;
        }
        ENDCG
    }

    FallBack "Diffuse"
}
