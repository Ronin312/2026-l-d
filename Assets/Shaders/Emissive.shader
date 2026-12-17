Shader "Custom/UniversalPixelEmissive2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite / Mask Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Universal Mask Emission)]
        _MaskTex ("White Mask (Optional)", 2D) = "white" {}
        [Toggle] _UseMaskTex ("Use Separate Mask Texture", Float) = 0
        [HDR] _EmissionTint ("Emission Multiplier Color", Color) = (1, 1, 1, 1)
        _EmissionIntensity ("Emission Intensity", Range(0, 10)) = 2.0
        _MaskThreshold ("White Mask Threshold", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
            "RenderPipeline"="UniversalPipeline"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "Universal2D"
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float4 _MaskTex_ST;
                float _UseMaskTex;
                float4 _EmissionTint;
                float _EmissionIntensity;
                float _MaskThreshold;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Original image pixel
                half4 srcCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * IN.color;

                // Determine mask value (0 to 1)
                float2 maskUv = TRANSFORM_TEX(IN.uv, _MaskTex);
                half maskFromTex = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, maskUv).r;
                half maskVal = lerp(1.0h, maskFromTex, _UseMaskTex);

                // Crisp pixel cutoff for white mask areas
                half isWhiteMask = step(_MaskThreshold, maskVal) * step(0.01h, srcCol.a);

                // Take the original pixel's color and turn it into emissive output
                half3 emissive = srcCol.rgb * _EmissionTint.rgb * _EmissionIntensity * isWhiteMask;

                return half4(srcCol.rgb + emissive, srcCol.a);
            }
            ENDHLSL
        }
    }
}
