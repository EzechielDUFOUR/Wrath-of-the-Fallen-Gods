Shader "Custom/TerrainShader"
{
    Properties
    {
        _GrassTex ("Grass Texture", 2D) = "white" {}
        _RockTex ("Rock Texture", 2D) = "white" {}

        _MinHeight ("Min Height", Float) = -150
        _MaxHeight ("Max Height", Float) = 0
        _BlendStrength ("Blend Strength", Float) = 10
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "RenderPipeline"="UniversalPipeline"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #pragma prefer_hlslcc gles
            #pragma exclude_renderers d3d11_9x

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_GrassTex);
            SAMPLER(sampler_GrassTex);

            TEXTURE2D(_RockTex);
            SAMPLER(sampler_RockTex);

            CBUFFER_START(UnityPerMaterial)
                float _MinHeight;
                float _MaxHeight;
                float _BlendStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float4 shadowCoord : TEXCOORD2;
                float2 uv : TEXCOORD3;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;

                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionHCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.shadowCoord = TransformWorldToShadowCoord(o.positionWS);
                o.uv = v.uv;

                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float h = saturate(
                    (i.positionWS.y - _MinHeight) /
                    (_MaxHeight - _MinHeight)
                );

                float blend = smoothstep(
                    0.5 - 0.5 / _BlendStrength,
                    0.5 + 0.5 / _BlendStrength,
                    h
                );

                float2 uv = i.uv * 10;

                half4 grass = SAMPLE_TEXTURE2D(_GrassTex, sampler_GrassTex, uv);
                half4 rock = SAMPLE_TEXTURE2D(_RockTex, sampler_RockTex, uv);

                half4 col = lerp(rock, grass, blend);

                Light mainLight = GetMainLight(i.shadowCoord);

                float3 normal = normalize(i.normalWS);

                float NdotL = saturate(dot(normal, mainLight.direction));

                col.rgb *= mainLight.color *
                           NdotL *
                           mainLight.shadowAttenuation;

                return col;
            }

            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}