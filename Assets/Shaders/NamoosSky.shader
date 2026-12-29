// Sky: three colours, a glow around the sun and a few stars at night.
Shader "Namoos/Sky"
{
    Properties { _Top ("Top", Color) = (.05,.09,.25,1) _Mid ("Middle", Color) = (.35,.25,.45,1) _Low ("Horizon", Color) = (.95,.5,.3,1) _Glow ("Sun glow", Color) = (1,.55,.25,1) _Stars ("Stars", Range(0,1)) = 0 _SunDir ("Sun direction", Vector) = (0,.2,1,0) }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" } Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Top, _Mid, _Low, _Glow; half _Stars; float4 _SunDir;
            struct v2f { float4 pos : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert (appdata_base v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.pos = UnityObjectToClipPos(v.vertex); o.d = v.vertex.xyz; return o; }
            float hash (float3 p) { return frac(sin(dot(p, float3(12.9898, 78.233, 37.719))) * 43758.5453); }
            half4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.d); float y = saturate(d.y); half3 c = lerp(_Low.rgb, _Mid.rgb, smoothstep(0, .24, y)); c = lerp(c, _Top.rgb, smoothstep(.14, .75, y));
                float s = saturate(dot(d, normalize(_SunDir.xyz))); c += _Glow.rgb * (pow(s, 7) * .32 + pow(s, 60) * .5 + smoothstep(.9992, .9996, s) * 3);
                float3 q = d * 190, f = floor(q); float h = hash(f); float r = length(frac(q) - .5); c += step(.9972, h) * smoothstep(.42, .05, r) * _Stars * smoothstep(.12, .5, d.y) * 1.4;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
