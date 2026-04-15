Shader "Custom/MobileUnlitWithFresnel" {
    Properties {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _Shininess ("Shininess", Range (0, 3)) = 0
        _MyColor ("Shine Color", Color) = (0.21176,0.898,1,0.6156)
        _AddTex ("Decal (RGB)", 2D) = "black" {}
        _AddTexLevel ("Decal Level", Range(0, 1)) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 100

        // Non-lightmapped (vertex) pass - unlit with Fresnel
        Pass {
            Tags { "LightMode" = "Vertex" }
            Lighting Off

            CGPROGRAM
            #pragma vertex vertNoLM
            #pragma fragment fragNoLM
            #pragma target 2.0
            #include "UnityCG.cginc"
            #pragma multi_compile_fog
            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))

            // uniforms
            float4 _MainTex_ST;
            sampler2D _MainTex;
            float4 _AddTex_ST;
            sampler2D _AddTex;
            float _Shininess;
            fixed4 _MyColor;
            float _AddTexLevel;

            // vertex shader input data
            struct appdata {
                float3 pos : POSITION;
                float3 normal : NORMAL;
                float3 uv0 : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // vertex-to-fragment interpolators
            struct v2fNoLM {
                float2 uvMain : TEXCOORD0;
        #if USING_FOG
                fixed fog : TEXCOORD1;
                float2 uvAdd : TEXCOORD2;
                float3 worldNormal : TEXCOORD3;
                float3 worldPos : TEXCOORD4;
        #else
                float2 uvAdd : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
                float3 worldPos : TEXCOORD3;
        #endif
                float4 pos : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2fNoLM vertNoLM(appdata IN) {
                v2fNoLM o;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // main texture UV
                o.uvMain = IN.uv0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                // decal UV (separate tiling & offset)
                o.uvAdd = IN.uv0.xy * _AddTex_ST.xy + _AddTex_ST.zw;

                // world pos & normal
                float4 worldPos4 = mul(unity_ObjectToWorld, float4(IN.pos, 1.0));
                o.worldPos = worldPos4.xyz;
                o.worldNormal = UnityObjectToWorldNormal(IN.normal);

        #if USING_FOG
                // fog (radial)
                float3 eyePos = UnityObjectToViewPos(float4(IN.pos, 1));
                float fogCoord = length(eyePos.xyz);
                UNITY_CALC_FOG_FACTOR_RAW(fogCoord);
                o.fog = saturate(unityFogFactor);
        #endif

                o.pos = UnityObjectToClipPos(IN.pos);
                return o;
            }

            fixed4 fragNoLM(v2fNoLM IN) : SV_Target {
                // base color (main texture unchanged)
                fixed4 tex = tex2D(_MainTex, IN.uvMain);
                fixed3 col = tex.rgb;

                // fresnel: compute view direction and dot with normal in world space
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float3 N = normalize(IN.worldNormal);
                float factor = dot(normalize(viewDir), N);
                float fresnelAmount = _Shininess - factor * _Shininess;

                // add fresnel color (emission-like)
                col += _MyColor.rgb * fresnelAmount;

                // sample decal texture using its own tiling/offset; treat alpha as mask, apply level
                fixed4 decal = tex2D(_AddTex, IN.uvAdd);
                col += decal.rgb * decal.a * _AddTexLevel;

        #if USING_FOG
                col = lerp(unity_FogColor.rgb, col, IN.fog);
        #endif

                return fixed4(col, tex.a);
            }

            ENDCG
        }

        // Lightmapped pass - keep mobile lightmapping and add Fresnel
        Pass {
            Tags{ "LIGHTMODE" = "VertexLM" "RenderType" = "Opaque" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            #pragma multi_compile_fog
            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))

            // uniforms
            float4 _MainTex_ST;
            sampler2D _MainTex;
            float4 _AddTex_ST;
            sampler2D _AddTex;
            float _Shininess;
            fixed4 _MyColor;
            float _AddTexLevel;

            // vertex shader input data
            struct appdata {
                float3 pos : POSITION;
                float3 normal : NORMAL;
                float3 uv1 : TEXCOORD1; // lightmap uv in original mobile shader
                float3 uv0 : TEXCOORD0; // main tex uv in original mobile shader
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // vertex-to-fragment interpolators
            struct v2f {
                float2 uv0 : TEXCOORD0; // lightmap coord
                float2 uv1 : TEXCOORD1; // main tex coord
        #if USING_FOG
                fixed fog : TEXCOORD2;
                float2 uvAdd : TEXCOORD3;
                float3 worldNormal : TEXCOORD4;
                float3 worldPos : TEXCOORD5;
        #else
                float2 uvAdd : TEXCOORD2;
                float3 worldNormal : TEXCOORD3;
                float3 worldPos : TEXCOORD4;
        #endif
                float4 pos : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata IN) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // compute texture coordinates (follow original)
                o.uv0 = IN.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                o.uv1 = IN.uv0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                // decal uses its own tiling & offset, applied to the same base UV set (IN.uv0)
                o.uvAdd = IN.uv0.xy * _AddTex_ST.xy + _AddTex_ST.zw;

                // world pos & normal
                float4 worldPos4 = mul(unity_ObjectToWorld, float4(IN.pos, 1.0));
                o.worldPos = worldPos4.xyz;
                o.worldNormal = UnityObjectToWorldNormal(IN.normal);

        #if USING_FOG
                // fog (radial)
                float3 eyePos = UnityObjectToViewPos(float4(IN.pos, 1));
                float fogCoord = length(eyePos.xyz);
                UNITY_CALC_FOG_FACTOR_RAW(fogCoord);
                o.fog = saturate(unityFogFactor);
        #endif

                o.pos = UnityObjectToClipPos(IN.pos);
                return o;
            }

            // fragment shader
            fixed4 frag(v2f IN) : SV_Target {
                fixed4 col;

                // Fetch lightmap
                half4 bakedColorTex = UNITY_SAMPLE_TEX2D(unity_Lightmap, IN.uv0.xy);
                col.rgb = DecodeLightmap(bakedColorTex);

                // Fetch color texture (main) - keep display unchanged
                fixed4 tex = tex2D(_MainTex, IN.uv1.xy);
                col.rgb = tex.rgb * col.rgb;
                col.a = 1;

                // fresnel: compute view direction and dot with normal in world space
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float3 N = normalize(IN.worldNormal);
                float factor = dot(normalize(viewDir), N);
                float fresnelAmount = _Shininess - factor * _Shininess;

                // add fresnel (emission-like) on top of lit result
                col.rgb += _MyColor.rgb * fresnelAmount;

                // sample decal texture and add it on top using decal alpha and level, using decal tiling/offset
                fixed4 decal = tex2D(_AddTex, IN.uvAdd);
                col.rgb += decal.rgb * decal.a * _AddTexLevel;

        #if USING_FOG
                col.rgb = lerp(unity_FogColor.rgb, col.rgb, IN.fog);
        #endif

                return col;
            }

            ENDCG
        }
    }
    FallBack "Diffuse"
}