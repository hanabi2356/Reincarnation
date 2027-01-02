Shader "Custom/HitShader"
{
    Properties
    {
        _MainTex("Diffuse", 2D) = "white"{}
        _MaskTex("Maks", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump"{}
        _FlashAmount("Flash Amount", Range(0, 1)) = 0

        [HideInspector]_Color("Tint", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags {"LightMode" = "universal2D"}

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"


            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY
            #pragma multi_compile _ SKINNED_SPRITE


            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _FlashAmount;
            CBUFFER_END

            // 스프라이트 정점을 변환하고 SpriteRenderer의 색상을 전달한다
            // IN: 스프라이트의 정점 위치, UV, 색상
            Varyings vert(Attributes IN)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(IN);
                SetUpSpriteInstanceProperties();
                IN.positionOS = UnityFlipSprite(IN.positionOS, unity_SpriteProps.xy);

                Varyings OUT = CommonLitVertex(IN);
                OUT.color = IN.color * _Color * unity_SpriteColor;
                return OUT;
            }

            // 조명까지 계산된 색을 _FlashAmount만큼 흰색과 섞는다. 알파는 유지해 스프라이트 모양을 지킨다
            // input: 정점 셰이더에서 넘어온 UV와 색상
            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = CommonLitFragment(IN, IN.color);
                color.rgb = lerp(color.rgb, half3(1, 1, 1), _FlashAmount);
                return color;
            }
            ENDHLSL
        }
    }
}
