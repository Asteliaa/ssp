Shader "Lab10/Fake3D"
{
    Properties { _Color ("Color", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Back
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Color;
            struct A { float4 pos : POSITION; float3 normal : NORMAL; };
            struct V { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; };
            V vert(A i)
            {
                V o;
                o.pos = TransformObjectToHClip(i.pos.xyz);
                o.normal = TransformObjectToWorldNormal(i.normal);
                return o;
            }
            float4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.normal);
                float3 l = normalize(float3(-0.4, 0.7, -0.6));
                float diffuse = saturate(dot(n, l));
                float shine = pow(saturate(dot(n, normalize(l + float3(0, 0, -1)))), 40);
                float rim = pow(1 - saturate(-n.z), 3);
                float3 c = _Color.rgb * (0.22 + 0.85 * diffuse) + shine * 0.7 + _Color.rgb * rim * 0.6;
                return float4(c, 1);
            }
            ENDHLSL
        }
    }
}
