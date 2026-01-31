Shader "Synthwave/Sun"
{
    Properties
    {
        _BottomColor ("Bottom Color", Color) = (0.502, 0, 0.502, 1)
        _TopColor ("Top Color", Color) = (1, 0.647, 0, 1)
        _StripeColor1 ("Stripe Color Bright", Color) = (1, 0, 1, 1)
        _StripeColor2 ("Stripe Color Dark", Color) = (0.502, 0, 0.502, 1)
        _StripeWidth ("Stripe UV Width", Float) = 0.033
        _EmissionIntensity ("Emission Intensity", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "SynthwaveSun"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BottomColor;
                float4 _TopColor;
                float4 _StripeColor1;
                float4 _StripeColor2;
                float _StripeWidth;
                float _EmissionIntensity;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 centered = input.uv - 0.5;
                float dist = length(centered);

                // Soft circle edge
                float edgeSoftness = fwidth(dist) * 2.0;
                float circleMask = 1.0 - smoothstep(0.5 - edgeSoftness, 0.5, dist);

                // Discard fully transparent pixels
                if (circleMask < 0.01) discard;

                // Vertical gradient from bottom violet to top orange
                half4 color = lerp(_BottomColor, _TopColor, input.uv.y);

                // 3 horizontal stripes evenly spaced at 1/4, 2/4, 3/4 height
                float halfStripe = _StripeWidth * 0.5;
                half4 stripeColor = lerp(_StripeColor1, _StripeColor2, 0.5);

                float stripe1 = smoothstep(halfStripe, halfStripe * 0.3, abs(input.uv.y - 0.25));
                float stripe2 = smoothstep(halfStripe, halfStripe * 0.3, abs(input.uv.y - 0.50));
                float stripe3 = smoothstep(halfStripe, halfStripe * 0.3, abs(input.uv.y - 0.75));
                float stripeFactor = saturate(stripe1 + stripe2 + stripe3);

                color = lerp(color, stripeColor, stripeFactor);

                // Apply emission intensity for bloom
                color.rgb *= _EmissionIntensity;
                color.a = circleMask;

                return color;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
