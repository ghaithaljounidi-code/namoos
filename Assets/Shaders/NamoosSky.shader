// Sky: clear air that pales towards the horizon, a real sun disc in its glow, thin high clouds, and stars with a milky way at night.
Shader "Namoos/Sky"
{
    Properties { _Top ("Top", Color) = (.05,.09,.25,1) _Mid ("Middle", Color) = (.35,.25,.45,1) _Low ("Horizon", Color) = (.95,.5,.3,1) _Glow ("Sun glow", Color) = (1,.55,.25,1) _Stars ("Stars", Range(0,1)) = 0 _Cloud ("Clouds", Range(0,1)) = .4 _SunDir ("Sun direction", Vector) = (0,.2,1,0) }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" } Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Top, _Mid, _Low, _Glow; half _Stars, _Cloud; float4 _SunDir;
            struct v2f { float4 pos : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert (appdata_base v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.pos = UnityObjectToClipPos(v.vertex); o.d = v.vertex.xyz; return o; }
            float hash (float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float hash3 (float3 p) { return frac(sin(dot(p, float3(12.9898, 78.233, 37.719))) * 43758.5453); }
            float noise (float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y); }
            float fbm (float2 p) { float s = 0, a = .5; for (int i = 0; i < 5; i++) { s += noise(p) * a; p = float2(p.x * 1.7 - p.y * 1.1, p.x * 1.1 + p.y * 1.7) + 3.1; a *= .5; } return s; }
            half4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.d); float y = saturate(d.y); half3 c = lerp(_Low.rgb, _Mid.rgb, smoothstep(0, .24, y)); c = lerp(c, _Top.rgb, smoothstep(.14, .75, y));
                float s = saturate(dot(d, normalize(_SunDir.xyz))); half day = 1 - _Stars; c += _Glow.rgb * (pow(s, 6) * .20 + pow(s, 48) * .35 + pow(s, 600) * .8) * (.35 + .65 * day) + _Glow.rgb * smoothstep(.99985, .99993, s) * lerp(1.6, 9, day);
                float2 q = d.xz / (d.y + .16) * 1.15 + float2(_Time.y * .0025, 0); float k = fbm(float2(q.x * .8, q.y * 2.1)); half cl = smoothstep(.50, .84, k + _Cloud * .16) * _Cloud * smoothstep(.02, .22, d.y); half3 lightC = lerp(_Low.rgb, half3(1, 1, 1), .55 * day) + _Glow.rgb * pow(s, 5) * .4; c = lerp(c, lightC * (.78 + .3 * fbm(q * 3)), cl * .72);
                float band = exp(-pow(dot(d, normalize(float3(.55, .35, -.75))) * 3.4, 2)); c += half3(.30, .33, .46) * band * fbm(q * 2.4 + 9) * _Stars * .42 * smoothstep(.02, .3, d.y);
                for (int z = 0; z < 2; z++) { float3 g = d * (z == 0 ? 170 : 330), f = floor(g); float h = hash3(f + z * 11), r = length(frac(g) - .5); float tw = .75 + .25 * sin(_Time.y * (1.5 + h * 900 % 3) + h * 6000); c += step(.9965 - band * .003, h) * smoothstep(.36, .02, r) * _Stars * smoothstep(.02, .30, d.y) * (z == 0 ? 1.6 : .7) * tw * lerp(half3(.75, .85, 1), half3(1, .88, .72), frac(h * 7919)); }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
