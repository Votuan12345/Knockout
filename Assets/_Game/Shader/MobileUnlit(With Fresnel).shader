Shader "Custom/URP_Unlit_Fresnel_Clean"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Shininess ("Shininess", Range (0.1, 8)) = 2
        _MyColor ("Fresnel Color", Color) = (0.2,0.9,1,1)
        _AddTex ("Decal (RGB)", 2D) = "black" {}
        _AddTexLevel ("Decal Level", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
            "Queue"="Geometry"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            // ===== KEYWORDS =====
            #pragma multi_compile_fog
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_instancing

            // ===== INCLUDES =====
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // ===== TEXTURES =====
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_AddTex);
            SAMPLER(sampler_AddTex);

            float4 _MainTex_ST;
            float4 _AddTex_ST;

            float _Shininess;
            float4 _MyColor;
            float _AddTexLevel;

            // ===== STRUCTS =====
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                float2 uvLM       : TEXCOORD1;

                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float2 uvAdd       : TEXCOORD1;
                float2 uvLM        : TEXCOORD2;
                float3 worldPos    : TEXCOORD3;
                float3 normalWS    : TEXCOORD4;
                float  fogFactor   : TEXCOORD5;

                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // ===== VERTEX =====
            Varyings vert (Attributes IN)
            {
                Varyings OUT;

                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.uvAdd = TRANSFORM_TEX(IN.uv, _AddTex);

                #ifdef LIGHTMAP_ON
                    OUT.uvLM = IN.uvLM * unity_LightmapST.xy + unity_LightmapST.zw;
                #else
                    OUT.uvLM = 0;
                #endif

                OUT.worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);

                OUT.fogFactor = ComputeFogFactor(OUT.positionHCS.z);

                return OUT;
            }

            // ===== FRAGMENT =====
            half4 frag (Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                // ===== Base =====
                half4 baseTex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                half3 col = baseTex.rgb;

                // ===== Lightmap =====
                #ifdef LIGHTMAP_ON
                    half3 baked = SampleLightmap(IN.uvLM, IN.normalWS);
                    col *= baked;
                #endif

                // ===== Fresnel (fixed version đẹp hơn) =====
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float3 N = normalize(IN.normalWS);

                float fresnel = pow(1.0 - saturate(dot(viewDir, N)), _Shininess);
                col += _MyColor.rgb * fresnel;

                // ===== Decal =====
                half4 decal = SAMPLE_TEXTURE2D(_AddTex, sampler_AddTex, IN.uvAdd);
                col += decal.rgb * decal.a * _AddTexLevel;

                // ===== Fog =====
                col = MixFog(col, IN.fogFactor);

                return half4(col, baseTex.a);
            }

            ENDHLSL
        }
    }

    FallBack Off
}