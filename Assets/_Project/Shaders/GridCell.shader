Shader "AnimalMerge/GridCell"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (0.2, 0.2, 0.3, 1)
        
        [Header(Highlight)]
        _HighlightColor ("Highlight Color", Color) = (0.4, 0.8, 1, 0.5)
        _HighlightIntensity ("Highlight Intensity", Range(0, 2)) = 0
        _PulseSpeed ("Pulse Speed", Range(0, 5)) = 2
        
        [Header(Blocked)]
        _BlockedColor ("Blocked Color", Color) = (0.1, 0.1, 0.15, 0.9)
        _IsBlocked ("Is Blocked", Range(0, 1)) = 0
        
        [Header(Border)]
        _BorderColor ("Border Color", Color) = (0.3, 0.3, 0.4, 1)
        _BorderWidth ("Border Width", Range(0, 0.1)) = 0.02
        _BorderRadius ("Border Radius", Range(0, 0.5)) = 0.1
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline" }
        
        Pass
        {
            Name "GridCell"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _HighlightColor;
                float _HighlightIntensity;
                float _PulseSpeed;
                float4 _BlockedColor;
                float _IsBlocked;
                float4 _BorderColor;
                float _BorderWidth;
                float _BorderRadius;
            CBUFFER_END
            
            float RoundedBox(float2 uv, float2 size, float radius)
            {
                float2 q = abs(uv - 0.5) * 2.0 - size + radius;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
            }
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                // Base color
                half4 baseColor = lerp(_Color, _BlockedColor, _IsBlocked);
                
                // Rounded box SDF
                float sdf = RoundedBox(IN.uv, float2(1.0, 1.0), _BorderRadius);
                
                // Border
                float border = smoothstep(0.0, _BorderWidth, abs(sdf));
                half4 cellColor = lerp(_BorderColor, baseColor, border);
                
                // Highlight with pulse
                float pulse = (sin(_Time.y * _PulseSpeed) * 0.5 + 0.5);
                float highlightAmount = _HighlightIntensity * (0.7 + 0.3 * pulse);
                cellColor.rgb += _HighlightColor.rgb * highlightAmount * (1.0 - _IsBlocked);
                
                // Clip outside rounded corners
                cellColor.a *= smoothstep(0.01, -0.01, sdf);
                
                return cellColor;
            }
            ENDHLSL
        }
    }
    
    FallBack "Universal Render Pipeline/Unlit"
}
