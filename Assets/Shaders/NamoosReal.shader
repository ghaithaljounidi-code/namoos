// Real look for everything solid. Colour on the vertices (alpha 1 = matt, 0 = polished), metal in the second uv,
// an optional picture, sun with shadows, sky light and sky mirror, a camp fire, and wind ripples for sand.
Shader "Namoos/Real"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1) _BaseMap ("Picture", 2D) = "white" {} _Cutoff ("Cut", Range(0,1)) = 0
        _Sand ("Sand", Range(0,1)) = 0 _Sway ("Sway", Range(0,1)) = 0 _Skin ("Skin", Range(0,1)) = 0 _Leaf ("Leaf", Range(0,1)) = 0 _Wall ("Wall", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" } Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _Tint; half _Cutoff, _Sand, _Sway, _Skin, _Leaf, _Wall;
        CBUFFER_END
        float4 _NmFire, _NmFireColor; half4 _NmTop, _NmMid, _NmLow;
        float3 Wind (float3 w) { float a = sin(_Time.y * 1.3 + w.x * .55 + w.z * .35), b = sin(_Time.y * 2.7 + w.x * 1.7 - w.z * .8); w.y += (a * .035 + b * .014) * _Sway * saturate((w.y - _NmFire.y - 1.1) * .8); w.z += (a * .02 + b * .012) * _Sway * saturate(w.y - _NmFire.y - .2); return w; }
        ENDHLSL
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            struct A { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; float2 uv : TEXCOORD0; float2 m : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; half4 c : COLOR; float3 uv : TEXCOORD2; half fog : TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = Wind(TransformObjectToWorld(i.p.xyz)); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; o.uv = float3(i.uv, i.m.x); o.fog = ComputeFogFactor(o.p.z); return o;
            }
            float hash (float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float noise (float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y); }
            // wind ripples: a short soft side and a long one
            float ripple (float2 q) { float a = q.x * .92 + q.y * .39; float s = a * 5.2 + noise(q * .55) * 5 + noise(q * 1.9) * 1.1; float w = frac(s / 6.2832); return (w < .7 ? w / .7 : (1 - w) / .3) * (.45 + .55 * noise(q * .13 + 7)); }
            half3 sky (half3 d) { half y = d.y; half3 c = lerp(_NmLow.rgb, _NmMid.rgb, smoothstep(0, .24, y)); c = lerp(c, _NmTop.rgb, smoothstep(.14, .75, y)); return lerp(c, _NmLow.rgb * half3(.46, .37, .28), smoothstep(.04, -.12, y)); }
            half4 frag (V i, half side : VFACE) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy); clip(t.a - _Cutoff);
                float3 n = normalize(i.n) * (side < 0 && _Leaf < .5 ? -1 : 1); float3 toEye = GetWorldSpaceViewDir(i.w); float away = length(toEye); half3 v = toEye / max(away, 1e-4);
                half3 base = i.c.rgb * t.rgb * _Tint.rgb; half gloss = 1 - i.c.a, metal = i.uv.z;
                if (_Sand > 0)
                {
                    float2 q = i.w.xz; float close = saturate(1 - away / 70) * _Sand * smoothstep(.80, .97, n.y); float e = .045, h = ripple(q), hx = ripple(q + float2(e, 0)), hz = ripple(q + float2(0, e));
                    n = normalize(n + float3(h - hx, 0, h - hz) * 1.15 * close); float big = noise(q * .045) * .6 + noise(q * .17) * .4; float grain = hash(floor(q * 90)) * saturate(1 - away / 14) + .5 * (1 - saturate(1 - away / 14));
                    base *= 1 + ((big - .5) * .22 + (h - .4) * .16 * close + (grain - .5) * .16) * _Sand;
                }
                if (_Wall > 0)
                {
                    // hand laid plaster: soft trowel marks, straw and stains, laid on the side that faces the eye
                    float3 k = abs(n); float2 q = k.y > .6 ? i.w.xz : k.x > k.z ? i.w.zy : i.w.xy; float close = saturate(1 - away / 60) * _Wall; float e = .03, h = noise(q * 3.1) * .6 + noise(q * 9) * .4, hx = noise((q + float2(e, 0)) * 3.1) * .6 + noise((q + float2(e, 0)) * 9) * .4, hy = noise((q + float2(0, e)) * 3.1) * .6 + noise((q + float2(0, e)) * 9) * .4;
                    float2 g = float2(h - hx, h - hy) * 1.9 * close; n = normalize(n + (k.y > .6 ? float3(g.x, 0, g.y) : k.x > k.z ? float3(0, g.y, g.x) : float3(g.x, g.y, 0))); float straw = smoothstep(.80, .95, noise(q * float2(38, 95))) * saturate(1 - away / 16); base *= 1 + ((noise(q * .7) - .5) * .20 + (h - .5) * .16 + straw * .16) * _Wall;
                }
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); l.shadowAttenuation = lerp(l.shadowAttenuation, 1, GetMainLightShadowFade(i.w)); half nl = dot(n, l.direction), lit = saturate(nl) * l.shadowAttenuation;
                half3 spec = lerp(half3(.04, .04, .04), base, metal), dif = base * (1 - metal); half r = max(1 - gloss, .06), r2 = r * r, fres = pow(1 - saturate(dot(n, v)), 5);
                half3 h2 = normalize(l.direction + v); half nh = saturate(dot(n, h2)), lh = saturate(dot(l.direction, h2)), d = nh * nh * (r2 * r2 - 1) + 1.0001; half shine = min(r2 * r2 / (d * d * max(.1, lh * lh) * (r * 4 + 2)), 40);
                half3 light = l.color * lit; half3 c = (dif + spec * shine) * light;
                // skin and cloth let a little light through
                c += dif * l.color * half3(.34, .13, .07) * _Skin * saturate(nl * .5 + .5) * (1 - lit) * .55;
                c += dif * l.color * half3(1.05, 1.15, .45) * _Leaf * saturate(-nl * .6 + .45) * l.shadowAttenuation * .55;
                c += dif * SampleSH(n); half3 mirror = sky(reflect(-v, n)); c += mirror * (spec + (max(gloss, spec) - spec) * fres) * lerp(.35, 1, gloss) * (gloss * gloss * .9 + .06);
                float3 f = _NmFire.xyz - i.w; float fd = dot(f, f); half fire = saturate(dot(n, f / sqrt(fd + .01)) * .8 + .2) / (1 + fd * .16) * saturate(1 - fd / (_NmFire.w * _NmFire.w + .01)); half3 hf = normalize(f / sqrt(fd + .01) + v); c += (dif + spec * pow(saturate(dot(n, hf)), 8 + gloss * 90) * (1 + gloss * 10)) * _NmFireColor.rgb * fire;
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            float3 _LightDirection;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); float4 c = TransformWorldToHClip(ApplyShadowBias(Wind(TransformObjectToWorld(i.p.xyz)), TransformObjectToWorldNormal(i.n), _LightDirection));
                #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.p = c; o.uv = i.uv; return o;
            }
            half4 frag (V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i) { V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.p = TransformWorldToHClip(Wind(TransformObjectToWorld(i.p.xyz))); o.uv = i.uv; return o; }
            half4 frag (V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff); return i.p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float2 uv : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i) { V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.p = TransformWorldToHClip(Wind(TransformObjectToWorld(i.p.xyz))); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 frag (V i, half side : VFACE) : SV_Target { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff); return half4(normalize(i.n) * (side < 0 ? -1 : 1), 0); }
            ENDHLSL
        }
    }
}
