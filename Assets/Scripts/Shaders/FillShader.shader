Shader "Custom/FillShader"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _BaseColor("Base Color", Color) = (1,1,1,1)
        _Center("Circle Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius("Circle Radius", Range(0, 0.5)) = 0.3
        _PixelSize("Pixel Size", Range(1, 100)) = 32
        _StartAngle("Start Angle (degrees)", Range(0, 360)) = 0
        _FillAngle("Fill Angle (degrees)", Range(0, 360)) = 90
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            
        }
        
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
            };
            
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _MainTex_ST;
            half4 _BaseColor;

            CBUFFER_START(UnityPerMaterial)

                float2 _Center;
                float _Radius;
                float _PixelSize;
                float _StartAngle;
                float _FillAngle;
            CBUFFER_END
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                // Pixelate UV coordinates
                float2 pixelatedUV = floor(input.uv * _PixelSize) / _PixelSize;
                
                // Calculate vector from center to current pixel
                float2 centeredUV = pixelatedUV - _Center;
                float distanceFromCenter = length(centeredUV);
                
                // Check if pixel is within the circle radius
                if (distanceFromCenter < _Radius)
                {
                    // Calculate angle of the pixel (in radians)
                    float angle = atan2(centeredUV.y, centeredUV.x);
                    angle = angle < 0 ? angle + TWO_PI : angle;
                    
                    // Convert angles from degrees to radians
                    float startRad = radians(_StartAngle);
                    float fillRad = radians(_FillAngle);
                    float endRad = startRad + fillRad;
                    
                    // Normalize angles to 0-2 range
                    startRad = fmod(startRad, TWO_PI);
                    endRad = fmod(endRad, TWO_PI);
                    
                    // Check if angle is within the fill range
                    bool withinAngle = false;
                    
                    if (endRad > startRad)
                    {
                        // Simple case: fill range doesn't wrap around 0
                        withinAngle = (angle >= startRad && angle <= endRad);
                    }
                    else
                    {
                        // Fill range wraps around 0 (e.g., from 330° to 30°)
                        withinAngle = (angle >= startRad || angle <= endRad);
                    }
                    
                    // Keep pixels within the fill angle, discard others
                    if (!withinAngle)
                    {
                        discard;
                    }
                }
                else
                {
                    // Discard pixels outside the circle radius
                    discard;
                }
                
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _BaseColor;
            }
            ENDHLSL
        }
    }
}