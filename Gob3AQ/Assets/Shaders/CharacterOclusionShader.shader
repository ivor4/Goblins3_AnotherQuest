Shader "Custom/CharacterOclusion"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _Color ("Tint", Color) = (1,1,1,1)
        [PerRendererData] _BlurAmount ("Blur Amount", Range(0, 1)) = 0

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "RenderPipeline" = "UniversalPipeline"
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
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "SpriteUnlitBlur"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _MainTex_TexelSize;
                half4 _Color;
                half _BlurAmount;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();

                float3 posOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                output.positionCS = TransformObjectToHClip(posOS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // Fast path: sin blur evitamos 8 lecturas de textura innecesarias
                if (_BlurAmount <= 0.0001h)
                {
                    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                }

                // Radio de blur en texels independiente de resolucion y relacion de aspecto
                float2 blurOffset = _MainTex_TexelSize.xy * (_BlurAmount * 1.5);
                half brightnessAmount = saturate(1.0h - (_BlurAmount * 0.6004h));
                half4 brightness = half4(brightnessAmount, brightnessAmount, brightnessAmount, 1.0h);

                static const float2 offsets[9] = {
                    float2(-1.0, -1.0), float2(0.0, -1.0), float2(1.0, -1.0),
                    float2(-1.0,  0.0), float2(0.0,  0.0), float2(1.0,  0.0),
                    float2(-1.0,  1.0), float2(0.0,  1.0), float2(1.0,  1.0)
                };

                static const half weights[9] = {
                    1.0h, 2.0h, 1.0h,
                    2.0h, 4.0h, 2.0h,
                    1.0h, 2.0h, 1.0h
                };

                half4 col = 0.0h;

                [unroll]
                for (int j = 0; j < 9; j++)
                {
                    float2 sampleUV = input.uv + offsets[j] * blurOffset;
                    col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, sampleUV) * weights[j];
                }

                // Suma de pesos del kernel gaussiano 3x3 = 16.0
                col *= 0.0625h;
                col *= input.color * brightness;

                return col;
            }
            ENDHLSL
        }
    }
}
