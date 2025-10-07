// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)

Shader "UI/Journal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _CurrentPageData ("Current Page", 2D) = "white" {}
        _NextPageData ("Next Page", 2D) = "white" {}
        _NormalPage1Data ("1 Page Normal", 2D) = "black" {}
        _NormalPage2Data ("2 Page Normal", 2D) = "black" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Progress ("Progress", float) = 0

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
            Name "Default"
        HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0


            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"
            
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            
            struct Attributes
            {
                float3 vertex : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float4 color    : COLOR;
                float2 texcoord  : TEXCOORD0;
                float3 worldPosition : TEXCOORD1;
            };

            sampler2D _NormalPage1Data;
            sampler2D _NormalPage2Data;
            sampler2D _CurrentPageData;
            sampler2D _NextPageData;
            sampler2D _MainTex;
            float4 _Color;
            float4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            Varyings vert(Attributes v)
            {
                Varyings OUT;
                OUT.worldPosition = v.vertex;
                OUT.vertex = TransformObjectToHClip(OUT.worldPosition);

                OUT.texcoord = v.texcoord;

                OUT.color = v.color * _Color;
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                half4 color = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;

                float2 relativeUv = IN.texcoord;
                float2 nextPageUv = float2(0, 0);
                float index = floor(IN.texcoord.x * 5.0);
                relativeUv.x *= 5.0;
                relativeUv.x -= index;
                nextPageUv = relativeUv;
                if (abs(index - 4) <= 0.01)
                {
                    if (relativeUv.x < 0.5)
                    {
                        float2 pageCorner = float2(relativeUv.x - 0.09, relativeUv.y - 0.17);
                        if (atan2(pageCorner.x, -pageCorner.y) > 1.3)
                        {
                            if (nextPageUv.x < 0.5)
                            {
                                nextPageUv.y += (nextPageUv.x - 0.5) * 0.35;
                                nextPageUv.x -= (nextPageUv.x - 0.5) * 0.1;
                            }
                            relativeUv = 0;
                        }else{
                            nextPageUv = 0;
                        }
                    }else
                    {
                        relativeUv = 0;
                    }
                }
                if (abs(index - 3) <= 0.01)
                {
                    if (relativeUv.x < 0.5)
                    {
                        float2 pageCorner = float2(relativeUv.x - 0.29, relativeUv.y - 0.25);
                        if (atan2(pageCorner.x, -pageCorner.y) > 0.8)
                        {
                            if (nextPageUv.x < 0.5)
                            {
                                nextPageUv.y += (nextPageUv.x - 0.5) * 1.05;
                                nextPageUv.x += (nextPageUv.x - 0.5) * 1.4;
                            }
                            relativeUv = 0;
                        }else{
                            nextPageUv = 0;
                        }
                    }else
                    {
                        relativeUv = 0;
                    }
                }
                if (abs(index - 2) <= 0.01)
                {
                    float2 pageCorner = float2(-relativeUv.x + 0.71, relativeUv.y - 0.25);
                    if (atan2(pageCorner.x, -pageCorner.y) > 0.8)
                    {
                        nextPageUv = 0;
                    }
                    
                    if (relativeUv.x >= 0.5)
                    {
                        relativeUv.y -= (relativeUv.x - 0.5) * 1.05;
                        relativeUv.x += (relativeUv.x - 0.5) * 1.4;
                    }
                }
                if (abs(index - 1) <= 0.01)
                {
                    float2 pageCorner = float2(-relativeUv.x + 0.91, relativeUv.y - 0.16);
                    if (atan2(pageCorner.x, -pageCorner.y) > 1.3)
                    {
                        nextPageUv = 0;
                    }
                    
                    if (relativeUv.x >= 0.5)
                    {
                        relativeUv.y -= (relativeUv.x - 0.5) * 0.35;
                        relativeUv.x += (relativeUv.x - 0.5) * 0.1;
                    }
                }
                
                // float2 pageUv = tex2D(_NormalPage1Data, IN.texcoord);
                // pageUv.x = pow(pageUv.x, 2.2);
                // pageUv.y = pow(pageUv.y, 2.2);
                float4 pageColor = tex2D(_CurrentPageData, relativeUv);
                
                
                // float2 nextPageUv = tex2D(_NormalPage2Data, IN.texcoord);
                // nextPageUv.x = pow(nextPageUv.x, 2.2);
                // nextPageUv.y = pow(nextPageUv.y, 2.2);
                float4 nextPageColor = tex2D(_NextPageData, nextPageUv);
                if (nextPageUv.x == 0 && nextPageUv.y == 0)
                    nextPageColor.a = 0;

                color = lerp(color, pageColor, pageColor.a);
                color = lerp(color, nextPageColor, nextPageColor.a);
                
                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (color.a - 0.001);
                #endif

                return color;
            }
        ENDHLSL
        }
    }
}