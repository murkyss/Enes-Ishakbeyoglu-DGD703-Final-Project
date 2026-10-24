// HTML sürümündeki WebGL shader'ının birebir karşılığı:
// 8 nokta ışık + el feneri, sis, PSX köşe titremesi, 4x4 Bayer dither ile renk basamaklama.
// Işıklar Unity ışıkları değil; Oyun.Cizim.cs her karede global dizilere yazar.
Shader "BorsaciPanigi/PSX"
{
    Properties
    {
        _Color ("Renk", Color) = (1,1,1,1)
        _MainTex ("Doku", 2D) = "white" {}
        _UseTex ("Doku Kullan", Float) = 0
        _Emi ("Isima", Float) = 0
        // 0: ikinci UV kanalı ışıma diye okunmaz (hazır modellerde bu kanal yok/başka iş için; karanlıkta parlamasın)
        [HideInInspector] _KoseIsima ("Köşe ışıması (UV2)", Float) = 1
        _Alpha ("Alfa", Float) = 1
        [HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
        [HideInInspector] _DstBlend ("_DstBlend", Float) = 0
        [HideInInspector] _ZWrite ("_ZWrite", Float) = 1
        [HideInInspector] _OfsF ("Derinlik ofseti (eğim)", Float) = 0
        [HideInInspector] _OfsU ("Derinlik ofseti (birim)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off
            ZWrite [_ZWrite]
            Blend [_SrcBlend] [_DstBlend]
            // Yüzeye yapışık ekranlar (monitör, kapı camı, pano) altındaki yüzeyle titreşmesin
            Offset [_OfsF], [_OfsU]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Color;
            sampler2D _MainTex;
            float _UseTex;
            float _Emi;
            float _KoseIsima;
            float _Alpha;

            // Global (Oyun.Cizim.cs yazar)
            float4 _LP[8];      // ışık konumları
            float4 _LC[8];      // rgb = renk, w = menzil
            float4 _Amb;
            float4 _CamPos;
            float4 _FlDir;
            float _Fl;
            float4 _Fog;
            float4 _Res;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 uv1 : TEXCOORD1;   // x = köşe başına ışıma
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 wpos : TEXCOORD0;
                float3 nrm : TEXCOORD1;
                float4 col : COLOR;
                float2 uv : TEXCOORD2;
                float emi : TEXCOORD3;
            };

            v2f vert (appdata v)
            {
                v2f o;
                float4 w = mul(unity_ObjectToWorld, v.vertex);
                o.wpos = w.xyz;
                o.nrm = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                o.col = v.color * _Color;
                o.uv = v.uv;
                o.emi = max(v.uv1.x * _KoseIsima, _Emi);
                float4 p = mul(UNITY_MATRIX_VP, w);
                // PSX: köşeleri kaba bir ızgaraya oturt (hafif titreme)
                if (p.w > 0.0)
                {
                    float2 g = _Res.xy * 0.4;
                    p.xy = floor(p.xy / p.w * g + 0.5) / g * p.w;
                }
                o.pos = p;
                return o;
            }

            float b2 (float2 a) { a = floor(a); return frac(dot(a, float2(0.5, a.y * 0.75))); }
            float b4 (float2 a) { return b2(0.5 * a) * 0.25 + b2(a); }

            float4 frag (v2f i) : SV_Target
            {
                float3 base = i.col.rgb;
                if (_UseTex > 0.5) base *= tex2D(_MainTex, i.uv).rgb;
                float3 n = normalize(i.nrm);
                float3 lit = _Amb.rgb;
                [unroll]
                for (int k = 0; k < 8; k++)
                {
                    float3 d = _LP[k].xyz - i.wpos;
                    float dist = max(length(d), 1e-4);
                    float att = saturate(1.0 - dist / max(_LC[k].w, 0.01));
                    att *= att;
                    lit += _LC[k].rgb * att * (0.3 + 0.7 * max(dot(n, d / dist), 0.0));
                }
                if (_Fl > 0.5)
                {
                    float3 d = i.wpos - _CamPos.xyz;
                    float dist = max(length(d), 1e-4);
                    float3 dir = d / dist;
                    float sp = smoothstep(0.86, 0.96, dot(dir, _FlDir.xyz));
                    lit += float3(1.0, 0.94, 0.78) * sp * saturate(1.0 - dist / 11.0) * (0.3 + 0.7 * max(dot(n, -dir), 0.0)) * 1.7;
                }
                float3 col = lerp(base * lit, base, i.emi);
                float fd = length(i.wpos - _CamPos.xyz);
                col = lerp(col, _Fog.rgb, clamp((fd - 4.0) / 16.0, 0.0, 0.75));
                col = floor(col * 28.0 + b4(i.pos.xy)) / 28.0;
                return float4(col, _Alpha);
            }
            ENDCG
        }
    }
}
