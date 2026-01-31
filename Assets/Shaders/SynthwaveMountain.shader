Shader "Synthwave/Mountain"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.01, 0.01, 0.04, 1)
        _WireColor ("Wire Color", Color) = (0.0, 0.6, 1.0, 1)
        _WireWidth ("Wire Width", Float) = 1.5
        _EmissionIntensity ("Emission Intensity", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off

        Pass
        {
            Name "SynthwaveMountain"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR; // barycentric coordinates in RGB
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 bary : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _WireColor;
                float _WireWidth;
                float _EmissionIntensity;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.bary = input.color.rgb;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 bary = input.bary;
                float3 d = fwidth(bary);

                // smoothstep from edge (bary=0) outward; result is 0 at edge, 1 in interior
                float3 edgeDist = smoothstep(float3(0, 0, 0), d * _WireWidth, bary);
                float interior = min(edgeDist.x, min(edgeDist.y, edgeDist.z));
                float wire = 1.0 - interior;

                // Blend between dark base fill and bright wireframe lines
                half3 wireCol = _WireColor.rgb * _EmissionIntensity;
                half3 color = lerp(_BaseColor.rgb, wireCol, wire);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
