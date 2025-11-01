Shader "Custom/DepthOverrideShader"
{
    Properties
    {
        _Color ("Tint Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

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
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_TARGET
            {
                // Calculate depth in View Space for a simple effect
                // Transform world position to view space and extract the Z-depth.
                float3 positionVS = TransformWorldToView(input.positionWS);
                float depthVS = -positionVS.z;
                
                // Remap depth (0 to 1)
                // Assuming objects are roughly between 0 and 50 units away
                float normalizedDepth = saturate(input.positionWS.z / 50.0);
                
                // Create a grayscale color based on depth
                half grayscale = 0.5;// 1.0 - normalizedDepth; 
                
                // Apply a slight tint from the material property
                half3 finalColor = half3(grayscale, grayscale, grayscale) * _Color.rgb;
                
                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}
