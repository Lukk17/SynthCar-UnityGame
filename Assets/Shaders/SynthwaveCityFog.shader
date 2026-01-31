Shader "Synthwave/CityFog"
{
    Properties
    {
        _FogColor ("Fog Color", Color) = (0.5, 0, 0.5, 1)
        _Density ("Density", Range(0, 1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "CityFog"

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
                float4 _FogColor;
                float _Density;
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
                // UV.y: 0 at bottom, 1 at top
                // Dense at bottom, fades to transparent at top
                float fade = saturate(1.0 - input.uv.y);
                float alpha = fade * fade * _Density; // quadratic falloff for soft edge
                return half4(_FogColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
