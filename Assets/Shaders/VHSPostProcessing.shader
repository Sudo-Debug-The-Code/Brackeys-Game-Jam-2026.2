Shader "Custom/VHSPostProcess"
{
    Properties
    {
        _Curvature("Screen Curvature", Range(0, 0.3)) = 0.025
        _ChromaticAberration("RGB Separation", Range(0, 0.02)) = 0.002

        _ScanlineStrength("Scanline Strength", Range(0, 1)) = 0.10
        _ScanlineDensity("Scanline Density", Range(100, 1500)) = 700

        _GrainStrength("Noise Strength", Range(0, 0.5)) = 0.04

        _VignetteStrength("Vignette Strength", Range(0, 4)) = 1.3

        _JitterStrength("Horizontal Jitter", Range(0, 0.02)) = 0.0007
        _TrackingStrength("Tracking Distortion", Range(0, 0.05)) = 0.004

        _Tint("Screen Tint", Color) = (1.0, 0.93, 0.78, 1.0)

        _Saturation("Saturation", Range(0, 2)) = 0.8
        _Brightness("Brightness", Range(0, 2)) = 0.9
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
        }

        Pass
        {
            Name "VHS"

            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            // IMPORTANT:
            // Core.hlsl must come BEFORE Blit.hlsl
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Curvature;
            float _ChromaticAberration;

            float _ScanlineStrength;
            float _ScanlineDensity;

            float _GrainStrength;

            float _VignetteStrength;

            float _JitterStrength;
            float _TrackingStrength;

            float4 _Tint;

            float _Saturation;
            float _Brightness;

            float Random(float2 p)
            {
                return frac(
                    sin(dot(p, float2(12.9898, 78.233)))
                    * 43758.5453
                );
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 originalUV = input.texcoord;
                float2 uv = originalUV;

                // -----------------------------------------
                // SCREEN CURVATURE
                // -----------------------------------------

                float2 centered = uv * 2.0 - 1.0;

                float radiusSquared = dot(centered, centered);

                centered *= 1.0 + (_Curvature * radiusSquared);

                uv = centered * 0.5 + 0.5;

                // Black outside distorted screen
                if (
                    uv.x < 0.0 ||
                    uv.x > 1.0 ||
                    uv.y < 0.0 ||
                    uv.y > 1.0
                )
                {
                    return half4(0, 0, 0, 1);
                }

                // -----------------------------------------
                // HORIZONTAL VHS JITTER
                // -----------------------------------------

                float currentLine = floor(uv.y * 240.0);

                float jitterNoise = Random(
                    float2(
                        currentLine,
                        floor(_Time.y * 20.0)
                    )
                );

                jitterNoise -= 0.5;

                uv.x += jitterNoise * _JitterStrength;

                // -----------------------------------------
                // MOVING TRACKING DISTORTION
                // -----------------------------------------

                float trackingPosition = frac(_Time.y * 0.10);

                float trackingDistance =
                    abs(uv.y - trackingPosition);

                float tracking =
                    1.0 -
                    smoothstep(
                        0.0,
                        0.025,
                        trackingDistance
                    );

                uv.x += tracking * _TrackingStrength;

                // -----------------------------------------
                // CHROMATIC ABERRATION
                // -----------------------------------------

                float2 direction = uv - 0.5;

                float2 rgbOffset =
                    direction *
                    _ChromaticAberration;

                float red =
                    SAMPLE_TEXTURE2D_X(
                        _BlitTexture,
                        sampler_LinearClamp,
                        uv + rgbOffset
                    ).r;

                float green =
                    SAMPLE_TEXTURE2D_X(
                        _BlitTexture,
                        sampler_LinearClamp,
                        uv
                    ).g;

                float blue =
                    SAMPLE_TEXTURE2D_X(
                        _BlitTexture,
                        sampler_LinearClamp,
                        uv - rgbOffset
                    ).b;

                float3 color =
                    float3(
                        red,
                        green,
                        blue
                    );

                // -----------------------------------------
                // SCANLINES
                // -----------------------------------------

                float scanline =
                    sin(
                        uv.y *
                        _ScanlineDensity *
                        6.283185
                    );

                scanline =
                    scanline * 0.5 + 0.5;

                color *=
                    1.0 -
                    scanline *
                    _ScanlineStrength;

                // -----------------------------------------
                // VHS / DIGITAL NOISE
                // -----------------------------------------

                float noise =
                    Random(
                        uv * _ScreenParams.xy +
                        floor(_Time.y * 60.0)
                    );

                noise -= 0.5;

                color +=
                    noise *
                    _GrainStrength;

                // -----------------------------------------
                // SATURATION
                // -----------------------------------------

                float luminance =
                    dot(
                        color,
                        float3(
                            0.299,
                            0.587,
                            0.114
                        )
                    );

                color =
                    lerp(
                        luminance.xxx,
                        color,
                        _Saturation
                    );

                // -----------------------------------------
                // COLOR TINT
                // -----------------------------------------

                color *= _Tint.rgb;

                color *= _Brightness;

                // -----------------------------------------
                // VIGNETTE
                // -----------------------------------------

                float2 vignetteUV =
                    originalUV * 2.0 - 1.0;

                float vignette =
                    1.0 -
                    dot(
                        vignetteUV,
                        vignetteUV
                    ) * 0.25;

                vignette =
                    pow(
                        saturate(vignette),
                        _VignetteStrength
                    );

                color *= vignette;

                return half4(color, 1.0);
            }

            ENDHLSL
        }
    }
}