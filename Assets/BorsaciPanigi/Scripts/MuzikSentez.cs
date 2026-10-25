using System;
using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Menü müziği: Re minörde, ağır adımlı bir "bürokrasi marşı" (bando trampeti, tuba, akordeon, pirinç nefesli).
    /// Notalar aşağıda yazılı; ses koddan üretilir. "Sahneyi Kur" bunu Sesler/menuMuzigi.wav olarak kaydeder
    /// (dosyayı silersen bir sonraki kurulumda yeniden üretilir; kendi kaydını aynı adla koyarsan oyun onu çalar).
    /// Sonu başına bağlanır: döngü boşluksuz çalar.
    /// </summary>
    public static class MuzikSentez
    {
        public const int SR = 22050;          // eski kaset/radyo havası, dosya da küçük kalsın
        const float BPM = 92;
        static float Vurus => 60f / BPM;

        // ---- Bölümler: akorlar ölçü ölçü (yarım ölçülük akorlar "Gm/A" gibi), melodi "nota:vuruş" (r = sus) ----
        static readonly string[] GIRIS_AKOR = { "Dm", "Dm", "Dm", "A" };
        static readonly string[] A_AKOR = { "Dm", "Dm", "Gm", "A", "Dm", "Bb", "Gm/A", "Dm" };
        static readonly string[] B_AKOR = { "F", "C", "Dm", "A", "Bb", "F", "Gm", "A7" };
        static readonly string[] SON_AKOR = { "Bb", "A7" };

        const string A_MELODI =
            "69:1.5 69:.5 74:1 72:1 | 70:1.5 69:.5 67:1 69:1 | 67:1.5 65:.5 64:1 67:1 | 69:3 r:1 | " +
            "69:1.5 69:.5 74:1 76:1 | 77:1.5 76:.5 74:1 72:1 | 70:1 69:1 67:1 64:1 | 62:3 r:1";
        const string B_MELODI =
            "72:1 77:1 77:1.5 76:.5 | 76:1 74:1 72:2 | 74:1 77:1 81:1.5 79:.5 | 76:3 r:1 | " +
            "74:1.5 74:.5 77:1 74:1 | 72:1.5 72:.5 69:1 72:1 | 70:1 74:1 79:1 77:1 | 76:2 73:2";

        static readonly Dictionary<string, int[]> AKOR = new Dictionary<string, int[]>
        {
            ["Dm"] = new[] { 50, 57, 62, 65 }, ["Gm"] = new[] { 43, 55, 58, 62 }, ["A"] = new[] { 45, 57, 61, 64 },
            ["A7"] = new[] { 45, 55, 61, 64 }, ["Bb"] = new[] { 46, 58, 62, 65 }, ["F"] = new[] { 41, 57, 60, 65 },
            ["C"] = new[] { 48, 55, 60, 64 },
        };   // ilki bas (tuba), gerisi akordeon

        static float Hz(float midi) => 440f * Mathf.Pow(2, (midi - 69) / 12f);

        /// <summary>Bütün parçayı üretir (mono, SR örnek/sn, en yüksek ±0.85).</summary>
        public static float[] Uret()
        {
            var rnd = new System.Random(1999);
            float v = Vurus;
            int olcu = GIRIS_AKOR.Length + A_AKOR.Length * 2 + B_AKOR.Length + SON_AKOR.Length;
            float sure = olcu * 4 * v;
            int N = (int)(sure * SR), kuyruk = 4 * SR;
            var kuru = new float[N + kuyruk];

            // Akorlar ve melodi zaman çizelgesi
            var akorlar = new List<(float bas, float sure, string ad)>();
            var melodi = new List<(float bas, float sure, int nota, float guc)>();
            float t0 = 0;
            void Akorlar(string[] dizi)
            {
                foreach (var a in dizi)
                {
                    var p = a.Split('/');
                    if (p.Length == 1) akorlar.Add((t0, 4, a));
                    else { akorlar.Add((t0, 2, p[0])); akorlar.Add((t0 + 2, 2, p[1])); }
                    t0 += 4;
                }
            }
            void Melodi(string yazi, float bas, float guc)
            {
                float t = bas;
                foreach (var parca in yazi.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var p = parca.Split(':');
                    float d = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture);
                    if (p[0] != "r") melodi.Add((t, d, int.Parse(p[0]), guc));
                    t += d;
                }
            }
            Akorlar(GIRIS_AKOR);
            float aBas = t0; Akorlar(A_AKOR);
            float bBas = t0; Akorlar(B_AKOR);
            float a2Bas = t0; Akorlar(A_AKOR);
            float sonBas = t0; Akorlar(SON_AKOR);
            Melodi(A_MELODI, aBas, 0.75f);
            Melodi(B_MELODI, bBas, 0.8f);
            Melodi(A_MELODI, a2Bas, 0.9f);

            // ---- Pirinç: melodi; ikinci A'da bir oktav aşağıdan korno ve akorun altındaki sesten ikinci ses ----
            foreach (var m in melodi)
            {
                Piring(kuru, m.bas * v, m.sure * v, Hz(m.nota), 0.26f * m.guc, 1);
                if (m.bas >= a2Bas)
                {
                    Piring(kuru, m.bas * v, m.sure * v, Hz(m.nota - 12), 0.12f * m.guc, 0.5f);
                    int alt = AltSes(akorlar, m.bas, m.nota);
                    if (alt > 0) Piring(kuru, m.bas * v, m.sure * v, Hz(alt), 0.09f * m.guc, 0.6f);
                }
                else if (m.bas >= bBas) Piring(kuru, m.bas * v, m.sure * v, Hz(m.nota - 12), 0.07f * m.guc, 0.45f);
            }

            // ---- Tuba (vuruş 1 ve 3: kök ve beşli) ve akordeon (2 ve 4) ----
            foreach (var a in akorlar)
            {
                var n = AKOR[a.ad];
                bool giris = a.bas < aBas;
                for (float b = 0; b < a.sure; b += 1)
                {
                    float t = (a.bas + b) * v;
                    bool agir = ((int)(a.bas + b)) % 2 == 0;
                    if (agir)
                    {
                        if (giris && a.bas < 8) continue;   // girişin ilk iki ölçüsü yalnızca trampet ve davul
                        int bas = b == 0 ? n[0] : n[0] + 7 - (n[0] + 7 > 52 ? 12 : 0);   // akorun ilk vuruşu kök, sonra beşli
                        Tuba(kuru, t, v * 0.55f, Hz(bas), 0.22f);
                    }
                    else if (!giris || a.bas >= 8)
                        for (int i = 1; i < n.Length; i++) Akordeon(kuru, t, v * 0.42f, Hz(n[i]), 0.045f);
                }
            }

            // ---- Davul: girişte trampet sarması ve timpani, sonra marş deseni; bölüm başlarında zil ----
            float[] bolumBasi = { aBas, bBas, a2Bas };
            for (float b = 0; b < olcu * 4; b += 1)
            {
                float t = b * v;
                int ol = (int)(b / 4), vu = (int)b % 4;
                if (b < 8)
                {
                    // Giriş: kreşendo trampet sarması, ölçü başlarında timpani
                    for (int k = 0; k < 8; k++) Trampet(kuru, t + k * v / 8, 0.05f + 0.13f * (b + k / 8f) / 8f, rnd);
                    if (vu == 0) Timpani(kuru, t, Hz(38), 0.32f);
                    continue;
                }
                if (vu == 0 || vu == 2) Davul(kuru, t, vu == 0 ? 0.26f : 0.17f);
                Trampet(kuru, t, vu % 2 == 1 ? 0.22f : 0.1f, rnd);
                if (vu == 3)
                {
                    // Her ikinci ölçünün sonunda 16'lık yürüyüş, bölüm geçişinden önce sarma
                    bool gecis = Array.Exists(bolumBasi, x => Mathf.Approximately(x, b + 1)) || b + 1 >= olcu * 4;
                    if (gecis) for (int k = 1; k < 8; k++) Trampet(kuru, t + k * v / 8, 0.08f + 0.12f * k / 8f, rnd);
                    else if (ol % 2 == 1) for (int k = 1; k < 4; k++) Trampet(kuru, t + k * v / 4, 0.12f, rnd);
                }
            }
            foreach (var bb in bolumBasi) Zil(kuru, bb * v, 0.12f, rnd);
            Timpani(kuru, sonBas * v, Hz(46), 0.3f);
            Timpani(kuru, (sonBas + 4) * v, Hz(45), 0.32f);

            // ---- Oda yankısı, döngü dikişi, kaset havası ----
            var islak = Yanki(kuru);
            var cikis = new float[N];
            for (int i = 0; i < kuru.Length; i++)
            {
                float x = kuru[i] + islak[i] * 0.28f;
                cikis[i % N] += x;   // kuyruk başa eklenir: sonu başına boşluksuz bağlanır
            }
            var lp = new AltGecis(4800);
            float tepe = 0, dcx = 0, dcy = 0;
            for (int i = 0; i < N; i++)
            {
                float hisirti = ((float)rnd.NextDouble() * 2 - 1) * 0.004f;
                float y = (float)Math.Tanh(lp.Isle(cikis[i]) * 1.3f);
                dcy = y - dcx + 0.99f * dcy; dcx = y;   // sabit bileşen (DC) süzgeci
                cikis[i] = dcy + hisirti;
                tepe = Mathf.Max(tepe, Mathf.Abs(cikis[i]));
            }
            float olcek = tepe > 0 ? 0.85f / tepe : 1;
            for (int i = 0; i < N; i++) cikis[i] *= olcek;
            return cikis;
        }

        /// <summary>Melodi notasının altındaki ilk akor sesi (en az küçük üçlü aşağıda): ikinci ses.</summary>
        static int AltSes(List<(float bas, float sure, string ad)> akorlar, float zaman, int nota)
        {
            foreach (var a in akorlar)
            {
                if (zaman < a.bas || zaman >= a.bas + a.sure) continue;
                int enIyi = -1;
                foreach (var s in AKOR[a.ad])
                    for (int o = -24; o <= 24; o += 12)
                    {
                        int c = s + o;
                        if (c <= nota - 3 && c > enIyi) enIyi = c;
                    }
                return enIyi >= nota - 9 ? enIyi : -1;
            }
            return -1;
        }

        // ======================= Çalgılar =======================

        /// <summary>Pirinç: iki hafif akortsuz testere, açılıp kapanan filtre, gecikmeli vibrato.</summary>
        static void Piring(float[] b, float bas, float sure, float f, float guc, float parlaklik)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.12f) * SR);
            double f1 = 0, f2 = 0;
            var lp = new AltGecis(1000);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float vib = 1 + 0.004f * Mathf.Sin(2 * Mathf.PI * 5.2f * t) * Mathf.Clamp01((t - 0.18f) / 0.25f);
                f1 += f * vib * 1.003 / SR; f2 += f * vib * 0.997 / SR;
                float x = (float)((f1 - Math.Floor(f1)) * 2 - 1 + (f2 - Math.Floor(f2)) * 2 - 1) * 0.5f;
                if (i % 16 == 0) lp.Ayarla(Mathf.Min(SR * 0.45f, f * 1.5f + parlaklik * (2400 * Mathf.Exp(-t / 0.18f) + 700)));
                float zarf = t < 0.035f ? t / 0.035f : t < 0.13f ? 1 - 0.2f * (t - 0.035f) / 0.095f : 0.8f;
                if (t > sure) zarf *= Mathf.Max(0, 1 - (t - sure) / 0.12f);
                b[s0 + i] += lp.Isle(x) * zarf * guc;
            }
        }

        /// <summary>Tuba: testere + alt sinüs, kısa ve yuvarlak.</summary>
        static void Tuba(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.1f) * SR);
            double faz = 0;
            var lp = new AltGecis(600);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += f / SR;
                float fr = (float)(faz - Math.Floor(faz));
                float x = (fr * 2 - 1) * 0.6f + Mathf.Sin(2 * Mathf.PI * fr) * 0.7f;
                if (i % 16 == 0) lp.Ayarla(350 + 700 * Mathf.Exp(-t / 0.08f));
                float zarf = t < 0.02f ? t / 0.02f : Mathf.Exp(-(t - 0.02f) / 0.35f);
                if (t > sure) zarf *= Mathf.Max(0, 1 - (t - sure) / 0.1f);
                b[s0 + i] += lp.Isle(x) * zarf * guc;
            }
        }

        /// <summary>Akordeon: iki akortsuz kare dalga, kısa vuruş.</summary>
        static void Akordeon(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.06f) * SR);
            double f1 = 0, f2 = 0;
            var lp = new AltGecis(1700);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                f1 += f * 1.005 / SR; f2 += f * 0.995 / SR;
                float x = ((f1 - Math.Floor(f1)) < 0.5 ? 1f : -1f) + ((f2 - Math.Floor(f2)) < 0.5 ? 1f : -1f);
                float zarf = t < 0.012f ? t / 0.012f : 1 - 0.3f * Mathf.Clamp01((t - 0.012f) / sure);
                if (t > sure) zarf *= Mathf.Max(0, 1 - (t - sure) / 0.06f);
                b[s0 + i] += lp.Isle(x * 0.5f) * zarf * guc;
            }
        }

        static void Trampet(float[] b, float bas, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(0.16f * SR);
            var bp = new BantGecis(1900, 0.9f);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float gurultu = bp.Isle((float)rnd.NextDouble() * 2 - 1) * Mathf.Exp(-t / 0.055f);
                float ton = Mathf.Sin(2 * Mathf.PI * 185 * t) * Mathf.Exp(-t / 0.03f) * 0.5f;
                b[s0 + i] += (gurultu * 1.6f + ton) * guc;
            }
        }

        static void Davul(float[] b, float bas, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)(0.35f * SR);
            double faz = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += (45 + 50 * Mathf.Exp(-t / 0.04f)) / SR;
                b[s0 + i] += (float)Math.Sin(2 * Math.PI * faz) * Mathf.Exp(-t / 0.12f) * guc;
            }
        }

        static void Timpani(float[] b, float bas, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)(1.6f * SR);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = Mathf.Sin(2 * Mathf.PI * f * t) + 0.4f * Mathf.Sin(2 * Mathf.PI * f * 1.5f * t) * Mathf.Exp(-t / 0.15f);
                b[s0 + i] += x * Mathf.Exp(-t / 0.5f) * Mathf.Min(1, t / 0.004f) * guc;
            }
        }

        static void Zil(float[] b, float bas, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(1.8f * SR);
            float onceki = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = (float)rnd.NextDouble() * 2 - 1;
                float yuksek = x - onceki; onceki = x;   // kaba yüksek geçiren
                b[s0 + i] += yuksek * Mathf.Exp(-t / 0.5f) * guc;
            }
        }

        // ======================= Yankı ve süzgeçler =======================

        /// <summary>Schroeder yankısı: dört sönümlü tarak, iki tüm geçiren.</summary>
        static float[] Yanki(float[] x)
        {
            var y = new float[x.Length];
            int[] tarak = { 558, 594, 638, 678 };
            int on = (int)(0.02f * SR);
            foreach (var d in tarak)
            {
                var hat = new float[d]; int k = 0; float sonum = 0;
                for (int i = 0; i < x.Length; i++)
                {
                    float c = hat[k];
                    sonum = c * 0.7f + sonum * 0.3f;
                    hat[k] = (i >= on ? x[i - on] : 0) + sonum * 0.8f;
                    k = (k + 1) % d;
                    y[i] += c * 0.25f;
                }
            }
            foreach (var d in new[] { 278, 112 })
            {
                var hat = new float[d]; int k = 0;
                for (int i = 0; i < y.Length; i++)
                {
                    float c = hat[k], g = y[i];
                    hat[k] = g + c * 0.5f;
                    y[i] = c - g * 0.5f;
                    k = (k + 1) % d;
                }
            }
            return y;
        }

        /// <summary>İki kutuplu alçak geçiren (biquad, Q = 0.707).</summary>
        struct AltGecis
        {
            float b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public AltGecis(float f) : this() { Ayarla(f); }
            public void Ayarla(float f)
            {
                float w = 2 * Mathf.PI * Mathf.Min(f, SR * 0.45f) / SR, cs = Mathf.Cos(w), al = Mathf.Sin(w) / (2 * 0.707f), a0 = 1 + al;
                b0 = (1 - cs) / 2 / a0; b1 = (1 - cs) / a0; b2 = b0; a1 = -2 * cs / a0; a2 = (1 - al) / a0;
            }
            public float Isle(float x)
            {
                float y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x; y2 = y1; y1 = y;
                return y;
            }
        }

        struct BantGecis
        {
            float b0, b2, a1, a2, x1, x2, y1, y2;
            public BantGecis(float f, float q) : this()
            {
                float w = 2 * Mathf.PI * f / SR, al = Mathf.Sin(w) / (2 * q), a0 = 1 + al;
                b0 = al / a0; b2 = -al / a0; a1 = -2 * Mathf.Cos(w) / a0; a2 = (1 - al) / a0;
            }
            public float Isle(float x)
            {
                float y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x; y2 = y1; y1 = y;
                return y;
            }
        }
    }
}
