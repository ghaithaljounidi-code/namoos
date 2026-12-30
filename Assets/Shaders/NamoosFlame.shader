// Camp fire flame on a standing card: rising noise, white in the middle, red at the edge.
Shader "Namoos/Flame"
{
    Properties { _Seed ("Seed", Float) = 0 _Power ("Power", Range(0,2)) = 1 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" } Blend One One ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Seed, _Power;
            CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert (A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; return o; }
            float hash (float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float noise (float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y); }
            half4 frag (V i) : SV_Target
            {
                float t = fmod(_Time.y, 600) + _Seed * 7.3; float2 u = float2(i.uv.x * 2 - 1, i.uv.y); float n = noise(float2(u.x * 2.6 + _Seed * 9, u.y * 2.4 - t * 2.3)) * .6 + noise(float2(u.x * 5.5, u.y * 5 - t * 4.1 + _Seed)) * .4;
                u.x += (n - .5) * .75 * u.y; float shape = 1 - abs(u.x) / max(.03, .62 * pow(saturate(1 - u.y), .75) * smoothstep(-.05, .22, u.y)); float f = saturate(shape * .9 + (n - .55) * 1.3 * (u.y + .25)); f *= smoothstep(1, .55, u.y) * smoothstep(0, .05, u.y);
                half3 c = lerp(half3(1.0, .10, .01), half3(1.6, .55, .08), smoothstep(.1, .5, f)); c = lerp(c, half3(2.2, 1.5, .55), smoothstep(.5, .95, f)); return half4(c * smoothstep(.02, .4, f) * _Power * 1.1, 1);
            }
            ENDHLSL
        }
    }
}
