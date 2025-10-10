Shader "Custom/Reflection"
{
    Properties
    {
        _MainTex("Diffuse", 2D) = "white" {}
    }
    SubShader
    {
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        // #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        ENDHLSL

        Tags { "RenderType"="Opaque" }
        LOD 100
        ZWrite Off Cull Off
        Pass
        {
            Name "ColorBlitPass"
        
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
    
            TEXTURE2D_X(_MainTex);
            SAMPLER(sampler_MainTex);
            // FRAMEBUFFER_INPUT_X_HALF(0);

            struct Attributes
            {
                uint vertexID : SV_VertexID;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 texcoord   : TEXCOORD0;
            };
            
            Varyings Vert(Attributes input)
            {
                Varyings output;
                // UNITY_SETUP_INSTANCE_ID(input);
                // UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            
                float4 pos = GetFullScreenTriangleVertexPosition(input.vertexID);
                float2 uv  = GetFullScreenTriangleTexCoord(input.vertexID);
            
                output.positionCS = pos;
                output.texcoord = uv;
                // output.texcoord   = DYNAMIC_SCALING_APPLY_SCALEBIAS(uv);
            
                return output;
            }
            
            half4 frag (Varyings input) : SV_Target
            {
                // half4 colorFromPreviousRenderPass = LOAD_FRAMEBUFFER_X_INPUT(0, input.positionCS.xy);
                
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.texcoord);
                // UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                // float4 colorA = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, float2(input.texcoord.x, 1 - input.texcoord.y));
                // float4 colorB = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, input.texcoord);
                // return lerp(colorA, colorB, 0.5);
            }
            ENDHLSL
        }
    }
}