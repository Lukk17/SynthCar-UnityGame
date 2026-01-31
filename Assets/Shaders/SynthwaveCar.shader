Shader "Synthwave/Car"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.02, 0.02, 0.03, 1)
        _RimColor ("Rim Color", Color) = (1, 0.1, 0.1, 1)
        _RimPower ("Rim Power", Float) = 3.0
        _EmissionIntensity ("Emission Intensity", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "SynthwaveCar"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldViewDir : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _RimColor;
                float _RimPower;
                float _EmissionIntensity;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.worldNormal = TransformObjectToWorldNormal(input.normalOS);
                output.worldViewDir = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.worldNormal);
                float3 viewDir = normalize(input.worldViewDir);

                // Fresnel rim effect - edges glow with neon color
                float rim = 1.0 - saturate(dot(viewDir, normal));
                rim = pow(rim, _RimPower);

                half3 color = _BaseColor.rgb + rim * _RimColor.rgb * _EmissionIntensity;

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
