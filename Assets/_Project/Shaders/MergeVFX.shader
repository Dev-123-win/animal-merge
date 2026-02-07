Shader "AnimalMerge/MergeVFX"
{
    Properties
    {
        _MainTex ("Particle Texture", 2D) = "white" {}
        [HDR] _Color ("Color", Color) = (1,1,1,1)
        _Intensity ("Intensity", Range(0, 5)) = 1
        
        [Header(Animation)]
        _Progress ("Progress", Range(0, 1)) = 0
        _ExpandSpeed ("Expand Speed", Range(0, 10)) = 2
        _FadeSpeed ("Fade Speed", Range(0, 5)) = 1
        
        [Header(Ring Effect)]
        _RingWidth ("Ring Width", Range(0.01, 0.5)) = 0.1
        _RingRadius ("Ring Radius", Range(0, 2)) = 0.5
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+100" "RenderPipeline"="UniversalPipeline" }
        
        Pass
        {
            Name "MergeVFX"
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            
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
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float _Intensity;
                float _Progress;
                float _ExpandSpeed;
                float _FadeSpeed;
                float _RingWidth;
                float _RingRadius;
            CBUFFER_END
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                
                // Expand with progress
                float expand = 1.0 + _Progress * _ExpandSpeed;
                float3 scaledPos = IN.positionOS.xyz * expand;
                
                OUT.positionHCS = TransformObjectToHClip(float4(scaledPos, 1.0));
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;
                
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                
                // Ring effect
                float2 center = IN.uv - 0.5;
                float dist = length(center);
                float ring = smoothstep(_RingRadius - _RingWidth, _RingRadius, dist) *
                             smoothstep(_RingRadius + _RingWidth, _RingRadius, dist);
                
                // Fade with progress
                float fade = 1.0 - saturate(_Progress * _FadeSpeed);
                
                half4 finalColor = texColor * _Color * IN.color * _Intensity;
                finalColor.a *= fade * ring;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
    
    FallBack "Universal Render Pipeline/Particles/Unlit"
}
