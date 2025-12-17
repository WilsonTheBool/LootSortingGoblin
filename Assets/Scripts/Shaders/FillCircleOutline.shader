Shader "Custom/FillCircleOutline"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (1,1,1,1)
        _OutlineColor("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth("Outline Width", Range(0.001, 0.1)) = 0.01
        _Center("Circle Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius("Circle Radius", Range(0, 1)) = 0.3
        _PixelSize("Pixel Size", Range(1, 100)) = 20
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
            
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _OutlineColor;
                float _OutlineWidth;
                float2 _Center;
                float _Radius;
                float _PixelSize;
                float _StartAngle;
                float _FillAngle;
            CBUFFER_END
            
            // Helper function to check if a pixel is within the angle fill
            bool IsPixelInFilledAngle(float2 centeredUV, float distanceFromCenter)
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
                if (endRad > startRad)
                {
                    // Simple case: fill range doesn't wrap around 0
                    return (angle >= startRad && angle <= endRad);
                }
                else
                {
                    // Fill range wraps around 0 (e.g., from 330° to 30°)
                    return (angle >= startRad || angle <= endRad);
                }
            }
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                // Pixelate UV coordinates
                float2 pixelatedUV = floor(input.uv * _PixelSize) / _PixelSize;
                
                // Calculate vector from center to current pixel
                float2 centeredUV = pixelatedUV - _Center;
                float distanceFromCenter = length(centeredUV);
                
                // Check for outline first (slightly outside the main radius)
                bool isOutline = false;
                float outlineInnerRadius = _Radius - _OutlineWidth;
                float outlineOuterRadius = _Radius;
                
                // Check if pixel is in the outline band
                if (distanceFromCenter >= outlineInnerRadius && distanceFromCenter <= outlineOuterRadius)
                {
                    // Check if this outline segment should be shown based on angle
                    if (IsPixelInFilledAngle(centeredUV, distanceFromCenter))
                    {
                        isOutline = true;
                    }
                }
                
                // Check if pixel is within the filled circle (minus outline)
                if (distanceFromCenter < outlineInnerRadius)
                {
                    // Check if pixel is within the fill angle
                    if (IsPixelInFilledAngle(centeredUV, distanceFromCenter))
                    {
                        return _BaseColor;
                    }
                }
                
                // If pixel is outline, return outline color
                if (isOutline)
                {
                    return _OutlineColor;
                }
                
                // Discard all other pixels
                discard;
                return half4(0, 0, 0, 0);
            }
            ENDHLSL
        }
    }
}