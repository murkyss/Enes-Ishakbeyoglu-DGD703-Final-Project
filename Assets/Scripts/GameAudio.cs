using System;
using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// HTML'deki Web Audio tarifleri (osilatör + filtrelenmiş gürültü + üstel zarf) PCM olarak üretilir.
    /// "Sahneyi Kur" aracı bunları Assets/Audio/ içine WAV olarak kaydeder.
    /// </summary>
    public static class SoundSynth
    {
        public const int SR = 44100;
        static readonly System.Random rnd = new System.Random(3);

        /// <summary>Döngü sesleri: oyunda sürekli çalar, sesi açılıp kısılır.</summary>
        public static readonly string[] DONGULER = { "Hum", "Siren", "PhoneRing" };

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

        /// <summary>Uzaktan gelmiş gibi: tizleri kısılır, kısa bir oda yankısı eklenir.</summary>
        static void Uzak(float[] b, float kesim = 2500)
        {
            var lp = new Biquad(); lp.Ayarla("lowpass", kesim, 0);
            for (int i = 0; i < b.Length; i++) b[i] = (float)lp.Isle(b[i]);
            int[] gec = { (int)(0.031f * SR), (int)(0.047f * SR), (int)(0.083f * SR) };
            float[] g = { 0.35f, 0.25f, 0.15f };
            for (int i = b.Length - 1; i >= 0; i--)
                for (int k = 0; k < gec.Length; k++) if (i - gec[k] >= 0) b[i] += b[i - gec[k]] * g[k];
        }

        /// <summary>
        /// Oyun içi ofis ortamı: başka masalarda klavye, uzakta çalan telefonlar, kâğıt, zımba, fotokopi, sandalye, kupa,
        /// havalimanında anons çanı ve sürekli hafif mırıltı. Hepsi kısık ve "uzak"; GameAudio.Ortam bunları rastgele aralıklarla çalar.
        /// </summary>
        static void OrtamUret(Dictionary<string, float[]> d)
        {
            // Klavye: düzensiz aralıklı tuş vuruşları, arada boşluk tuşu; üç ayrı daktilocu
            for (int v = 1; v <= 3; v++)
            {
                int vv = v;
                Kaydet(d, "AmbientKeyboard" + v, 1.4f + v * 0.5f, b =>
                {
                    float t = 0.02f;
                    while (t < b.Length / (float)SR - 0.15f)
                    {
                        bool bosluk = rnd.NextDouble() < 0.12;
                        float g = 0.10f + (float)rnd.NextDouble() * 0.06f;
                        Gurultu(b, 0.012f, "bandpass", bosluk ? 1600 : 2600 + (float)rnd.NextDouble() * 1400, g, -1, 1.5f, t);
                        Ton(b, bosluk ? 150 : 210 + (float)rnd.NextDouble() * 60, 0.025f, "sine", g * 0.8f, -1, t);
                        t += 0.07f + (float)rnd.NextDouble() * (vv == 2 ? 0.16f : 0.11f) + (rnd.NextDouble() < 0.08 ? 0.35f : 0);
                    }
                    Uzak(b, 3200);
                });
            }
            // Masa telefonu (kırmızı telefondan farklı): 90'lar elektronik zil, iki çalış
            Kaydet(d, "AmbientPhone", 4.2f, b =>
            {
                for (int c = 0; c < 2; c++)
                    for (int i = 0; i < 20; i++)
                        Ton(b, i % 2 == 0 ? 1320 : 1660, 0.05f, "square", 0.07f, -1, c * 2.2f + i * 0.05f);
                Uzak(b, 1800);
            });
            Kaydet(d, "AmbientPaper", 1.3f, b =>
            {
                for (int i = 0; i < 6; i++)
                    Gurultu(b, 0.06f + (float)rnd.NextDouble() * 0.1f, "bandpass", 2200 + (float)rnd.NextDouble() * 2500, 0.08f + (float)rnd.NextDouble() * 0.06f, -1, 1.2f, i * 0.17f + (float)rnd.NextDouble() * 0.05f);
                Uzak(b, 4000);
            });
            Kaydet(d, "AmbientStapler", 0.4f, b =>
            {
                Gurultu(b, 0.015f, "bandpass", 2000, 0.25f, -1, 2); Ton(b, 3200, 0.06f, "sine", 0.05f);
                Gurultu(b, 0.02f, "bandpass", 1400, 0.3f, -1, 2, 0.09f); Ton(b, 180, 0.05f, "sine", 0.2f, 120, 0.09f);
                Uzak(b, 3000);
            });
            // Fotokopi: motor, her sayfada bir sürtünme, sonunda bip
            Kaydet(d, "AmbientCopier", 4.2f, b =>
            {
                for (int i = 0; i < b.Length - (int)(0.4f * SR); i++)
                {
                    double t = (double)i / SR;
                    double ac = Math.Max(0, Math.Min(1, Math.Min(t / 0.3, (3.8 - t) / 0.3)));
                    b[i] += (float)((Math.Sin(2 * Math.PI * 95 * t) * 0.5 + Math.Sin(2 * Math.PI * 190 * t) * 0.2) * 0.05 * ac);
                }
                for (int p = 0; p < 4; p++) Gurultu(b, 0.35f, "bandpass", 900, 0.12f, 2600, 1.5f, 0.4f + p * 0.82f);
                Ton(b, 1250, 0.12f, "square", 0.03f, -1, 3.9f);
                Uzak(b, 2200);
            });
            Kaydet(d, "AmbientChair", 0.6f, b =>
            {
                Ton(b, 820, 0.45f, "triangle", 0.07f, 1250, 0.02f);
                Gurultu(b, 0.3f, "bandpass", 700, 0.05f, 500, 3);
                Uzak(b, 2500);
            });
            Kaydet(d, "AmbientMug", 0.5f, b =>
            {
                Ton(b, 1850, 0.25f, "sine", 0.06f); Ton(b, 2930, 0.18f, "sine", 0.035f); Ton(b, 4100, 0.12f, "sine", 0.02f);
                Ton(b, 140, 0.08f, "sine", 0.12f, 90); Gurultu(b, 0.03f, "lowpass", 800, 0.08f);
                Uzak(b, 4500);
            });
            // Havalimanı anons çanı (ding-dong)
            Kaydet(d, "AmbientAnnouncement", 2.6f, b =>
            {
                foreach (var (f, t) in new[] { (659f, 0f), (523f, 0.55f) })
                {
                    Ton(b, f, 1.6f, "sine", 0.12f, -1, t); Ton(b, f * 2, 0.9f, "sine", 0.04f, -1, t); Ton(b, f * 3.01f, 0.5f, "sine", 0.015f, -1, t);
                }
                Uzak(b, 3000);
            });
            // Uzaktan kalkan jet: kabaran ve sönen boğuk gürleme, üstünde ince türbin ıslığı
            Kaydet(d, "AmbientJet", 7f, b =>
            {
                var lpj = new Biquad();
                for (int i = 0; i < b.Length; i++)
                {
                    float t = (float)i / SR, z = t / 7f;
                    float zarf = Mathf.Sin(Mathf.PI * Mathf.Pow(z, 0.7f));
                    if (i % 32 == 0) lpj.Ayarla("lowpass", 250 + 900 * Mathf.Sin(Mathf.PI * z), 0);
                    b[i] += (float)lpj.Isle(rnd.NextDouble() * 2 - 1) * 0.35f * zarf * zarf;
                    b[i] += Mathf.Sin(2 * Mathf.PI * (1900 + 900 * z) * t) * 0.006f * zarf;
                }
                Uzak(b, 2000);
            });
            // Sürekli mırıltı: havalandırma ve uzaktan konuşma uğultusu; sonu başına bağlanır
            int n = 8 * SR, bindir = SR;
            var m = new float[n + bindir];
            var lp = new Biquad(); lp.Ayarla("lowpass", 260, 0);
            var bp = new Biquad(); bp.Ayarla("bandpass", 450, 0.9);
            double kahve = 0;
            for (int i = 0; i < m.Length; i++)
            {
                double t = (double)i / SR;
                double w = rnd.NextDouble() * 2 - 1;
                kahve = kahve * 0.995 + w * 0.05;
                double konusma = bp.Isle(w) * (0.5 + 0.5 * Math.Sin(2 * Math.PI * 0.7 * t + Math.Sin(2 * Math.PI * 0.23 * t) * 2)) * (0.6 + 0.4 * Math.Sin(2 * Math.PI * 3.1 * t));
                m[i] = (float)(lp.Isle(kahve) * 0.9 + konusma * 0.18) * 0.15f;   // oyun seslerinin çok altında
            }
            var dongu = new float[n];
            for (int i = 0; i < n; i++) dongu[i] = m[i];
            for (int i = 0; i < bindir; i++) { float a = (float)i / bindir; dongu[i] = m[i] * a + m[n + i] * (1 - a); }
            d["AmbientMurmur"] = dongu;
        }

        /// <summary>Oyundaki tüm sesler, adlarıyla.</summary>
        public static Dictionary<string, float[]> HepsiniUret()
        {
            var d = new Dictionary<string, float[]>();

            // Floresan uğultusu: 120 Hz + 240 Hz
            var ug = new float[SR];
            for (int i = 0; i < ug.Length; i++) { double t = (double)i / SR; ug[i] = (float)(Math.Sin(2 * Math.PI * 120 * t) + 0.3 * Math.Sin(2 * Math.PI * 240 * t)) * 0.75f; }
            d["Hum"] = ug;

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
            d["Siren"] = sirD;

            // Telefon zili: 440 + 480 Hz, 20 Hz titreşim (WAV'a sığsın diye yarıya ölçekli)
            var zil = new float[SR];
            for (int i = 0; i < zil.Length; i++)
            {
                double t = (double)i / SR;
                double trem = 0.5 + 0.5 * Math.Sin(2 * Math.PI * 20 * t);
                zil[i] = (float)((Math.Sin(2 * Math.PI * 440 * t) + Math.Sin(2 * Math.PI * 480 * t)) * trem * 0.5);
            }
            d["PhoneRing"] = zil;

            Kaydet(d, "Punch", 0.2f, b => { Ton(b, 110, 0.15f, "sine", 0.5f, 45); Gurultu(b, 0.07f, "bandpass", 2400, 0.25f, -1, 2); Gurultu(b, 0.05f, "highpass", 4000, 0.12f, -1, 1, 0.03f); });
            Kaydet(d, "Shred", 1.25f, b =>
            {
                Gurultu(b, 1.2f, "bandpass", 500, 0.35f, 900, 2);
                Ton(b, 70, 1.2f, "sawtooth", 0.08f, 90);
                for (int i = 0; i < 8; i++) Gurultu(b, 0.05f, "bandpass", 1500, 0.15f, -1, 4, i * 0.12f);
            });
            Kaydet(d, "Jam", 1.1f, b => { Ton(b, 60, 0.6f, "square", 0.15f, 40); Gurultu(b, 0.8f, "lowpass", 600, 0.3f, 150); Ton(b, 880, 0.15f, "square", 0.08f, -1, 0.6f); Ton(b, 880, 0.15f, "square", 0.08f, -1, 0.9f); });
            Kaydet(d, "Clang", 0.65f, b => { Ton(b, 520, 0.6f, "sine", 0.25f); Ton(b, 1340, 0.6f, "sine", 0.15f); Ton(b, 2210, 0.6f, "sine", 0.08f); Gurultu(b, 0.05f, "highpass", 3000, 0.2f); });
            Kaydet(d, "Whoosh", 0.3f, b => Gurultu(b, 0.25f, "bandpass", 600, 0.18f, 2400, 1.5f));
            Kaydet(d, "Thud", 0.15f, b => { Ton(b, 140, 0.12f, "sine", 0.35f, 70); Gurultu(b, 0.06f, "lowpass", 900, 0.2f); });
            Kaydet(d, "Clink", 0.3f, b => { Ton(b, 2100, 0.25f, "sine", 0.15f); Ton(b, 2750, 0.2f, "sine", 0.08f); });
            Kaydet(d, "Rustle", 0.15f, b => Gurultu(b, 0.12f, "highpass", 2500, 0.08f));
            Kaydet(d, "Kick", 0.5f, b => { Ton(b, 80, 0.25f, "sine", 0.6f, 40); Gurultu(b, 0.2f, "lowpass", 400, 0.3f); Ton(b, 330, 0.4f, "square", 0.04f, 300, 0.05f); });
            Kaydet(d, "Splash", 1.9f, b =>
            {
                Gurultu(b, 1.2f, "lowpass", 4000, 0.5f, 300);
                Gurultu(b, 0.9f, "bandpass", 1200, 0.25f, 600, 3, 0.15f);
                for (int i = 0; i < 10; i++) Gurultu(b, 0.04f, "highpass", 5000, 0.2f, -1, 1, 0.3f + (float)rnd.NextDouble() * 1.5f);
            });
            Kaydet(d, "BreakerOn", 0.4f, b => { Ton(b, 90, 0.3f, "square", 0.25f, 40); Gurultu(b, 0.15f, "lowpass", 800, 0.4f); });
            Kaydet(d, "BreakerOff", 0.7f, b => { Ton(b, 60, 0.3f, "square", 0.25f, 40); Gurultu(b, 0.15f, "lowpass", 800, 0.4f); Ton(b, 120, 0.6f, "sawtooth", 0.08f, 30, 0.05f); });
            Kaydet(d, "Footsteps", 2.8f, b =>
            {
                for (int i = 0; i < 6; i++)
                {
                    Ton(b, 70, 0.18f, "sine", 0.35f - i * 0.02f, 50, i * 0.5f);
                    Gurultu(b, 0.06f, "lowpass", 500, 0.12f, -1, 1, i * 0.5f);
                }
            });
            Kaydet(d, "Whistle", 0.65f, b => { Ton(b, 1800, 0.25f, "square", 0.08f, 1700); Ton(b, 1800, 0.3f, "square", 0.08f, 1650, 0.3f); });
            Kaydet(d, "Jingle", 0.75f, b => { float[] f = { 523, 659, 784, 1046 }; for (int i = 0; i < 4; i++) Ton(b, f[i], 0.3f, "square", 0.07f, -1, i * 0.13f); });
            Kaydet(d, "Handset", 0.15f, b => { Gurultu(b, 0.1f, "bandpass", 1500, 0.3f); Ton(b, 300, 0.08f, "square", 0.05f); });
            Kaydet(d, "Win", 1.35f, b => { float[] f = { 392, 523, 659, 784, 1046 }; for (int i = 0; i < 5; i++) Ton(b, f[i], 0.5f, "triangle", 0.12f, -1, i * 0.12f); Ton(b, 1568, 0.6f, "sine", 0.1f, -1, 0.7f); });
            Kaydet(d, "Lose", 1.3f, b => { float[] f = { 392, 330, 262, 196 }; for (int i = 0; i < 4; i++) Ton(b, f[i], 0.5f, "square", 0.08f, -1, i * 0.25f); });
            foreach (var f in new[] { 330, 440, 660, 990, 1400 }) Kaydet(d, "Beep" + f, 0.12f, b => Ton(b, f, 0.09f, "square", 0.08f));
            // Faks: arama tonu, cevap tonu, el sıkışma cızırtısı, yazıcı adımları
            Kaydet(d, "Fax", 1.8f, b =>
            {
                Ton(b, 1100, 0.25f, "sine", 0.12f);
                Ton(b, 2100, 0.35f, "sine", 0.1f, -1, 0.3f);
                Gurultu(b, 0.45f, "bandpass", 1800, 0.18f, 1200, 3, 0.7f);
                for (int i = 0; i < 6; i++) Gurultu(b, 0.06f, "bandpass", 700, 0.2f, -1, 2, 1.2f + i * 0.09f);
            });
            // Öğütücüden dökülen kâğıt şeritlerinin hışırtısı
            Kaydet(d, "PaperStrips", 0.7f, b => { for (int i = 0; i < 10; i++) Gurultu(b, 0.035f, "highpass", 3500, 0.1f, -1, 1, i * 0.055f + (float)rnd.NextDouble() * 0.02f); });
            // Masaya kayan kâğıt: yükselen hışırtı ve yumuşak bir tok
            Kaydet(d, "PaperSlide", 0.45f, b => { Gurultu(b, 0.32f, "bandpass", 1400, 0.22f, 3800, 1.2f); Gurultu(b, 0.1f, "lowpass", 500, 0.15f, -1, 1, 0.28f); });
            OrtamUret(d);
            // Tüplü televizyon açılışı: tok, cızırtı ve tiz ıslık
            Kaydet(d, "TvOn", 0.8f, b => { Ton(b, 70, 0.2f, "sine", 0.3f, 40); Gurultu(b, 0.5f, "bandpass", 3000, 0.12f, 1500, 0.8f, 0.05f); Ton(b, 7800, 0.7f, "sine", 0.02f, -1, 0.05f); });
            return d;
        }
    }

    /// <summary>
    /// Oyundaki sesleri çalar. Klipler Oyun nesnesindeki "Ses Klipleri" listesinden adlarıyla bulunur;
    /// listede olmayan bir ses varsa koddan üretilir. Bir WAV'ı kendi kaydınla değiştirirsen oyun onu çalar.
    /// </summary>
    public static class GameAudio
    {
        static AudioSource tek, ugultuK, sirenK, zilK, muzikK, miriltiK;
        static AudioSource[] ortamK;
        static float ugHedef, sirHedef, zilHedef, muzikHedef, miriltiHedef;
        const float MUZIK = 0.35f;   // menü müziğinin tam sesi (Ayarlar → Müzik ile çarpılır)
        // Ofis seslerinin tam sesi (Ayarlar → Ofis sesleri ile çarpılır): oyun efektlerinin aşağı yukarı onda biri, rahatsız etmesin
        const float ORTAM = 1f, MIRILTI = 0.5f;
        static readonly Dictionary<string, AudioClip> klipler = new Dictionary<string, AudioClip>();
        public static bool acik = true;
        public static float anaSes = 0.7f;
        /// <summary>Menü müziğinin çarpanı: Ayarlar → Müzik (0: kapalı).</summary>
        public static float muzikSes = 1;
        /// <summary>Oyun içi ofis seslerinin (floresan uğultusu, mırıltı, uzaktan klavye, telefon...) çarpanı: Ayarlar → Ofis sesleri.</summary>
        public static float ortamSes = 0.6f;

        public static void Kur(Transform ebeveyn, AudioClip[] hazir)
        {
            klipler.Clear();
            if (hazir != null) foreach (var c in hazir) if (c != null) klipler[c.name] = c;
            Dictionary<string, float[]> uretilen = null;
            foreach (var ad in EksikAdlar())
            {
                if (uretilen == null) uretilen = SoundSynth.HepsiniUret();
                var b = uretilen[ad];
                var c = AudioClip.Create(ad, b.Length, 1, SoundSynth.SR, false);
                c.SetData(b, 0);
                klipler[ad] = c;
            }

            var kok = new GameObject("AudioSources");
            kok.transform.SetParent(ebeveyn, false);
            tek = kok.AddComponent<AudioSource>();
            tek.playOnAwake = false; tek.spatialBlend = 0;
            ugultuK = Dongu(kok, klipler["Hum"]);
            sirenK = Dongu(kok, klipler["Siren"]);
            zilK = Dongu(kok, klipler["PhoneRing"]);
            if (!klipler.TryGetValue("MenuMusic", out var mz))
            {
                var b = MusicSynth.Uret();
                mz = AudioClip.Create("MenuMusic", b.Length, 1, MusicSynth.SR, false);
                mz.SetData(b, 0);
                klipler["MenuMusic"] = mz;
            }
            muzikK = Dongu(kok, mz);
            muzikK.Stop();
            GameMusic.Kur(kok);
            miriltiK = Dongu(kok, klipler["AmbientMurmur"]);
            ortamK = new AudioSource[4];
            for (int i = 0; i < ortamK.Length; i++) { ortamK[i] = kok.AddComponent<AudioSource>(); ortamK[i].playOnAwake = false; ortamK[i].spatialBlend = 0; }
            for (int i = 0; i < ortamSonraki.Length; i++) ortamSonraki[i] = -1;
            AudioListener.volume = acik ? anaSes : 0;
        }

        static readonly string[] TUM_ADLAR =
        {
            "Hum", "Siren", "PhoneRing", "Punch", "Shred", "Jam", "Clang", "Whoosh", "Thud", "Clink", "Rustle", "Kick", "Splash",
            "BreakerOn", "BreakerOff", "Footsteps", "Whistle", "Jingle", "Handset", "Win", "Lose", "Beep330", "Beep440", "Beep660", "Beep990", "Beep1400",
            "Fax", "PaperStrips", "PaperSlide", "TvOn",
            "AmbientKeyboard1", "AmbientKeyboard2", "AmbientKeyboard3", "AmbientPhone", "AmbientPaper", "AmbientStapler", "AmbientCopier",
            "AmbientChair", "AmbientMug", "AmbientAnnouncement", "AmbientMurmur", "AmbientJet",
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
            GameMusic.Guncelle(dt, muzikSes);
            // Oyun müziği çalarken alarmı müziğin gerilim katmanı duyurur: siren susar (müzik kapalıysa siren çalar)
            float sir = GameMusic.SireninYerinde ? 0 : sirHedef;
            // Floresan uğultusu ofis sesleriyle birlikte ayarlanır; siren ve telefon zili oyun uyarısıdır, yalnızca genel sesle kısılır
            ugultuK.volume += (ugHedef * ortamSes - ugultuK.volume) * (1 - Mathf.Exp(-dt / 0.05f));
            sirenK.volume += (sir - sirenK.volume) * (1 - Mathf.Exp(-dt / 0.08f));
            zilK.volume += (zilHedef - zilK.volume) * (1 - Mathf.Exp(-dt / 0.01f));
            miriltiK.volume += (miriltiHedef * MIRILTI * ortamSes - miriltiK.volume) * (1 - Mathf.Exp(-dt / 0.8f));
            OrtamCal();
            // Müzik yavaşça girer ve söner; tamamen sönünce durur, sonraki girişte baştan başlar
            muzikK.volume += (muzikHedef * MUZIK * muzikSes - muzikK.volume) * (1 - Mathf.Exp(-dt / (muzikHedef > 0 ? 0.5f : 0.8f)));
            bool duyulur = muzikHedef * muzikSes > 0;
            if (duyulur && !muzikK.isPlaying) { muzikK.volume = 0; muzikK.Play(); }
            else if (!duyulur && muzikK.isPlaying && muzikK.volume < 0.002f) muzikK.Stop();
        }

        // ---- Ofis ortamı ----
        // (ad, en kısa ve en uzun aralık sn, güç, elektrik gerekir mi): elektrik kesilince klavye ve fotokopi susar
        static readonly (string ad, float min, float max, float guc, bool elektrik)[] ORTAM_SESLERI =
        {
            ("AmbientKeyboard1", 4, 10, 0.55f, true), ("AmbientKeyboard2", 5, 13, 0.5f, true), ("AmbientKeyboard3", 6, 15, 0.5f, true),
            ("AmbientPhone", 28, 60, 0.45f, false), ("AmbientPaper", 10, 24, 0.5f, false), ("AmbientStapler", 20, 45, 0.45f, false),
            ("AmbientCopier", 50, 100, 0.45f, true), ("AmbientChair", 16, 38, 0.4f, false), ("AmbientMug", 18, 40, 0.45f, false),
            ("AmbientAnnouncement", 35, 70, 0.6f, false),
        };
        static readonly float[] ortamSonraki = new float[ORTAM_SESLERI.Length];
        static bool ortamAcik, ortamElektrik, ortamHavalimani;
        static int ortamSira;
        /// <summary>Test için: çalınan ofis sesi sayısı ve sürekli mırıltının şimdiki sesi.</summary>
        public static int ortamSayac;
        public static float MiriltiSes => miriltiK != null ? miriltiK.volume : 0;

        /// <summary>Pist camındaki uçak kalkarken uzaktan jet sesi (ofis sesleriyle birlikte ayarlanır; yalnızca oyun sürerken).</summary>
        public static void Jet()
        {
            if (!ortamAcik || ortamSes <= 0 || ortamK == null || !klipler.TryGetValue("AmbientJet", out var c)) return;
            var k = ortamK[ortamSira++ % ortamK.Length];
            k.panStereo = 0.3f;
            k.PlayOneShot(c, 0.6f * ORTAM * ortamSes);
        }

        /// <summary>Ofis ortamının durumu (her kare): oyun sürüyor mu, elektrik var mı, mekan havalimanı mı.</summary>
        public static void Ortam(bool oyunda, bool elektrik, LocationType mekan)
        {
            ortamAcik = oyunda; ortamElektrik = elektrik; ortamHavalimani = mekan == LocationType.Havalimani;
            miriltiHedef = oyunda ? (elektrik ? 1 : 0.35f) : 0;   // karanlıkta havalandırma durur, konuşma uğultusu kalır
        }

        static void OrtamCal()
        {
            float simdi = Time.unscaledTime;
            for (int i = 0; i < ORTAM_SESLERI.Length; i++)
            {
                var s = ORTAM_SESLERI[i];
                bool uygun = ortamAcik && (!s.elektrik || ortamElektrik) && (s.ad != "AmbientAnnouncement" || ortamHavalimani);
                // Uygun değilken saat ileri kurulur: oyuna girince sesler hemen değil, kendi aralıklarıyla gelir
                if (!uygun || ortamSonraki[i] < 0) { ortamSonraki[i] = simdi + UnityEngine.Random.Range(s.min * 0.3f, s.max); continue; }
                if (simdi < ortamSonraki[i]) continue;
                ortamSonraki[i] = simdi + UnityEngine.Random.Range(s.min, s.max);
                if (ortamSes <= 0 || !klipler.TryGetValue(s.ad, out var c)) continue;
                var k = ortamK[ortamSira++ % ortamK.Length];
                k.panStereo = UnityEngine.Random.Range(-0.7f, 0.7f);   // ofisin farklı köşelerinden
                k.PlayOneShot(c, s.guc * UnityEngine.Random.Range(0.55f, 1f) * ORTAM * ortamSes);
                ortamSayac++;
            }
        }

        /// <summary>Menü müziğinin seviyesi: 1 menülerde, kısık (0.5) faksta, 0 oyunda.</summary>
        public static void Muzik(float seviye) => muzikHedef = seviye;
        public static bool MuzikCaliyor => muzikK != null && muzikK.isPlaying && muzikK.volume > 0.01f;
        /// <summary>Test için: alarm sireninin şimdiki sesi.</summary>
        public static float SirenSes => sirenK != null ? sirenK.volume : 0;

        static void Cal(string ad, float hacim = 1)
        {
            if (!NetEvents.Ses(ad, hacim)) return;   // online: kurucunun sesleri herkese gider (Network/NetEvents.cs)
            Oynat(ad, hacim);
        }

        /// <summary>Sesi yalnız bu bilgisayarda çalar (kurucudan gelen ses olayları da buradan).</summary>
        public static void Oynat(string ad, float hacim = 1)
        {
            if (tek != null && klipler.TryGetValue(ad, out var c)) tek.PlayOneShot(c, hacim);
        }

        // Döngülerin hedef sesleri HTML'deki kazançlarla aynı (WAV'daki ölçek düzeltmesi dahil)
        public static void Ugultu(bool a) => ugHedef = a ? 0.025f / 0.75f : 0;
        public static void Siren(bool a) => sirHedef = a ? 0.07f : 0;
        public static void Zil(bool caliyor) => zilHedef = caliyor && GameTime.t % 3f < 1.4f ? 0.12f : 0;

        public static void Yumruk() => Cal("Punch");
        public static void Ogut() => Cal("Shred");
        public static void Sikisma() => Cal("Jam");
        public static void Dan() => Cal("Clang");
        public static void Vin() => Cal("Whoosh");
        public static void Tok(float h) => Cal("Thud", Mathf.Min(1f, h * 0.04f / 0.35f));
        public static void Klink() => Cal("Clink");
        public static void Hisirti() => Cal("Rustle");
        public static void Tekme() => Cal("Kick");
        public static void Sicrama() => Cal("Splash");
        public static void Sartel(bool acik) => Cal(acik ? "BreakerOn" : "BreakerOff");
        public static void Adimlar() => Cal("Footsteps");
        public static void Duduk() => Cal("Whistle");
        public static void Jingle() => Cal("Jingle");
        public static void Bip(int f) => Cal("Beep" + f);
        public static void Ahize() => Cal("Handset");
        public static void Kazandi() => Cal("Win");
        public static void Kaybetti() => Cal("Lose");
        public static void Faks() => Cal("Fax");
        public static void Serit() => Cal("PaperStrips", 0.8f);
        public static void Kagit(float h = 1) => Cal("PaperSlide", h);
        public static void TvAc() => Cal("TvOn");

        public static bool AcKapa()
        {
            acik = !acik;
            AudioListener.volume = acik ? anaSes : 0;
            if (!acik) Speech.Sustur();
            return acik;
        }
    }
}
