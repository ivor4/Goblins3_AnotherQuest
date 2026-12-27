Shader "Custom/LabLiquidSpriteShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)

        [Header(Distortion Settings)]
        _WaveSpeed ("Velocidad de Onda", Float) = 2.5
        _WaveFreq ("Frecuencia Espacial", Float) = 12.0
        _WaveStrength ("Intensidad de Distorsion", Range(0.0, 0.2)) = 0.03

        [Header(Direction and Flow)]
        _FlowDirection ("Direccion del Flujo (XY)", Vector) = (0.0, -0.5, 0, 0)
        _Turbulence ("Turbulencia Cruzada", Range(0.0, 2.0)) = 0.8

        [Header(Alpha Modulation)]
        _MinAlpha ("Alfa Minimo (Huecos)", Range(0.0, 1.0)) = 0.35
        _MaxAlpha ("Alfa Maximo (Densidad)", Range(0.0, 1.0)) = 1.0
        _AlphaContrast ("Contraste de Turbulencia", Range(0.5, 4.0)) = 1.5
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

        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            Name "LabLiquidSprite"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON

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
                float2 worldPos   : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                float _WaveSpeed;
                float _WaveFreq;
                float _WaveStrength;
                float4 _FlowDirection;
                float _Turbulence;
                half _MinAlpha;
                half _MaxAlpha;
                half _AlphaContrast;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();

                float3 posOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                float3 posWS = TransformObjectToWorld(posOS);

                output.positionCS = TransformWorldToHClip(posWS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.worldPos = posWS.xy;
                output.color = input.color * _Color * unity_SpriteColor;

                #ifdef PIXELSNAP_ON
                    float2 pixelPos = round(((output.positionCS.xy / output.positionCS.w) * 0.5 + 0.5) * _ScreenParams.xy);
                    output.positionCS.xy = ((pixelPos / _ScreenParams.xy) * 2.0 - 1.0) * output.positionCS.w;
                #endif

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float time = _Time.y * _WaveSpeed;

                // 1. Coordenadas base en espacio de mundo y flujo temporal
                float2 coords = input.worldPos * _WaveFreq + _FlowDirection.xy * time;

                // 2. Ondas cruzadas
                float waveX = sin(coords.y + time) + cos(coords.x * 0.5 + time * 1.3) * _Turbulence;
                float waveY = cos(coords.x + time * 0.8) + sin(coords.y * 0.7 + time * 1.1) * _Turbulence;

                // 3. Offset de distorsion UV
                float2 distortion = float2(waveX, waveY) * _WaveStrength;
                float2 distortedUV = input.uv + distortion;
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, distortedUV) * input.color;

                // 4. Modulacion de alfa por turbulencia interna
                float rawDensity = (waveX + waveY) / (2.0 * (1.0 + _Turbulence));
                half normalizedDensity = (half)saturate(rawDensity * 0.5 + 0.5);

                half densityFactor = pow(normalizedDensity, _AlphaContrast);
                half alphaModifier = lerp(_MinAlpha, _MaxAlpha, densityFactor);

                c.a *= alphaModifier;

                // 5. Pre-multiplied alpha
                c.rgb *= c.a;

                return c;
            }
            ENDHLSL
        }
    }
}
