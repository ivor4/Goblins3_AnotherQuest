Shader "Custom/DreamShader"
{
    Properties
    {
        _WaveStrength ("Wave Strength", Range(0, 0.02)) = 0.003
        _WaveSpeed ("Wave Speed", Range(0, 10)) = 0.6
        _VignetteIntensity ("Vignette Intensity", Range(0, 2)) = 0.35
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
            Name "DreamFullScreenPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _WaveStrength;
                float _WaveSpeed;
                float _VignetteIntensity;
            CBUFFER_END

            static const half3 GrayWeights = half3(0.2126h, 0.7152h, 0.0722h);

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 baseUV = input.texcoord;

                // 1. Ondulacion simetrica sin sesgo y acotada a [0, 1]
                float2 uv = baseUV;
                uv.x += sin(baseUV.y * 10.0 + _Time.y * _WaveSpeed) * _WaveStrength;
                uv.y += cos(baseUV.x * 10.0 + _Time.y * _WaveSpeed) * _WaveStrength;
                uv = saturate(uv);

                // 2. Muestreo del color de camara en URP
                half4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // 3. Mascara circular de desaturacion
                float dist = distance(baseUV, float2(0.5, 0.5));
                half vignette = (half)smoothstep(0.6, 0.5 - 0.3 * _VignetteIntensity, dist);

                // 4. Conversion a escala de grises Rec.709
                half gray = dot(col.rgb, GrayWeights);
                half4 grayCol = half4(gray, gray, gray, col.a);

                // 5. Mezcla final
                return lerp(grayCol, col, vignette);
            }
            ENDHLSL
        }
    }
}
