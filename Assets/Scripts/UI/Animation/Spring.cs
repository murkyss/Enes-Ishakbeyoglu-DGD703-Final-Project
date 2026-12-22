using System;
using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Yay ayarı (Remotion spring: kütle, sönüm, sertlik).</summary>
    [Serializable]
    public struct SpringSettings
    {
        public float kutle, sonum, sertlik;
        public SpringSettings(float kutle, float sonum, float sertlik) { this.kutle = kutle; this.sonum = sonum; this.sertlik = sertlik; }

        /// <summary>Sarsıntısız, hızlı kayma (sayfa geçişi, ~0.5 sn; kritik sönümlü).</summary>
        public static readonly SpringSettings YUMUSAK = new SpringSettings(1, 28, 200);
        /// <summary>Kâğıt/klasör masaya iner, hafif taşar.</summary>
        public static readonly SpringSettings KAGIT = new SpringSettings(1, 14, 120);
        /// <summary>Pager, raptiye.</summary>
        public static readonly SpringSettings ZIPLAK = new SpringSettings(1, 10, 100);
        /// <summary>Seçim çubuğu, düğme.</summary>
        public static readonly SpringSettings SERT = new SpringSettings(1, 22, 260);
        /// <summary>Mühür vurur.</summary>
        public static readonly SpringSettings DAMGA = new SpringSettings(1, 12, 260);
        /// <summary>Yapışkan not sallanır.</summary>
        public static readonly SpringSettings YAPRAK = new SpringSettings(1, 6, 120);
    }

    /// <summary>Remotion'daki spring() ve Easing ile aynı matematik (önizlemedeki anim.js ile birebir).</summary>
    public static class Spring
    {
        /// <summary>0'dan 1'e giden yayın t saniyedeki değeri (kapalı çözüm, kareden bağımsız).</summary>
        public static float Deger(float t, SpringSettings a)
        {
            if (t <= 0) return 0;
            double m = a.kutle, c = a.sonum, k = a.sertlik;
            double w0 = Math.Sqrt(k / m), z = c / (2 * Math.Sqrt(k * m));
            if (z < 1)
            {
                double wd = w0 * Math.Sqrt(1 - z * z);
                return (float)(1 - Math.Exp(-z * w0 * t) * (Math.Cos(wd * t) + (z * w0 / wd) * Math.Sin(wd * t)));
            }
            if (Math.Abs(z - 1) < 1e-6) return (float)(1 - Math.Exp(-w0 * t) * (1 + w0 * t));
            double s = Math.Sqrt(z * z - 1), r1 = -w0 * (z - s), r2 = -w0 * (z + s);
            double c1 = r2 / (r2 - r1), c2 = -r1 / (r2 - r1);
            return (float)(1 - (c1 * Math.Exp(r1 * t) + c2 * Math.Exp(r2 * t)));
        }

        static readonly Dictionary<SpringSettings, float> sureler = new Dictionary<SpringSettings, float>();

        /// <summary>Yayın durulduğu süre (|1 - x| &lt; 0.002).</summary>
        public static float Sure(SpringSettings a)
        {
            if (sureler.TryGetValue(a, out var s)) return s;
            float son = 0;
            for (float t = 0; t < 10; t += 1 / 120f) if (Mathf.Abs(1 - Deger(t, a)) > 0.002f) son = t;
            return sureler[a] = son + 1 / 60f;
        }
    }

    /// <summary>Yumuşatma eğrileri (cubic-bezier).</summary>
    public static class Easing
    {
        public static Func<float, float> Bezier(float x1, float y1, float x2, float y2)
        {
            float A(float a, float b) => 1 - 3 * b + 3 * a;
            float B(float a, float b) => 3 * b - 6 * a;
            float C(float a) => 3 * a;
            float F(float t, float a, float b) => ((A(a, b) * t + B(a, b)) * t + C(a)) * t;
            float D(float t, float a, float b) => 3 * A(a, b) * t * t + 2 * B(a, b) * t + C(a);
            return x =>
            {
                if (x <= 0) return 0; if (x >= 1) return 1;
                float t = x;
                for (int i = 0; i < 8; i++) { float e = F(t, x1, x2) - x, d = D(t, x1, x2); if (Mathf.Abs(e) < 1e-6f || Mathf.Abs(d) < 1e-6f) break; t -= e / d; }
                return F(t, y1, y2);
            };
        }

        public static readonly Func<float, float> LINEER = x => x;
        /// <summary>Hızlı başlar, yumuşak durur.</summary>
        public static readonly Func<float, float> CIKIS = Bezier(0.16f, 1, 0.3f, 1);
        /// <summary>Yavaş başlar, hızlanarak çıkar.</summary>
        public static readonly Func<float, float> GIRIS = Bezier(0.7f, 0, 0.84f, 0);
        public static readonly Func<float, float> GIRISCIKIS = Bezier(0.65f, 0, 0.35f, 1);
        /// <summary>Hafif taşar.</summary>
        public static readonly Func<float, float> GERI = Bezier(0.34f, 1.56f, 0.64f, 1);
    }
}
