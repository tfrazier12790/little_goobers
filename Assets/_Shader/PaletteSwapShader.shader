Shader "Custom/PaletteSwapShader"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}

        _SourceColor0 ("Source Color 0", Color) = (1,1,1,1)
        _SourceColor1 ("Source Color 1", Color) = (1,1,1,1)
        _SourceColor2 ("Source Color 2", Color) = (1,1,1,1)
        _SourceColor3 ("Source Color 3", Color) = (1,1,1,1)
        _SourceColor4 ("Source Color 4", Color) = (1,1,1,1)

        _TargetColor0 ("Target Color 0", Color) = (1,1,1,1)
        _TargetColor1 ("Target Color 1", Color) = (1,1,1,1)
        _TargetColor2 ("Target Color 2", Color) = (1,1,1,1)
        _TargetColor3 ("Target Color 3", Color) = (1,1,1,1)
        _TargetColor4 ("Target Color 4", Color) = (1,1,1,1)

        _Tolerance("Tolerance", Range(0, 0.5)) = 0.001
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _SourceColor0, _SourceColor1, _SourceColor2, _SourceColor3, _SourceColor4;
            float4 _TargetColor0, _TargetColor1, _TargetColor2, _TargetColor3, _TargetColor4;
            float _Tolerance;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 SwapColor(float4 col)
            {
                if(all(abs(col.rgb - _SourceColor0.rgb) < _Tolerance)) return float4(_TargetColor0.rgb, col.a);
                if(all(abs(col.rgb - _SourceColor1.rgb) < _Tolerance)) return float4(_TargetColor1.rgb, col.a);
                if(all(abs(col.rgb - _SourceColor2.rgb) < _Tolerance)) return float4(_TargetColor2.rgb, col.a);
                if(all(abs(col.rgb - _SourceColor3.rgb) < _Tolerance)) return float4(_TargetColor3.rgb, col.a);
                if(all(abs(col.rgb - _SourceColor4.rgb) < _Tolerance)) return float4(_TargetColor4.rgb, col.a);

                return col;
            }

            float4 frag (v2f i) : SV_Target 
            {
                float4 col = tex2D(_MainTex, i.uv);
                return SwapColor(col);
            }
            ENDCG
        }
    }
}
