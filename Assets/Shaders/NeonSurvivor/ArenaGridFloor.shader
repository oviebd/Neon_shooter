Shader "NeonSurvivor/ArenaGridFloor"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (0.04, 0.06, 0.12, 1)
        _GridColor ("Grid Color", Color) = (0.4, 0.95, 1, 0.18)
        _CellSize ("Cell Size", Float) = 1
        _LineWidth ("Line Width", Float) = 0.035
        _CircuitStrength ("Circuit Node Strength", Range(0, 1)) = 0.12
        _Color ("Tint", Color) = (1, 1, 1, 1)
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
                float2 worldUv : TEXCOORD1;
                fixed4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _BaseColor;
            fixed4 _GridColor;
            fixed4 _Color;
            float _CellSize;
            float _LineWidth;
            float _CircuitStrength;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldUv = mul(unity_ObjectToWorld, v.vertex).xy / max(_CellSize, 0.001);
                o.color = v.color * _Color;
                return o;
            }

            float GridLine(float2 uv)
            {
                float2 grid = abs(frac(uv - 0.5) - 0.5);
                float2 line = fwidth(uv);
                float2 edge = smoothstep(float2(0, 0), line + _LineWidth, grid);
                return 1.0 - min(edge.x, edge.y);
            }

            float CircuitNode(float2 uv)
            {
                float2 cell = floor(uv);
                float hash = frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
                float2 local = frac(uv) - 0.5;
                float node = smoothstep(0.18, 0.02, length(local));
                return node * step(1.0 - _CircuitStrength, hash);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv) * i.color;
                float grid = GridLine(i.worldUv);
                float circuit = CircuitNode(i.worldUv);
                float pattern = saturate(grid + circuit * 0.65);
                fixed4 gridTint = _GridColor * pattern;
                fixed3 rgb = lerp(_BaseColor.rgb, gridTint.rgb, gridTint.a);
                return fixed4(rgb, tex.a * _BaseColor.a);
            }
            ENDCG
        }
    }
}
