Shader "Twin Edge/URP/Shallow Sewer Water"
{
    Properties
    {
        _ColorA("Sediment", Color) = (.10, .12, .053, 1)
        _ColorB("Surface reflection", Color) = (.24, .27, .115, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ColorA;
                half4 _ColorB;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float across : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.across = input.uv.x;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 position = input.positionWS.xz;
                float2 longWave = float2(4.1, 2.9);
                float2 crossWave = float2(-8.4, 5.8);
                float2 smallWave = float2(13.8, 9.5);
                float time = _Time.y;
                float3 phases = float3(dot(position, longWave) + time * 1.6,
                    dot(position, crossWave) + time * 2.15, dot(position, smallWave) + time * 2.8);
                float3 slopes = cos(phases) * float3(.025, .009, .004);
                float2 gradient = longWave * slopes.x + crossWave * slopes.y + smallWave * slopes.z;
                half3 normal = normalize(float3(-gradient.x, 1, -gradient.y));
                half3 eye = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half grazing = 1 - saturate(dot(normal, eye));
                half reflection = grazing * grazing;
                half ripples = saturate(.5 + dot(sin(phases), float3(.28, .12, .10)));
                half bank = smoothstep(.37, .5, abs(input.across - .5));
                half3 color = lerp(_ColorA.rgb, _ColorB.rgb, (.13 + reflection * .42) * ripples);
                return half4(color * (1 - bank * .35), 1);
            }
            ENDHLSL
        }
    }
}
