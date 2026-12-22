using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Oyun içi müzik: her bölümün kendi melodisi, aynı uzunlukta üç katman halinde (birlikte başlar, birlikte döner).
    ///   0 sakin   — yeşilde yalnızca bu çalar (yumuşak akorlar ve bölümün melodisi)
    ///   1 nabız   — sarıda (kontrollü çöküş) eklenir: bas ve hafif ritim, rahatsız etmeden
    ///   2 gerilim — kırmızıda / alarmda eklenir: 16'lık ostinato, ağır davul, alarm motifi, yükselen gürültü. Sirenin yerini alır.
    /// Ses koddan üretilir (MuzikSentez gibi): bölüm seçilince arka planda hazırlanır, dosya ve sahne kaydı gerekmez.
    /// Hangi katmanın ne kadar çalacağını Game.Music.cs söyler.
    /// </summary>
    public static class GameMusic
    {
        const int SR = MusicSynth.SR;
        /// <summary>Oyun içi müziğin tam sesi (menü müziğinden biraz kısık: oyun seslerinin altında kalsın). Ayarlar → Müzik ile çarpılır.</summary>
        const float SES = 0.3f;
        public const int KATMAN = 3;

        // ======================= Parçalar =======================
        enum MusicStyle { Ofis, Dotcom, Karartma, Havalimani }

        class Part
        {
            public MusicStyle tarz; public float bpm; public int tohum;
            public string[] akor; public string melodi;
        }

        // Akorlar: kök (bas, 2. oktav) ve ses dizisi (akor sesleri)
        static readonly Dictionary<string, (int kok, int[] ses)> AKOR = new Dictionary<string, (int, int[])>
        {
            ["Dm9"] = (38, new[] { 53, 57, 60, 64 }), ["Gm7"] = (43, new[] { 55, 58, 62, 65 }), ["C7"] = (36, new[] { 52, 55, 58, 64 }),
            ["Fmaj7"] = (41, new[] { 53, 57, 60, 64 }), ["Bbmaj7"] = (46, new[] { 50, 53, 57, 58 }), ["Em7b5"] = (40, new[] { 52, 55, 58, 62 }),
            ["A7"] = (45, new[] { 55, 57, 61, 64 }), ["Dm"] = (38, new[] { 53, 57, 62, 65 }),
            ["Em"] = (40, new[] { 55, 59, 64, 67 }), ["C"] = (36, new[] { 55, 60, 64, 67 }), ["G"] = (43, new[] { 55, 59, 62, 67 }),
            ["D"] = (38, new[] { 54, 57, 62, 66 }), ["Am"] = (45, new[] { 57, 60, 64, 69 }), ["B7"] = (47, new[] { 54, 57, 59, 63 }),
            ["F"] = (41, new[] { 57, 60, 65, 69 }), ["E"] = (40, new[] { 56, 59, 64, 68 }),
            ["Ebmaj7"] = (39, new[] { 51, 55, 58, 62 }), ["Am7b5"] = (45, new[] { 55, 57, 60, 63 }), ["D7"] = (38, new[] { 54, 57, 60, 62 }),
            ["Cm7"] = (36, new[] { 51, 55, 58, 60 }),
        };

        /// <summary>Bölüm sırasıyla (no 1-4; sonrası başa döner). Her biri 16 ölçü, 4/4; melodi "nota:vuruş" (r = sus).</summary>
        static readonly Part[] PARCALAR =
        {
            // 1 — İflas Holding, 1999: Re minör, sinsi bir büro cazı (vibrafon, elektrik piyano, kontrbas, fırça)
            new Part { tarz = MusicStyle.Ofis, bpm = 96, tohum = 1999,
                akor = new[] { "Dm9", "Gm7", "C7", "Fmaj7", "Bbmaj7", "Em7b5", "A7", "Dm", "Dm9", "Gm7", "C7", "Fmaj7", "Bbmaj7", "Gm7", "A7", "Dm" },
                melodi = "r:1 69:.5 72:.5 74:1 72:1 | 70:1.5 69:.5 67:2 | r:1 67:.5 70:.5 72:1 70:1 | 69:3 r:1 | " +
                         "r:.5 65:.5 69:.5 72:.5 74:1.5 72:.5 | 70:1 67:1 64:1.5 r:.5 | 61:1 64:1 67:1 69:1 | 62:3 r:1 | " +
                         "r:1 69:.5 72:.5 74:1 77:1 | 79:1.5 77:.5 74:2 | r:1 76:.5 74:.5 72:1 70:1 | 69:2 72:2 | " +
                         "74:1.5 72:.5 70:1 69:1 | 67:1.5 70:.5 69:1 67:1 | 64:1 67:1 73:1 76:1 | 74:2 r:2" },
            // 2 — Patiköy.com, 2000: Mi minör, çevirmeli modem çağı çip-pop (kare dalga arpej, synth bas)
            new Part { tarz = MusicStyle.Dotcom, bpm = 116, tohum = 2000,
                akor = new[] { "Em", "C", "G", "D", "Em", "C", "Am", "B7", "Em", "C", "G", "D", "C", "Am", "B7", "Em" },
                melodi = "71:.5 71:.5 74:.5 71:.5 69:1 67:1 | 67:.5 69:.5 71:1 64:2 | 74:.5 74:.5 76:.5 74:.5 71:1 67:1 | 69:3 r:1 | " +
                         "71:.5 71:.5 74:.5 71:.5 76:1 74:1 | 72:.5 71:.5 69:1 67:2 | 69:.5 71:.5 72:1 76:1 72:1 | 71:3 r:1 | " +
                         "79:1 76:.5 74:.5 76:1 71:1 | 72:1 76:1 79:2 | 78:.5 79:.5 78:.5 76:.5 74:2 | 74:1 78:1 81:2 | " +
                         "79:1.5 76:.5 72:1 76:1 | 74:1 72:1 69:2 | 71:1 75:1 78:1 75:1 | 76:3 r:1" },
            // 3 — Kesintron Enerji, 2001: La minör, karartma; karanlık synth, çan melodisi, elektrik vızıltısı
            new Part { tarz = MusicStyle.Karartma, bpm = 100, tohum = 2001,
                akor = new[] { "Am", "Am", "F", "F", "Dm", "Dm", "E", "E", "Am", "Am", "F", "G", "Dm", "F", "E", "E" },
                melodi = "76:2 72:1 71:1 | 69:4 | r:1 72:1 77:1 76:1 | 72:4 | 74:2 77:1 76:1 | 74:3 72:1 | 71:2 68:1 71:1 | 76:4 | " +
                         "81:2 79:1 76:1 | 77:1 76:1 72:2 | 72:1 74:1 76:1 77:1 | 79:2 74:2 | 77:2 74:1 72:1 | 72:2 69:2 | 68:1 71:1 74:1 76:1 | 76:2 r:2" },
            // 4 — Firar Havayolları, 2001: Sol minör, kalkış salonu bossası (naylon gitar, flüt)
            new Part { tarz = MusicStyle.Havalimani, bpm = 104, tohum = 2002,
                akor = new[] { "Gm7", "C7", "Fmaj7", "Bbmaj7", "Ebmaj7", "Am7b5", "D7", "Gm7", "Gm7", "C7", "Fmaj7", "Bbmaj7", "Ebmaj7", "Cm7", "D7", "Gm7" },
                melodi = "74:1.5 70:.5 72:1 74:1 | 76:1.5 74:.5 70:2 | 72:1 69:1 72:1 76:1 | 74:3 r:1 | " +
                         "74:1.5 70:.5 67:1 70:1 | 72:1.5 69:.5 67:1 63:1 | 66:1 69:1 72:1 74:1 | 70:3 r:1 | " +
                         "79:1.5 77:.5 74:1 70:1 | 76:1.5 74:.5 72:2 | 77:1 76:1 72:1 69:1 | 74:2 77:2 | " +
                         "79:1.5 75:.5 74:1 70:1 | 72:1.5 70:.5 67:1 63:1 | 66:1 69:1 72:1 78:1 | 79:2 r:2" },
        };

        static Part ParcaAl(int no) => PARCALAR[(Math.Max(1, no) - 1) % PARCALAR.Length];

        // ======================= Çalma =======================
        static AudioSource[] kanal;
        static readonly Dictionary<int, AudioClip[]> hazir = new Dictionary<int, AudioClip[]>();
        static Task<float[][]> uretim;
        static int uretimNo = -1, istenen = -1, calan = -1;
        static readonly float[] hedef = new float[KATMAN], seviye = new float[KATMAN];
        static float genel, sonCarpan = 1;

        /// <summary>Ses kaynakları (GameAudio.Kur çağırır; sahne değişince yeniden).</summary>
        public static void Kur(GameObject kok)
        {
            kanal = new AudioSource[KATMAN];
            for (int i = 0; i < KATMAN; i++)
            {
                var s = kok.AddComponent<AudioSource>();
                s.loop = true; s.playOnAwake = false; s.spatialBlend = 0; s.volume = 0; s.priority = 8;
                kanal[i] = s;
            }
            calan = -1;
            for (int i = 0; i < KATMAN; i++) seviye[i] = 0;
        }

        static bool Hazir(int no) => hazir.TryGetValue(no, out var c) && c[0] != null && c[1] != null && c[2] != null;

        /// <summary>Bu bölümün parçası çalınacak: hazır değilse arka planda üretilmeye başlar (birkaç saniye).</summary>
        public static void Hazirla(int no)
        {
            istenen = no;
            if (Hazir(no) || uretimNo == no || uretim != null) return;
            uretimNo = no;
            uretim = Task.Run(() => Uret(no));
        }

        /// <summary>Katmanların hedef seviyesi (0-1) ve genel seviye (mola, telefon... 0: susar).</summary>
        public static void Hedef(float sakin, float nabiz, float gerilim, float genelSeviye)
        {
            hedef[0] = sakin; hedef[1] = nabiz; hedef[2] = gerilim; genel = genelSeviye;
        }

        /// <summary>Her kare (GameAudio.Guncelle): üretimi kliplere çevirir, parçayı başlatır, katmanları yumuşakça taşır.</summary>
        public static void Guncelle(float dt, float carpan)
        {
            sonCarpan = carpan;
            if (kanal == null || kanal[0] == null) return;
            if (uretim != null && uretim.IsCompleted)
            {
                if (uretim.Status == TaskStatus.RanToCompletion)
                {
                    var v = uretim.Result;
                    var c = new AudioClip[KATMAN];
                    for (int i = 0; i < KATMAN; i++)
                    {
                        c[i] = AudioClip.Create($"oyunMuzigi{uretimNo}_{i}", v[i].Length, 1, SR, false);
                        c[i].SetData(v[i], 0);
                        c[i].hideFlags = HideFlags.DontUnloadUnusedAsset;   // sahne geçişinde silinmesin
                    }
                    hazir[uretimNo] = c;
                }
                else Debug.LogWarning("[Borsacı Paniği] Oyun müziği üretilemedi: " + uretim.Exception);
                uretim = null; uretimNo = -1;
                if (istenen >= 0 && !Hazir(istenen)) Hazirla(istenen);
            }

            bool duyulur = genel * carpan > 0.001f;
            if (duyulur && calan < 0 && istenen >= 0 && Hazir(istenen))
            {
                // Üç katman aynı anda başlar; aynı uzunlukta oldukları için döngüde de birlikte kalırlar
                var c = hazir[istenen];
                double bas = AudioSettings.dspTime + 0.08;
                for (int i = 0; i < KATMAN; i++) { kanal[i].clip = c[i]; kanal[i].volume = 0; seviye[i] = 0; kanal[i].PlayScheduled(bas); }
                calan = istenen;
            }
            float enCok = 0;
            for (int i = 0; i < KATMAN; i++)
            {
                float h = calan >= 0 && calan == istenen ? hedef[i] * genel : 0;
                // Gerilim hızlı girer (kırmızı hemen duyulsun), diğerleri yavaşça; çıkış hep yumuşak
                float tau = h > seviye[i] ? (i == 2 ? 0.35f : 1.2f) : 2f;
                seviye[i] += (h - seviye[i]) * (1 - Mathf.Exp(-dt / tau));
                kanal[i].volume = seviye[i] * SES * carpan;
                enCok = Mathf.Max(enCok, seviye[i]);
            }
            // Sustu (ya da başka bölüme geçildi): durur; sonraki girişte parça baştan başlar
            if (calan >= 0 && (!duyulur || calan != istenen) && enCok < 0.003f)
            {
                for (int i = 0; i < KATMAN; i++) kanal[i].Stop();
                calan = -1;
            }
        }

        /// <summary>Oyun müziği çalıyor mu (bölümün parçası başladı).</summary>
        public static bool Caliyor => calan >= 0 && kanal != null && kanal[0] != null && kanal[0].isPlaying;
        /// <summary>Katmanın şimdiki seviyesi (0-1, genel seviye dahil, Ayarlar → Müzik hariç).</summary>
        public static float Katman(int i) => seviye[i];
        /// <summary>Müzik alarmı kendisi duyuruyor: siren susar (müzik kapalıysa siren eskisi gibi çalar).</summary>
        public static bool SireninYerinde => Caliyor && calan == istenen && sonCarpan > 0.05f && genel > 0;
        public static string KatmanYazi => $"{seviye[0]:0.00}/{seviye[1]:0.00}/{seviye[2]:0.00}";

        // ======================= Üretim =======================
        static float Hz(float midi) => 440f * Mathf.Pow(2, (midi - 69) / 12f);

        static List<(float bas, float sure, int nota)> Notalar(string yazi)
        {
            var l = new List<(float, float, int)>();
            float t = 0;
            foreach (var parca in yazi.Split(new[] { ' ', '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var p = parca.Split(':');
                float d = float.Parse(p[1], CultureInfo.InvariantCulture);
                if (p[0] != "r") l.Add((t, d, int.Parse(p[0])));
                t += d;
            }
            return l;
        }

        /// <summary>Bölümün üç katmanı (mono, SR örnek/sn). Sonu başına bağlanır; katmanlar ortak ölçekle normalize edilir.</summary>
        public static float[][] Uret(int no)
        {
            var p = ParcaAl(no);
            var rnd = new System.Random(p.tohum);
            float v = 60f / p.bpm;
            int olcu = p.akor.Length, vurus = olcu * 4;
            int N = (int)(vurus * v * SR), kuyruk = 3 * SR;
            var k = new float[KATMAN][];
            for (int i = 0; i < KATMAN; i++) k[i] = new float[N + kuyruk];
            var akor = new (int kok, int[] ses)[olcu];
            for (int i = 0; i < olcu; i++) akor[i] = AKOR[p.akor[i]];
            var melodi = Notalar(p.melodi);
            float T(float vu) => vu * v;
            int Bas(int kok) => kok > 43 ? kok - 12 : kok;   // kontrbas/tuba bölgesi

            float[] yanki = { 0.24f, 0.14f, 0.12f };
            switch (p.tarz)
            {
                // ---------------------------------------------------------------- 1. Ofis
                case MusicStyle.Ofis:
                    for (int o = 0; o < olcu; o++)
                    {
                        var a = akor[o]; float t0 = T(o * 4);
                        Pad(k[0], t0, 4 * v, a.ses, 0.012f, 900);
                        foreach (var n in a.ses) { EPiyano(k[0], t0, 1.4f * v, Hz(n), 0.016f); EPiyano(k[0], t0 + T(2.5f), 0.9f * v, Hz(n), 0.011f); }
                        // Nabız: yürüyen kontrbas (kök, üçlü, beşli, sonraki köke yarım ses yaklaşma), fırça ve shaker
                        int kok = Bas(a.kok), ucl = kok + UcluAraligi(a), sonraki = Bas(akor[(o + 1) % olcu].kok);
                        int[] yuruyus = { kok, ucl, kok + 7, sonraki + (sonraki > kok + 7 ? -1 : 1) };
                        for (int b = 0; b < 4; b++) Tel(k[1], t0 + T(b), 0.9f * v, Hz(yuruyus[b]), 0.3f, 0.35f, rnd);
                        for (int b = 0; b < 8; b++)
                        {
                            Calkala(k[1], t0 + T(b * 0.5f + (b % 2 == 1 ? 0.08f : 0)), b % 2 == 0 ? 0.02f : 0.012f, rnd);
                            if (b == 2 || b == 6) Zilcik(k[1], t0 + T(b * 0.5f), 0.035f, 0.09f, rnd);
                        }
                        // Gerilim: alçak yaylılarda 16'lık ostinato, her vuruşta davul, iki ölçüde bir pirinç alarm
                        int[] ost = { a.kok + 12, a.kok + 12, a.kok + 19, a.kok + 12, a.kok + 24, a.kok + 12, a.kok + 19, a.kok + 13 };
                        for (int s = 0; s < 16; s++) Testere(k[2], t0 + T(s * 0.25f), 0.17f * v, Hz(ost[s % 8]), s % 4 == 0 ? 0.075f : 0.05f, 1600);
                        for (int b = 0; b < 4; b++) MusicSynth.Davul(k[2], t0 + T(b), b % 2 == 0 ? 0.3f : 0.22f);
                        if (o % 2 == 0)
                            for (int s = 0; s < 4; s++) MusicSynth.Piring(k[2], t0 + T(s * 0.5f), 0.42f * v, Hz(s % 2 == 0 ? 74 : 75), 0.09f, 1.2f);
                        Tremolo(k[2], t0, 4 * v, Hz(86), Hz(87), 0.012f);
                        GerilimSonu(k[2], o, olcu, t0, v, rnd);
                    }
                    foreach (var m in melodi) Vibrafon(k[0], T(m.bas), m.sure * v, Hz(m.nota), 0.08f);
                    break;

                // ---------------------------------------------------------------- 2. Dotcom
                case MusicStyle.Dotcom:
                    yanki = new[] { 0.18f, 0.08f, 0.08f };
                    for (int o = 0; o < olcu; o++)
                    {
                        var a = akor[o]; float t0 = T(o * 4);
                        Pad(k[0], t0, 4 * v, a.ses, 0.01f, 700);
                        for (int s = 0; s < 8; s++) Kare(k[0], t0 + T(s * 0.5f), 0.4f * v, Hz(a.ses[s % 4] + 12), 0.026f, 1500, false);
                        int kok = Bas(a.kok);
                        int[] bas8 = { kok, kok, kok + 12, kok, kok, kok + 12, kok + 7, kok + 12 };
                        for (int s = 0; s < 8; s++) Testere(k[1], t0 + T(s * 0.5f), 0.38f * v, Hz(bas8[s]), 0.1f, 420);
                        for (int b = 0; b < 4; b++)
                        {
                            if (b % 2 == 0) MusicSynth.Davul(k[1], t0 + T(b), 0.2f);
                            else MusicSynth.Trampet(k[1], t0 + T(b), 0.06f, rnd);
                        }
                        for (int s = 0; s < 8; s++) Zilcik(k[1], t0 + T(s * 0.5f), s % 2 == 1 ? 0.028f : 0.015f, 0.04f, rnd);
                        // Gerilim: iki oktav yukarıda hızlı arpej, her vuruşta davul, "modem" bip alarmı
                        for (int s = 0; s < 16; s++)
                        {
                            int[] y = { 0, 1, 2, 3, 2, 1, 2, 3 };
                            Kare(k[2], t0 + T(s * 0.25f), 0.2f * v, Hz(a.ses[y[s % 8]] + 24), 0.026f, 3000, false);
                        }
                        for (int b = 0; b < 4; b++) MusicSynth.Davul(k[2], t0 + T(b), 0.28f);
                        for (int b = 1; b < 4; b += 2) MusicSynth.Trampet(k[2], t0 + T(b), 0.16f, rnd);
                        if (o % 2 == 1)
                            for (int s = 0; s < 8; s++) Kare(k[2], t0 + T(2 + s * 0.25f), 0.2f * v, Hz(s % 2 == 0 ? 88 : 83), 0.022f, 4000, false);
                        GerilimSonu(k[2], o, olcu, t0, v, rnd);
                    }
                    foreach (var m in melodi) Kare(k[0], T(m.bas), m.sure * v * 0.92f, Hz(m.nota), 0.09f, 2400, true);
                    break;

                // ---------------------------------------------------------------- 3. Karartma
                case MusicStyle.Karartma:
                    yanki = new[] { 0.32f, 0.16f, 0.14f };
                    for (int o = 0; o < olcu; o++)
                    {
                        var a = akor[o]; float t0 = T(o * 4);
                        Pad(k[0], t0, 4 * v, a.ses, 0.016f, 520);
                        Sinus(k[0], t0, 4 * v, Hz(Bas(a.kok)), 0.06f);
                        int kok = Bas(a.kok);
                        for (int s = 0; s < 8; s++) Testere(k[1], t0 + T(s * 0.5f), 0.42f * v, Hz(kok), s % 2 == 0 ? 0.12f : 0.08f, 360);
                        for (int b = 0; b < 4; b++) MusicSynth.Davul(k[1], t0 + T(b), 0.13f);
                        for (int s = 1; s < 8; s += 2) Zilcik(k[1], t0 + T(s * 0.5f), 0.02f, 0.05f, rnd);
                        // Gerilim: testere ostinato, taiko, iki ölçüde bir elektrik vızıltısı (kesinti alarmı gibi)
                        int[] ost = { a.kok + 12, a.kok + 12, a.kok + 19, a.kok + 12, a.kok + 24, a.kok + 22, a.kok + 19, a.kok + 15 };
                        for (int s = 0; s < 16; s++) Testere(k[2], t0 + T(s * 0.25f), 0.18f * v, Hz(ost[s % 8]), s % 4 == 0 ? 0.07f : 0.048f, 1500);
                        for (int b = 0; b < 4; b++) MusicSynth.Davul(k[2], t0 + T(b), 0.26f);
                        Tom(k[2], t0, 70, 0.3f, rnd); Tom(k[2], t0 + T(2.5f), 62, 0.26f, rnd); Tom(k[2], t0 + T(3.5f), 55, 0.22f, rnd);
                        if (o % 2 == 1) Vizilti(k[2], t0 + T(2), 1.6f * v, 0.07f, rnd);
                        Tremolo(k[2], t0, 4 * v, Hz(a.kok + 36), Hz(a.kok + 37), 0.01f);
                        GerilimSonu(k[2], o, olcu, t0, v, rnd);
                    }
                    foreach (var m in melodi) Can(k[0], T(m.bas), m.sure * v, Hz(m.nota), 0.075f);
                    break;

                // ---------------------------------------------------------------- 4. Havalimanı
                default:
                    for (int o = 0; o < olcu; o++)
                    {
                        var a = akor[o]; float t0 = T(o * 4);
                        Pad(k[0], t0, 4 * v, a.ses, 0.008f, 800);
                        // Naylon gitar bossa vuruşu (tellere hafif kaydırarak)
                        float[] vurus2 = { 0, 1.5f, 2.5f, 3.25f };
                        foreach (var vu in vurus2)
                            for (int i = 0; i < a.ses.Length; i++)
                                Tel(k[0], t0 + T(vu) + i * 0.012f, 0.7f * v, Hz(a.ses[i]), 0.045f, 0.55f, rnd);
                        int kok = Bas(a.kok);
                        Tel(k[1], t0, 1.4f * v, Hz(kok), 0.3f, 0.3f, rnd);
                        Tel(k[1], t0 + T(1.5f), 0.45f * v, Hz(kok + 7), 0.26f, 0.3f, rnd);
                        Tel(k[1], t0 + T(2), 1.4f * v, Hz(kok), 0.3f, 0.3f, rnd);
                        Tel(k[1], t0 + T(3.5f), 0.45f * v, Hz(kok + 7), 0.26f, 0.3f, rnd);
                        foreach (var vu in new[] { 0f, 0.75f, 1.5f, 2.5f, 3f }) Tik(k[1], t0 + T(vu), 0.05f, rnd);
                        for (int s = 0; s < 16; s++) Calkala(k[1], t0 + T(s * 0.25f), s % 4 == 2 ? 0.016f : 0.009f, rnd);
                        // Gerilim: kesik yaylılar, timpani, tritonlu pirinç alarmı
                        int[] ost = { a.kok + 24, a.kok + 19, a.kok + 24, a.kok + 18, a.kok + 24, a.kok + 19, a.kok + 22, a.kok + 18 };
                        for (int s = 0; s < 16; s++) Testere(k[2], t0 + T(s * 0.25f), 0.16f * v, Hz(ost[s % 8]), s % 4 == 0 ? 0.05f : 0.034f, 1900);
                        MusicSynth.Timpani(k[2], t0, Hz(Bas(a.kok)), 0.3f);
                        for (int b = 0; b < 4; b++) MusicSynth.Davul(k[2], t0 + T(b), b == 0 ? 0.3f : 0.2f);
                        if (o % 2 == 0)
                        {
                            MusicSynth.Piring(k[2], t0 + T(0.5f), 0.6f * v, Hz(79), 0.08f, 1.2f);
                            MusicSynth.Piring(k[2], t0 + T(1.25f), 0.9f * v, Hz(73), 0.08f, 1.2f);
                        }
                        Tremolo(k[2], t0, 4 * v, Hz(84), Hz(85), 0.01f);
                        GerilimSonu(k[2], o, olcu, t0, v, rnd);
                    }
                    foreach (var m in melodi) Flut(k[0], T(m.bas), m.sure * v, Hz(m.nota), 0.1f, rnd);
                    break;
            }

            // ---- Oda yankısı, döngü dikişi, ortak ölçek ----
            var cikis = new float[KATMAN][];
            for (int i = 0; i < KATMAN; i++)
            {
                var islak = MusicSynth.Yanki(k[i]);
                var c = new float[N];
                for (int j = 0; j < k[i].Length; j++) c[j % N] += k[i][j] + islak[j] * yanki[i];   // kuyruk başa eklenir: dikişsiz döngü
                var lp = new MusicSynth.LowPass(5200);
                float dcx = 0, dcy = 0;
                for (int j = 0; j < N; j++)
                {
                    float y = lp.Isle(c[j]);
                    dcy = y - dcx + 0.995f * dcy; dcx = y;
                    c[j] = dcy;
                }
                cikis[i] = c;
            }
            // Üç katman birlikte çaldığında bile taşmasın; katmanlar arası denge korunur
            float tepe = 0;
            for (int j = 0; j < N; j++) tepe = Mathf.Max(tepe, Mathf.Abs(cikis[0][j] + cikis[1][j] + cikis[2][j]));
            float olcek = tepe > 0 ? 0.9f / tepe : 1;
            for (int i = 0; i < KATMAN; i++) for (int j = 0; j < N; j++) cikis[i][j] *= olcek;
            return cikis;
        }

        static int UcluAraligi((int kok, int[] ses) a)
        {
            foreach (var s in a.ses) { int r = ((s - a.kok) % 12 + 12) % 12; if (r == 3 || r == 4) return r; }
            return 7;
        }

        /// <summary>Gerilim katmanında her 8 ölçünün son iki ölçüsü: yükselen gürültü ve trampet sarması.</summary>
        static void GerilimSonu(float[] b, int o, int olcu, float t0, float v, System.Random rnd)
        {
            if (o % 8 == 6) Yukselen(b, t0, 8 * v, 0.07f, rnd);
            if (o % 8 == 7) for (int s = 0; s < 8; s++) MusicSynth.Trampet(b, t0 + (2 + s * 0.25f) * v, 0.08f + 0.1f * s / 8f, rnd);
        }

        // ======================= Çalgılar =======================
        static float Testere01(double faz) => (float)((faz - Math.Floor(faz)) * 2 - 1);
        static float Birak(float t, float sure, float birakma) => t > sure ? Mathf.Max(0, 1 - (t - sure) / birakma) : 1;

        /// <summary>Yumuşak akor yatağı: iki akortsuz testere, kapalı filtre, yavaş giriş.</summary>
        static void Pad(float[] b, float bas, float sure, int[] notalar, float guc, float kesim)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.6f) * SR);
            foreach (var nota in notalar)
            {
                float f = Hz(nota);
                double f1 = 0, f2 = 0;
                var lp = new MusicSynth.LowPass(kesim);
                for (int i = 0; i < n && s0 + i < b.Length; i++)
                {
                    float t = (float)i / SR;
                    f1 += f * 1.004 / SR; f2 += f * 0.996 / SR;
                    float x = (Testere01(f1) + Testere01(f2)) * 0.5f;
                    float zarf = Mathf.Clamp01(t / 0.45f) * Birak(t, sure, 0.6f);
                    b[s0 + i] += lp.Isle(x) * zarf * guc;
                }
            }
        }

        /// <summary>Elektrik piyano: FM, parlak vuruş, yumuşak sönüş.</summary>
        static void EPiyano(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.35f) * SR);
            double faz = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += f / SR;
                float w = (float)(2 * Math.PI * (faz - Math.Floor(faz)));
                float indeks = 1.1f * Mathf.Exp(-t / 0.2f) + 0.15f;
                float x = Mathf.Sin(w + indeks * Mathf.Sin(w));
                float zarf = Mathf.Min(1, t / 0.004f) * Mathf.Exp(-t / 0.9f) * Birak(t, sure, 0.35f);
                b[s0 + i] += x * zarf * guc;
            }
        }

        /// <summary>Vibrafon: sinüs ve dört kat kısmi ses, yavaş tremolo.</summary>
        static void Vibrafon(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.6f) * SR);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = Mathf.Sin(2 * Mathf.PI * f * t) + 0.25f * Mathf.Sin(2 * Mathf.PI * f * 4 * t) * Mathf.Exp(-t / 0.12f);
                float trem = 1 + 0.18f * Mathf.Sin(2 * Mathf.PI * 5.5f * t);
                float zarf = Mathf.Min(1, t / 0.003f) * Mathf.Exp(-t / 1.5f) * Birak(t, sure, 0.6f);
                b[s0 + i] += x * trem * zarf * guc;
            }
        }

        /// <summary>Çan: uyumsuz kısmi seslerle uzun sönüş (karanlıkta yankılanan çan).</summary>
        static void Can(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 1.2f) * SR);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = Mathf.Sin(2 * Mathf.PI * f * t) + 0.35f * Mathf.Sin(2 * Mathf.PI * f * 2.76f * t) * Mathf.Exp(-t / 0.4f)
                        + 0.2f * Mathf.Sin(2 * Mathf.PI * f * 5.4f * t) * Mathf.Exp(-t / 0.15f);
                float zarf = Mathf.Min(1, t / 0.002f) * Mathf.Exp(-t / 2.2f) * Birak(t, sure, 1.2f);
                b[s0 + i] += x * zarf * guc;
            }
        }

        /// <summary>Kare dalga (çip sesi): filtreli, istenirse gecikmeli vibrato.</summary>
        static void Kare(float[] b, float bas, float sure, float f, float guc, float kesim, bool vibrato)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.05f) * SR);
            double faz = 0;
            var lp = new MusicSynth.LowPass(kesim);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float vib = vibrato ? 1 + 0.006f * Mathf.Sin(2 * Mathf.PI * 5.5f * t) * Mathf.Clamp01((t - 0.15f) / 0.2f) : 1;
                faz += f * vib / SR;
                float x = (faz - Math.Floor(faz)) < 0.5 ? 1f : -1f;
                float zarf = Mathf.Min(1, t / 0.005f) * (1 - 0.3f * Mathf.Clamp01(t / Mathf.Max(0.05f, sure))) * Birak(t, sure, 0.05f);
                b[s0 + i] += lp.Isle(x * 0.5f) * zarf * guc;
            }
        }

        /// <summary>Testere: kısa ve kesik (yaylı ostinato, synth bas); filtre vuruşta açılıp kapanır.</summary>
        static void Testere(float[] b, float bas, float sure, float f, float guc, float kesim)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.04f) * SR);
            double f1 = 0, f2 = 0;
            var lp = new MusicSynth.LowPass(kesim);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                f1 += f * 1.003 / SR; f2 += f * 0.997 / SR;
                if (i % 16 == 0) lp.Ayarla(kesim * (1 + 1.5f * Mathf.Exp(-t / 0.05f)));
                float x = (Testere01(f1) + Testere01(f2)) * 0.5f;
                float zarf = Mathf.Min(1, t / 0.004f) * Birak(t, sure, 0.04f);
                b[s0 + i] += lp.Isle(x) * zarf * guc;
            }
        }

        /// <summary>Telli (Karplus-Strong): kontrbas, naylon gitar.</summary>
        static void Tel(float[] b, float bas, float sure, float f, float guc, float parlak, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.12f) * SR);
            int p = Math.Max(2, (int)(SR / f));
            var hat = new float[p];
            float onceki = 0;
            for (int i = 0; i < p; i++)
            {
                float x = (float)rnd.NextDouble() * 2 - 1;
                onceki = onceki + (x - onceki) * parlak;   // parlaklık: başlangıç gürültüsü süzülür
                hat[i] = onceki;
            }
            int k = 0;
            float sonum = f < 120 ? 0.998f : 0.996f;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                int k2 = (k + 1) % p;
                float y = hat[k];
                hat[k] = (hat[k] + hat[k2]) * 0.5f * sonum;
                k = k2;
                b[s0 + i] += y * Birak(t, sure, 0.12f) * guc * Mathf.Min(1, t / 0.002f);
            }
        }

        /// <summary>Flüt: sinüs, hafif ikinci kısmi, nefes ve gecikmeli vibrato.</summary>
        static void Flut(float[] b, float bas, float sure, float f, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.1f) * SR);
            double faz = 0;
            var nefes = new MusicSynth.BandPass(Mathf.Min(f * 2, SR * 0.4f), 2f);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += f * (1 + 0.005f * Mathf.Sin(2 * Mathf.PI * 5 * t) * Mathf.Clamp01((t - 0.2f) / 0.3f)) / SR;
                float w = (float)(2 * Math.PI * (faz - Math.Floor(faz)));
                float x = Mathf.Sin(w) + 0.12f * Mathf.Sin(2 * w) + nefes.Isle((float)rnd.NextDouble() * 2 - 1) * 0.25f;
                float zarf = Mathf.Clamp01(t / 0.06f) * (0.85f + 0.15f * Mathf.Exp(-t / 0.1f)) * Birak(t, sure, 0.1f);
                b[s0 + i] += x * zarf * guc;
            }
        }

        static void Sinus(float[] b, float bas, float sure, float f, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.4f) * SR);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                b[s0 + i] += Mathf.Sin(2 * Mathf.PI * f * t) * Mathf.Clamp01(t / 0.4f) * Birak(t, sure, 0.4f) * guc;
            }
        }

        /// <summary>Tiz yaylı tremolo: yarım ses aralıklı iki testere, titreyen ses (gerilim).</summary>
        static void Tremolo(float[] b, float bas, float sure, float f1, float f2, float guc)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.3f) * SR);
            double a1 = 0, a2 = 0;
            var lp = new MusicSynth.LowPass(4000);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                a1 += f1 / SR; a2 += f2 / SR;
                float x = (Testere01(a1) + Testere01(a2)) * 0.5f;
                float trem = 0.55f + 0.45f * Mathf.Sin(2 * Mathf.PI * 9 * t);
                b[s0 + i] += lp.Isle(x) * trem * Mathf.Clamp01(t / 0.3f) * Birak(t, sure, 0.3f) * guc;
            }
        }

        // ---- Vurmalılar ----
        static void Zilcik(float[] b, float bas, float guc, float uzun, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(uzun * 5 * SR);
            var bp = new MusicSynth.BandPass(7000, 1.2f);
            float onceki = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = (float)rnd.NextDouble() * 2 - 1;
                float y = bp.Isle(x - onceki); onceki = x;
                b[s0 + i] += y * Mathf.Exp(-t / uzun) * guc;
            }
        }

        static void Calkala(float[] b, float bas, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(0.09f * SR);
            var bp = new MusicSynth.BandPass(5200, 1.5f);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float zarf = Mathf.Min(1, t / 0.012f) * Mathf.Exp(-t / 0.03f);
                b[s0 + i] += bp.Isle((float)rnd.NextDouble() * 2 - 1) * zarf * guc;
            }
        }

        /// <summary>Kenar vuruşu (bossa klavesi).</summary>
        static void Tik(float[] b, float bas, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(0.06f * SR);
            var bp = new MusicSynth.BandPass(1700, 4);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                float x = bp.Isle((float)rnd.NextDouble() * 2 - 1) * 2 + Mathf.Sin(2 * Mathf.PI * 820 * t);
                b[s0 + i] += x * Mathf.Exp(-t / 0.012f) * guc;
            }
        }

        static void Tom(float[] b, float bas, float f, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(0.6f * SR);
            double faz = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += f * (1 + 0.6f * Mathf.Exp(-t / 0.05f)) / SR;
                float x = (float)Math.Sin(2 * Math.PI * faz) + ((float)rnd.NextDouble() * 2 - 1) * 0.3f * Mathf.Exp(-t / 0.015f);
                b[s0 + i] += x * Mathf.Exp(-t / 0.22f) * guc;
            }
        }

        /// <summary>Yükselen gürültü: süzgeci yukarı açılan, gittikçe güçlenen hışırtı (bölüm geçişinden önce).</summary>
        static void Yukselen(float[] b, float bas, float sure, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)(sure * SR);
            float alcak = 0, bant = 0;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float o = (float)i / n;
                float fc = Mathf.Lerp(250, 3200, o * o);
                float fk = 2 * Mathf.Sin(Mathf.PI * fc / SR);
                float x = (float)rnd.NextDouble() * 2 - 1;
                alcak += fk * bant;
                float yuksek = x - alcak - 0.5f * bant;
                bant += fk * yuksek;
                b[s0 + i] += bant * o * o * guc * Birak(o, 0.97f, 0.03f);
            }
        }

        /// <summary>Elektrik vızıltısı: 50 Hz'lik kırpılmış uğultu ve çıtırtılar (Kesintron'un alarmı).</summary>
        static void Vizilti(float[] b, float bas, float sure, float guc, System.Random rnd)
        {
            int s0 = (int)(bas * SR), n = (int)((sure + 0.05f) * SR);
            double faz = 0;
            var lp = new MusicSynth.LowPass(2600);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = (float)i / SR;
                faz += 50.0 / SR;
                float x = (float)Math.Tanh(3 * (Testere01(faz) + 0.5f * Testere01(faz * 2)));
                if (rnd.NextDouble() < 0.002) x += ((float)rnd.NextDouble() * 2 - 1) * 3;
                float titrek = Mathf.Sin(2 * Mathf.PI * 7 * t) > -0.6f ? 1 : 0.2f;
                b[s0 + i] += lp.Isle(x) * titrek * Mathf.Min(1, t / 0.01f) * Birak(t, sure, 0.05f) * guc;
            }
        }
    }
}
