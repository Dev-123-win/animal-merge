Shader "AnimalMerge/Animal3D"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1,1,1,1)
        
        [Header(Outline)]
        _OutlineColor ("Outline Color", Color) = (1,0.84,0,1)
        _OutlineWidth ("Outline Width", Range(0, 0.1)) = 0.02
        _OutlineIntensity ("Outline Intensity", Range(0, 5)) = 2
        
        [Header(Glow)]
        _GlowColor ("Glow Color", Color) = (1,1,1,1)
        _GlowIntensity ("Glow Intensity", Range(0, 3)) = 0
        _FresnelPower ("Fresnel Power", Range(0.1, 5)) = 2
        
        [Header(Effects)]
        _Selected ("Selected", Range(0, 1)) = 0
        _Anticipation ("Anticipation", Range(0, 1)) = 0
        _SpawnScale ("Spawn Scale", Range(0, 2)) = 1
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        LOD 200
        
        // Outline Pass
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite On
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };
            
            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _OutlineWidth;
                float _OutlineIntensity;
                float _Selected;
                float _SpawnScale;
            CBUFFER_END
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 normalOS = normalize(IN.normalOS);
                float width = _OutlineWidth * _Selected * _SpawnScale;
                float3 expandedPos = IN.positionOS.xyz + normalOS * width;
                OUT.positionHCS = TransformObjectToHClip(expandedPos);
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                return half4(_OutlineColor.rgb * _OutlineIntensity, _OutlineColor.a * _Selected);
            }
            ENDHLSL
        }
        
        // Main Pass
        Pass
        {
            Name "Main"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _GlowColor;
                float _GlowIntensity;
                float _FresnelPower;
                float _Anticipation;
                float _SpawnScale;
            CBUFFER_END
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                
                // Apply scale
                float3 scaledPos = IN.positionOS.xyz * _SpawnScale;
                
                // Anticipation squash/stretch
                float squash = 1.0 + _Anticipation * 0.2;
                scaledPos.y *= squash;
                scaledPos.xz /= sqrt(squash);
                
                OUT.positionHCS = TransformObjectToHClip(float4(scaledPos, 1.0));
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionWS = TransformObjectToWorld(float4(scaledPos, 1.0)).xyz;
                OUT.viewDirWS = GetWorldSpaceViewDir(OUT.positionWS);
                
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                // Sample texture
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                half4 finalColor = texColor * _Color;
                
                // Fresnel glow
                float3 normalWS = normalize(IN.normalWS);
                float3 viewDirWS = normalize(IN.viewDirWS);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _FresnelPower);
                
                // Add glow
                finalColor.rgb += _GlowColor.rgb * _GlowIntensity * fresnel;
                
                // Anticipation glow
                finalColor.rgb += _GlowColor.rgb * _Anticipation * 0.5;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
    
    FallBack "Universal Render Pipeline/Lit"
}
