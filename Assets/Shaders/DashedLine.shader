Shader "Synthwave/DashedLine"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _EmissionIntensity ("Emission Intensity", Float) = 4.0
        _DashLength ("Dash Length", Float) = 5.0
        _GapLength ("Gap Length", Float) = 5.0
        _ZOffset ("Z Offset", Float) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off

        Pass
        {
            Name "DashedLine"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _EmissionIntensity;
                float _DashLength;
                float _GapLength;
                float _ZOffset;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.worldPos = posInputs.positionWS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float worldZ = input.worldPos.z + _ZOffset;
                float pattern = fmod(abs(worldZ), _DashLength + _GapLength);
                clip(_DashLength - pattern);
                return half4(_Color.rgb * _EmissionIntensity, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
