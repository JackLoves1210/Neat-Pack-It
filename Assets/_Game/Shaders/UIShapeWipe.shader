// Màn chuyển cảnh: phủ kín một màu, khoét một lỗ theo hình _MaskTex (alpha) quanh _Hole.xy; lỗ co về 0 = che hết màn.
// Dùng trên một Image phủ toàn màn (uv 0..1). ScreenWipe.cs điều khiển _Hole / _Aspect.
Shader "NeatPack/UIShapeWipe"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _MaskTex ("Hole Shape (alpha)", 2D) = "white" {}
        _Hole ("Hole: centre x, centre y, height (screen heights), shape aspect", Vector) = (0.5, 0.5, 0, 1)
        _Aspect ("Screen width / height", Float) = 0.5625
        _PatternTex ("Pattern tile (alpha)", 2D) = "black" {}
        _Pattern ("Pattern: tiles per screen height, offset x, offset y, strength", Vector) = (4.5, 0, 0, 0)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;
            sampler2D _MaskTex;
            float4 _Hole;
            float _Aspect;
            sampler2D _PatternTex;
            float4 _Pattern;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                half4 c = i.color;
                // Hoạ tiết lặp, sáng hơn nền một chút, trôi chéo (frac: ảnh không cần wrap Repeat; mép ô trong suốt nên không lộ đường nối)
                float2 puv = float2(i.texcoord.x * _Aspect, i.texcoord.y) * _Pattern.x + _Pattern.yz;
                c.rgb = lerp(c.rgb, half3(1, 1, 1), tex2D(_PatternTex, frac(puv)).a * _Pattern.w);
                float2 p = i.texcoord - _Hole.xy;
                p.x *= _Aspect;                                  // về đơn vị "chiều cao màn" để hình không méo
                p /= max(_Hole.z, 0.0001);
                float2 muv = float2(p.x / _Hole.w, p.y) + 0.5;
                float inside = step(0.0, muv.x) * step(muv.x, 1.0) * step(0.0, muv.y) * step(muv.y, 1.0);
                c.a *= 1.0 - tex2D(_MaskTex, muv).a * inside * step(0.0005, _Hole.z);
                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a - 0.001);
                #endif
                return c;
            }
            ENDCG
        }
    }
}
