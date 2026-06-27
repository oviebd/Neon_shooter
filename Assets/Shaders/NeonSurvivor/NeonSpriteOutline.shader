Shader "NeonSurvivor/NeonSpriteOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineThickness ("Outline Thickness", Range(0, 0.05)) = 0.01
        _RimBrightness ("Rim Brightness", Range(0, 2)) = 0.35
        _PulseBrightness ("Pulse Brightness", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                float4 worldPos : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineThickness;
            float _RimBrightness;
            float _PulseBrightness;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex);
                return o;
            }

            float SampleAlpha(float2 uv)
            {
                return tex2D(_MainTex, uv).a;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 sprite = tex2D(_MainTex, i.uv) * i.color;
                float alpha = sprite.a;

                float2 offset = _OutlineThickness * _MainTex_TexelSize.xy;
                float neighborAlpha =
                    SampleAlpha(i.uv + float2(offset.x, 0)) +
                    SampleAlpha(i.uv + float2(-offset.x, 0)) +
                    SampleAlpha(i.uv + float2(0, offset.y)) +
                    SampleAlpha(i.uv + float2(0, -offset.y)) +
                    SampleAlpha(i.uv + float2(offset.x, offset.y)) +
                    SampleAlpha(i.uv + float2(-offset.x, offset.y)) +
                    SampleAlpha(i.uv + float2(offset.x, -offset.y)) +
                    SampleAlpha(i.uv + float2(-offset.x, -offset.y));

                float outline = saturate(neighborAlpha * 0.125) * (1.0 - alpha);
                float rim = outline * _RimBrightness * _PulseBrightness;

                fixed3 rgb = sprite.rgb + rim * _OutlineColor.rgb * _OutlineColor.a;
                rgb = lerp(rgb, _OutlineColor.rgb, outline * _OutlineColor.a * _PulseBrightness);
                float finalAlpha = saturate(alpha + outline * _OutlineColor.a);
                return fixed4(rgb, finalAlpha);
            }
            ENDCG
        }
    }
}
