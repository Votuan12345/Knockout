Shader "Custom/URP_MobileUnlitWithFresnel" {
    Properties {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Shininess ("Shininess", Range (0, 3)) = 0
        _MyColor ("Shine Color", Color) = (0.21176,0.898,1,0.6156)
        _AddTex ("Decal (RGB)", 2D) = "black" {}
        _AddTexLevel ("Decal Level", Range(0, 1)) = 0
    }

    SubShader {
        Tags { 
            "RenderType"="Opaque" 
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Geometry"
        }
        LOD 100

        Pass {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            // Hỗ trợ Fog và Lightmap trong URP
            #pragma multi_compile_fog
            #pragma multi_compile _ SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv           : TEXCOORD0;
                float2 staticLightmapUV : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings {
                float4 positionCS   : SV_POSITION;
                float2 uvMain       : TEXCOORD0;
                float2 uvAdd        : TEXCOORD1;
                float3 worldNormal  : TEXCOORD3;
                float3 worldPos     : TEXCOORD4;
                float2 lightmapUV   : TEXCOORD5;
                half fogFactor      : TEXCOORD6;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _AddTex_ST;
                half4 _MyColor;
                half _Shininess;
                half _AddTexLevel;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_AddTex);
            SAMPLER(sampler_AddTex);

            Varyings vert(Attributes input) {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);

                output.positionCS = vertexInput.positionCS;
                output.worldPos = vertexInput.positionWS;
                output.worldNormal = normalInput.normalWS;

                output.uvMain = input.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                output.uvAdd = input.uv * _AddTex_ST.xy + _AddTex_ST.zw;
                
                // Xử lý Lightmap UV
                #ifdef LIGHTMAP_ON
                    output.lightmapUV = input.staticLightmapUV * unity_LightmapST.xy + unity_LightmapST.zw;
                #endif

                output.fogFactor = ComputeFogFactor(vertexInput.positionCS.z);

                return output;
            }

            half4 frag(Varyings input) : SV_Target {
                UNITY_SETUP_INSTANCE_ID(input);

                // 1. Sample Main Texture
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uvMain);
                half3 finalColor = texColor.rgb;

                // 2. Xử lý Lightmap (Thay thế cho Pass VertexLM cũ)
                #ifdef LIGHTMAP_ON
                    half3 bakedIllumination = SampleLightmap(input.lightmapUV, input.worldNormal);
                    finalColor *= bakedIllumination;
                #endif

                // 3. Fresnel (Shine effect)
                float3 viewDir = normalize(GetWorldSpaceViewDir(input.worldPos));
                float3 N = normalize(input.worldNormal);
                half fresnelFactor = saturate(dot(viewDir, N));
                half fresnelAmount = _Shininess * (1.0 - fresnelFactor);
                finalColor += _MyColor.rgb * fresnelAmount;

                // 4. Decal Texture
                half4 decal = SAMPLE_TEXTURE2D(_AddTex, sampler_AddTex, input.uvAdd);
                finalColor += decal.rgb * decal.a * _AddTexLevel;

                // 5. Fog
                finalColor = MixFog(finalColor, input.fogFactor);

                return half4(finalColor, texColor.a);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}