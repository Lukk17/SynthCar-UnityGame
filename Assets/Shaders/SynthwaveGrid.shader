Shader "Synthwave/Grid"
{
    Properties
    {
        _GridColor ("Grid Color", Color) = (0.502, 0, 0.502, 1)
        _BackgroundColor ("Background Color", Color) = (0.02, 0, 0.02, 1)
        _GridSize ("Grid Size", Float) = 10.0
        _LineWidth ("Line Width", Float) = 0.5
        _ZOffset ("Z Offset", Float) = 0.0
        _EmissionIntensity ("Emission Intensity", Float) = 3.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "SynthwaveGrid"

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
                float4 _GridColor;
                float4 _BackgroundColor;
                float _GridSize;
                float _LineWidth;
                float _ZOffset;
                float _EmissionIntensity;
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
                float2 worldXZ = float2(input.worldPos.x, input.worldPos.z + _ZOffset);

                // Distance from nearest grid line
                float2 gridPos = abs(frac(worldXZ / _GridSize + 0.5) - 0.5) * _GridSize;

                // Anti-aliasing width based on screen-space derivatives
                float2 fw = fwidth(worldXZ);
                float halfWidth = _LineWidth * 0.5;

                float lineX = 1.0 - smoothstep(halfWidth - fw.x * 0.5, halfWidth + fw.x * 0.5, gridPos.x);
                float lineZ = 1.0 - smoothstep(halfWidth - fw.y * 0.5, halfWidth + fw.y * 0.5, gridPos.y);
                float gridLine = saturate(max(lineX, lineZ));

                half4 color = lerp(_BackgroundColor, half4(_GridColor.rgb * _EmissionIntensity, 1.0), gridLine);
                color.a = 1.0;
                return color;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
