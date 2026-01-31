Shader "Synthwave/Skybox"
{
    Properties
    {
        _BottomColor ("Bottom Color (Horizon)", Color) = (0.502, 0, 0.502, 1)
        _MidColor ("Mid Color", Color) = (0.251, 0, 0.251, 1)
        _TopColor ("Top Color", Color) = (0, 0, 0, 1)
        _MidPoint ("Mid Point", Range(0, 1)) = 0.3
        _HorizonGlow ("Horizon Glow Intensity", Float) = 1.5
        _HorizonGlowWidth ("Horizon Glow Width", Range(0.001, 0.5)) = 0.05
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            float4 _BottomColor;
            float4 _MidColor;
            float4 _TopColor;
            float _MidPoint;
            float _HorizonGlow;
            float _HorizonGlowWidth;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.viewDir = v.vertex.xyz;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.viewDir);
                float y = dir.y;

                half4 color;

                if (y < 0)
                {
                    // Below horizon - dark ground color
                    color = _BottomColor * 0.2;
                }
                else if (y < _MidPoint)
                {
                    float t = y / _MidPoint;
                    color = lerp(_BottomColor, _MidColor, t);
                }
                else
                {
                    float t = (y - _MidPoint) / (1.0 - _MidPoint);
                    color = lerp(_MidColor, _TopColor, t);
                }

                // Add horizon glow - bright band right at the horizon
                float horizonFactor = exp(-abs(y) / _HorizonGlowWidth);
                color.rgb += _BottomColor.rgb * horizonFactor * _HorizonGlow;

                color.a = 1.0;
                return color;
            }
            ENDCG
        }
    }
    Fallback Off
}
