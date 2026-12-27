Shader "Custom/DrunkShader"
{
    Properties
    {
        _DistortionStrength ("Amplitud", Range(0, 0.1)) = 0.02
        _Frequency ("Frecuencia", Range(0, 20)) = 5
        _Speed ("Velocidad", Range(0, 10)) = 1
        _ColorTint ("Color de Fade", Color) = (0.05, 0.547, 0.202, 0.106)
        _TopBarCutoff ("Zona Juego Altura Normalizada", Range(0, 1)) = 0.9166
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "DrunkFullScreenPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _DistortionStrength;
                float _Frequency;
                float _Speed;
                half4 _ColorTint;
                float _TopBarCutoff;
            CBUFFER_END

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 baseUV = input.texcoord;

                // Altura normalizada desde la parte inferior (0 = abajo, 1 = arriba) independiente de API grafica
                #if UNITY_UV_STARTS_AT_TOP
                    float screenYFromBottom = 1.0 - baseUV.y;
                #else
                    float screenYFromBottom = baseUV.y;
                #endif

                if (screenYFromBottom > _TopBarCutoff)
                {
                    return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, baseUV);
                }

                // Distorsion ondulatoria simetrica sobre las coordenadas originales
                float2 uv = baseUV;
                uv.x += sin(baseUV.y * _Frequency + _Time.y * _Speed) * _DistortionStrength;
                uv.y += cos(baseUV.x * _Frequency + _Time.y * _Speed) * _DistortionStrength;

                #if UNITY_UV_STARTS_AT_TOP
                    float distortedYFromBottom = 1.0 - uv.y;
                #else
                    float distortedYFromBottom = uv.y;
                #endif

                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0 || distortedYFromBottom > _TopBarCutoff)
                {
                    return half4(0.0h, 0.0h, 0.0h, 1.0h);
                }

                half4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                col.rgb = lerp(col.rgb, _ColorTint.rgb, _ColorTint.a);
                return col;
            }
            ENDHLSL
        }
    }
}
