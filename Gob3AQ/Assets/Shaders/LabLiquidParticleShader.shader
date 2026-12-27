Shader "Custom/LabLiquidParticleShader"
{
    Properties
    {
        _MainColor ("Color del Liquido", Color) = (0.5, 0.1, 0.2, 0.85)
        _RimColor ("Color de Resalte / Borde", Color) = (0.8, 0.3, 0.4, 1.0)
        _FlowSpeed ("Velocidad del Flujo", Float) = 3.0
        _WaveFreq ("Frecuencia de Onda", Float) = 8.0
        _WaveDistort ("Fuerza de Distorsion", Range(0, 0.2)) = 0.05
        _EdgeFalloff ("Nitidez del Borde", Range(0.5, 5.0)) = 1.8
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
        ZWrite Off
        Cull Off

        Pass
        {
            Name "LabLiquidParticle"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _MainColor;
                half4 _RimColor;
                float _FlowSpeed;
                float _WaveFreq;
                float _WaveDistort;
                float _EdgeFalloff;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // u: ancho del ribbon (0 a 1), v: longitud del chorro (0 a 1)
                float u = input.uv.x;
                float v = input.uv.y;

                // Animacion de flujo vertical acompasada por el tiempo
                float flowTime = _Time.y * _FlowSpeed;

                // Ondulacion senoidal combinada
                float wave1 = sin(v * _WaveFreq - flowTime);
                float wave2 = cos(v * (_WaveFreq * 1.5) - (flowTime * 1.3));
                float combinedWave = (wave1 + wave2 * 0.5) * _WaveDistort;

                // Distorsion del eje transversal (U)
                float distortedU = u + combinedWave;

                // Distancia normalizada desde el centro del chorro (0 en centro, 1 en bordes)
                float distFromCenter = abs(distortedU - 0.5) * 2.0;

                // Transparencia suavizada en los extremos controlada por _EdgeFalloff
                float edgeStart = saturate(1.0 - (0.54 / max(_EdgeFalloff, 0.5)));
                half alphaMask = (half)(1.0 - smoothstep(edgeStart, 1.0, distFromCenter));

                // Variacion de transparencia a lo largo del cuerpo del liquido
                half waveAlpha = (half)(0.8 + 0.2 * sin(v * (_WaveFreq * 2.0) - flowTime));

                // Resalte en el centro para dar sensacion de volumen
                half innerHighlight = (half)pow(saturate(1.0 - distFromCenter), 2.5);

                // Mezcla de color base + reflejo interior (sin multiplicar _MainColor.a dos veces)
                half3 finalRgb = lerp(_MainColor.rgb, _RimColor.rgb, innerHighlight) * input.color.rgb;
                half finalAlpha = _MainColor.a * alphaMask * waveAlpha * input.color.a;

                return half4(finalRgb, finalAlpha);
            }
            ENDHLSL
        }
    }
}
