Shader "Synthwave/GradientLine"
{
    Properties
    {
        _Color1 ("Center Color", Color) = (1, 1, 1, 1)
        _Color2 ("Edge Color", Color) = (0, 0.4, 1, 1)
        _EmissionIntensity ("Emission Intensity", Float) = 3.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off

        Pass
        {
            Name "GradientLine"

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
                float4 _Color1;
                float4 _Color2;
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
                float edgeDist = abs(input.uv.x - 0.5) * 2.0;
                float3 color = lerp(_Color1.rgb, _Color2.rgb, edgeDist);
                return half4(color * _EmissionIntensity, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
