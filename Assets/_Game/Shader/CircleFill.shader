Shader "Custom/URP/CircleFill"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _FillAmount ("Fill Amount", Range(0, 1)) = 1
        _FillOrigin ("Fill Origin (0=Bottom, 1=Right, 2=Top, 3=Left)", Int) = 2
        _Clockwise ("Clockwise", Float) = 1
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float _FillAmount;
                int _FillOrigin;
                float _Clockwise;
            CBUFFER_END
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color;
                return output;
            }
            
            float GetAngle(float2 uv, int origin)
            {
                float2 center = float2(0.5, 0.5);
                float2 dir = uv - center;
                
                float angle = atan2(dir.y, dir.x);
                
                float originAngle = 0;
                if (origin == 0) originAngle = -HALF_PI; // Bottom
                else if (origin == 1) originAngle = 0;    // Right
                else if (origin == 2) originAngle = HALF_PI;  // Top
                else if (origin == 3) originAngle = PI;   // Left
                
                angle -= originAngle;
                
                angle = angle / (2.0 * PI);
                if (angle < 0) angle += 1.0;
                
                return angle;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                // Sample texture
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half4 color = texColor * _Color * input.color;
                
                float angle = GetAngle(input.uv, _FillOrigin);
                
                if (_Clockwise < 0.5)
                    angle = 1.0 - angle;
                
                // Apply fill
                if (angle > _FillAmount)
                    color.a = 0;
                
                return color;
            }
            ENDHLSL
        }
    }
}