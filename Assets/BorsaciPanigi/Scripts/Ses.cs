using System;
using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// HTML'deki Web Audio tarifleri (osilatör + filtrelenmiş gürültü + üstel zarf) PCM olarak üretilir.
    /// "Sahneyi Kur" aracı bunları Assets/BorsaciPanigi/Sesler/ içine WAV olarak kaydeder.
    /// </summary>
    public static class SesSentez
    {
        public const int SR = 44100;
        static readonly System.Random rnd = new System.Random(3);

        /// <summary>Döngü sesleri: oyunda sürekli çalar, sesi açılıp kısılır.</summary>
        public static readonly string[] DONGULER = { "ugultu", "siren", "zil" };

        static float Osc(string tip, double faz)
        {
            double f = faz - Math.Floor(faz);
            switch (tip)
            {
                case "square": return f < 0.5 ? 1f : -1f;
                case "sawtooth": return (float)(2 * f - 1);
                case "triangle": return (float)(1 - 4 * Math.Abs(f - 0.5));
                default: return (float)Math.Sin(2 * Math.PI * f);
            }
        }

        /// <summary>Web Audio: setValueAtTime(guc) → exponentialRamp(0.0001, sure); frekans istenirse f→f2 üstel kayar.</summary>
        static void Ton(float[] b, float f, float sure, string tip = "sine", float guc = 0.2f, float f2 = -1, float gecikme = 0)
        {
            int s0 = (int)(gecikme * SR), n = (int)(sure * SR);
            double faz = 0;
            for (int i = 0; i < n; i++)
            {
                int k = s0 + i;
                if (k >= b.Length) break;
                float tt = (float)i / SR;
                float fr = f2 > 0 ? f * Mathf.Pow(f2 / f, tt / sure) : f;
                faz += fr / SR;
                float g = guc * Mathf.Pow(0.0001f / guc, tt / sure);
                b[k] += Osc(tip, faz) * g;
            }
        }

        struct Biquad
        {
            double b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public void Ayarla(string tip, double f, double q)
            {
                f = Math.Min(f, SR * 0.45);
                double w0 = 2 * Math.PI * f / SR, cs = Math.Cos(w0), sn = Math.Sin(w0), alfa;
                switch (tip)
                {
                    case "lowpass":
                        alfa = sn / (2 * Math.Pow(10, q / 20));
                        b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2; break;
                    case "highpass":
                        alfa = sn / (2 * Math.Pow(10, q / 20));
                        b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = (1 + cs) / 2; break;
                    default: // bandpass
                        alfa = sn / (2 * q);
                        b0 = alfa; b1 = 0; b2 = -alfa; break;
                }
                double a0 = 1 + alfa;
                b0 /= a0; b1 /= a0; b2 /= a0; a1 = -2 * cs / a0; a2 = (1 - alfa) / a0;
            }
            public double Isle(double x)
            {
                double y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x; y2 = y1; y1 = y;
                return y;
            }
        }

        static void Gurultu(float[] b, float sure, string tip, float f, float guc, float f2 = -1, float q = 1, float gecikme = 0)
        {
            int s0 = (int)(gecikme * SR), n = (int)(sure * SR);
            var bq = new Biquad();
            bq.Ayarla(tip, f, q);
            for (int i = 0; i < n; i++)
            {
                int k = s0 + i;
                if (k >= b.Length) break;
                float tt = (float)i / SR;
                if (f2 > 0 && i % 16 == 0) bq.Ayarla(tip, f * Mathf.Pow(f2 / f, tt / sure), q);
                float g = guc * Mathf.Pow(0.0001f / guc, tt / sure);
                b[k] += (float)bq.Isle(rnd.NextDouble() * 2 - 1) * g;
            }
        }

        static void Kaydet(Dictionary<string, float[]> d, string ad, float sure, Action<float[]> ciz)
        {
            var b = new float[(int)(sure * SR)];
            ciz(b);
            for (int i = 0; i < b.Length; i++) b[i] = (float)Math.Tanh(b[i]); // yumuşak kırpma (kompresör yerine)
            d[ad] = b;
        }

        /// <summary>Oyundaki tüm sesler, adlarıyla.</summary>
        public static Dictionary<string, float[]> HepsiniUret()
        {
            var d = new Dictionary<string, float[]>();

            // Floresan uğultusu: 120 Hz + 240 Hz
            var ug = new float[SR];
            for (int i = 0; i < ug.Length; i++) { double t = (double)i / SR; ug[i] = (float)(Math.Sin(2 * Math.PI * 120 * t) + 0.3 * Math.Sin(2 * Math.PI * 240 * t)) * 0.75f; }
            d["ugultu"] = ug;

            // Siren: testere dişi, 0.7 Hz ile ±320 Hz salınım, alçak geçiren 1800 Hz (döngü ikinci periyottan)
            int per = 63000; // 10/7 sn
            var sir = new float[per * 2];
            var lp = new Biquad(); lp.Ayarla("lowpass", 1800, 1);
            double faz = 0;
            for (int i = 0; i < sir.Length; i++)
            {
                double t = (double)i / SR;
                faz += (819 + 320 * Math.Sin(2 * Math.PI * 0.7 * t)) / SR;
                sir[i] = (float)lp.Isle(Osc("sawtooth", faz));
            }
            var sirD = new float[per];
            Array.Copy(sir, per, sirD, 0, per);
            d["siren"] = sirD;

            // Telefon zili: 440 + 480 Hz, 20 Hz titreşim (WAV'a sığsın diye yarıya ölçekli)
            var zil = new float[SR];
            for (int i = 0; i < zil.Length; i++)
            {
                double t = (double)i / SR;
                double trem = 0.5 + 0.5 * Math.Sin(2 * Math.PI * 20 * t);
                zil[i] = (float)((Math.Sin(2 * Math.PI * 440 * t) + Math.Sin(2 * Math.PI * 480 * t)) * trem * 0.5);
            }
            d["zil"] = zil;

            Kaydet(d, "yumruk", 0.2f, b => { Ton(b, 110, 0.15f, "sine", 0.5f, 45); Gurultu(b, 0.07f, "bandpass", 2400, 0.25f, -1, 2); Gurultu(b, 0.05f, "highpass", 4000, 0.12f, -1, 1, 0.03f); });
            Kaydet(d, "ogut", 1.25f, b =>
            {
                Gurultu(b, 1.2f, "bandpass", 500, 0.35f, 900, 2);
                Ton(b, 70, 1.2f, "sawtooth", 0.08f, 90);
                for (int i = 0; i < 8; i++) Gurultu(b, 0.05f, "bandpass", 1500, 0.15f, -1, 4, i * 0.12f);
            });
            Kaydet(d, "sikisma", 1.1f, b => { Ton(b, 60, 0.6f, "square", 0.15f, 40); Gurultu(b, 0.8f, "lowpass", 600, 0.3f, 150); Ton(b, 880, 0.15f, "square", 0.08f, -1, 0.6f); Ton(b, 880, 0.15f, "square", 0.08f, -1, 0.9f); });
            Kaydet(d, "dan", 0.65f, b => { Ton(b, 520, 0.6f, "sine", 0.25f); Ton(b, 1340, 0.6f, "sine", 0.15f); Ton(b, 2210, 0.6f, "sine", 0.08f); Gurultu(b, 0.05f, "highpass", 3000, 0.2f); });
            Kaydet(d, "vin", 0.3f, b => Gurultu(b, 0.25f, "bandpass", 600, 0.18f, 2400, 1.5f));
            Kaydet(d, "tok", 0.15f, b => { Ton(b, 140, 0.12f, "sine", 0.35f, 70); Gurultu(b, 0.06f, "lowpass", 900, 0.2f); });
            Kaydet(d, "klink", 0.3f, b => { Ton(b, 2100, 0.25f, "sine", 0.15f); Ton(b, 2750, 0.2f, "sine", 0.08f); });
            Kaydet(d, "hisirti", 0.15f, b => Gurultu(b, 0.12f, "highpass", 2500, 0.08f));
            Kaydet(d, "tekme", 0.5f, b => { Ton(b, 80, 0.25f, "sine", 0.6f, 40); Gurultu(b, 0.2f, "lowpass", 400, 0.3f); Ton(b, 330, 0.4f, "square", 0.04f, 300, 0.05f); });
            Kaydet(d, "sicrama", 1.9f, b =>
            {
                Gurultu(b, 1.2f, "lowpass", 4000, 0.5f, 300);
                Gurultu(b, 0.9f, "bandpass", 1200, 0.25f, 600, 3, 0.15f);
                for (int i = 0; i < 10; i++) Gurultu(b, 0.04f, "highpass", 5000, 0.2f, -1, 1, 0.3f + (float)rnd.NextDouble() * 1.5f);
            });
            Kaydet(d, "sartelAc", 0.4f, b => { Ton(b, 90, 0.3f, "square", 0.25f, 40); Gurultu(b, 0.15f, "lowpass", 800, 0.4f); });
            Kaydet(d, "sartelKapa", 0.7f, b => { Ton(b, 60, 0.3f, "square", 0.25f, 40); Gurultu(b, 0.15f, "lowpass", 800, 0.4f); Ton(b, 120, 0.6f, "sawtooth", 0.08f, 30, 0.05f); });
            Kaydet(d, "adimlar", 2.8f, b =>
            {
                for (int i = 0; i < 6; i++)
                {
                    Ton(b, 70, 0.18f, "sine", 0.35f - i * 0.02f, 50, i * 0.5f);
                    Gurultu(b, 0.06f, "lowpass", 500, 0.12f, -1, 1, i * 0.5f);
                }
            });
            Kaydet(d, "duduk", 0.65f, b => { Ton(b, 1800, 0.25f, "square", 0.08f, 1700); Ton(b, 1800, 0.3f, "square", 0.08f, 1650, 0.3f); });
            Kaydet(d, "jingle", 0.75f, b => { float[] f = { 523, 659, 784, 1046 }; for (int i = 0; i < 4; i++) Ton(b, f[i], 0.3f, "square", 0.07f, -1, i * 0.13f); });
            Kaydet(d, "ahize", 0.15f, b => { Gurultu(b, 0.1f, "bandpass", 1500, 0.3f); Ton(b, 300, 0.08f, "square", 0.05f); });
            Kaydet(d, "kazandi", 1.35f, b => { float[] f = { 392, 523, 659, 784, 1046 }; for (int i = 0; i < 5; i++) Ton(b, f[i], 0.5f, "triangle", 0.12f, -1, i * 0.12f); Ton(b, 1568, 0.6f, "sine", 0.1f, -1, 0.7f); });
            Kaydet(d, "kaybetti", 1.3f, b => { float[] f = { 392, 330, 262, 196 }; for (int i = 0; i < 4; i++) Ton(b, f[i], 0.5f, "square", 0.08f, -1, i * 0.25f); });
            foreach (var f in new[] { 330, 440, 660, 990, 1400 }) Kaydet(d, "bip" + f, 0.12f, b => Ton(b, f, 0.09f, "square", 0.08f));
            // Faks: arama tonu, cevap tonu, el sıkışma cızırtısı, yazıcı adımları
            Kaydet(d, "faks", 1.8f, b =>
            {
                Ton(b, 1100, 0.25f, "sine", 0.12f);
                Ton(b, 2100, 0.35f, "sine", 0.1f, -1, 0.3f);
                Gurultu(b, 0.45f, "bandpass", 1800, 0.18f, 1200, 3, 0.7f);
                for (int i = 0; i < 6; i++) Gurultu(b, 0.06f, "bandpass", 700, 0.2f, -1, 2, 1.2f + i * 0.09f);
            });
            // Öğütücüden dökülen kâğıt şeritlerinin hışırtısı
            Kaydet(d, "serit", 0.7f, b => { for (int i = 0; i < 10; i++) Gurultu(b, 0.035f, "highpass", 3500, 0.1f, -1, 1, i * 0.055f + (float)rnd.NextDouble() * 0.02f); });
            return d;
        }
    }

    /// <summary>
    /// Oyundaki sesleri çalar. Klipler Oyun nesnesindeki "Ses Klipleri" listesinden adlarıyla bulunur;
    /// listede olmayan bir ses varsa koddan üretilir. Bir WAV'ı kendi kaydınla değiştirirsen oyun onu çalar.
    /// </summary>
    public static class Ses
    {
        static AudioSource tek, ugultuK, sirenK, zilK;
        static float ugHedef, sirHedef, zilHedef;
        static readonly Dictionary<string, AudioClip> klipler = new Dictionary<string, AudioClip>();
        public static bool acik = true;
        public static float anaSes = 0.7f;
        /// <summary>Döngü seslerinin (uğultu, siren, zil) çarpanı: Ayarlar → Müzik ve uğultu.</summary>
        public static float dongu = 1;

        public static void Kur(Transform ebeveyn, AudioClip[] hazir)
        {
            klipler.Clear();
            if (hazir != null) foreach (var c in hazir) if (c != null) klipler[c.name] = c;
            Dictionary<string, float[]> uretilen = null;
            foreach (var ad in EksikAdlar())
            {
                if (uretilen == null) uretilen = SesSentez.HepsiniUret();
                var b = uretilen[ad];
                var c = AudioClip.Create(ad, b.Length, 1, SesSentez.SR, false);
                c.SetData(b, 0);
                klipler[ad] = c;
            }

            var kok = new GameObject("SesKaynaklari");
            kok.transform.SetParent(ebeveyn, false);
            tek = kok.AddComponent<AudioSource>();
            tek.playOnAwake = false; tek.spatialBlend = 0;
            ugultuK = Dongu(kok, klipler["ugultu"]);
            sirenK = Dongu(kok, klipler["siren"]);
            zilK = Dongu(kok, klipler["zil"]);
            AudioListener.volume = acik ? anaSes : 0;
        }

        static readonly string[] TUM_ADLAR =
        {
            "ugultu", "siren", "zil", "yumruk", "ogut", "sikisma", "dan", "vin", "tok", "klink", "hisirti", "tekme", "sicrama",
            "sartelAc", "sartelKapa", "adimlar", "duduk", "jingle", "ahize", "kazandi", "kaybetti", "bip330", "bip440", "bip660", "bip990", "bip1400",
            "faks", "serit",
        };

        static IEnumerable<string> EksikAdlar()
        {
            foreach (var ad in TUM_ADLAR) if (!klipler.ContainsKey(ad)) yield return ad;
        }

        static AudioSource Dongu(GameObject kok, AudioClip c)
        {
            var s = kok.AddComponent<AudioSource>();
            s.clip = c; s.loop = true; s.volume = 0; s.playOnAwake = false; s.spatialBlend = 0;
            s.Play();
            return s;
        }

        /// <summary>Döngü seslerini hedef seviyeye yumuşakça taşır (Web Audio setTargetAtTime gibi).</summary>
        public static void Guncelle(float dt)
        {
            if (tek == null) return;
            ugultuK.volume += (ugHedef * dongu - ugultuK.volume) * (1 - Mathf.Exp(-dt / 0.05f));
            sirenK.volume += (sirHedef * dongu - sirenK.volume) * (1 - Mathf.Exp(-dt / 0.08f));
            zilK.volume += (zilHedef * dongu - zilK.volume) * (1 - Mathf.Exp(-dt / 0.01f));
        }

        static void Cal(string ad, float hacim = 1)
        {
            if (tek != null && klipler.TryGetValue(ad, out var c)) tek.PlayOneShot(c, hacim);
        }

        // Döngülerin hedef sesleri HTML'deki kazançlarla aynı (WAV'daki ölçek düzeltmesi dahil)
        public static void Ugultu(bool a) => ugHedef = a ? 0.025f / 0.75f : 0;
        public static void Siren(bool a) => sirHedef = a ? 0.07f : 0;
        public static void Zil(bool caliyor) => zilHedef = caliyor && Time.unscaledTime % 3f < 1.4f ? 0.12f : 0;

        public static void Yumruk() => Cal("yumruk");
        public static void Ogut() => Cal("ogut");
        public static void Sikisma() => Cal("sikisma");
        public static void Dan() => Cal("dan");
        public static void Vin() => Cal("vin");
        public static void Tok(float h) => Cal("tok", Mathf.Min(1f, h * 0.04f / 0.35f));
        public static void Klink() => Cal("klink");
        public static void Hisirti() => Cal("hisirti");
        public static void Tekme() => Cal("tekme");
        public static void Sicrama() => Cal("sicrama");
        public static void Sartel(bool acik) => Cal(acik ? "sartelAc" : "sartelKapa");
        public static void Adimlar() => Cal("adimlar");
        public static void Duduk() => Cal("duduk");
        public static void Jingle() => Cal("jingle");
        public static void Bip(int f) => Cal("bip" + f);
        public static void Ahize() => Cal("ahize");
        public static void Kazandi() => Cal("kazandi");
        public static void Kaybetti() => Cal("kaybetti");
        public static void Faks() => Cal("faks");
        public static void Serit() => Cal("serit", 0.8f);

        public static bool AcKapa()
        {
            acik = !acik;
            AudioListener.volume = acik ? anaSes : 0;
            if (!acik) Konusma.Sustur();
            return acik;
        }
    }
}
