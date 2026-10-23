using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// 4. Sahne: ofis + sunucu odası. Tüm sayılar HTML sürümündeki koordinatlarla aynı.
    /// HTML sağ elli (kamera -Z'ye bakar), Unity sol elli: V(x, y, z) = (x, y, -z) dönüşümüyle oda birebir aynı görünür.
    /// </summary>
    public partial class Oyun
    {
        // ---- Konumlar (HTML koordinatı: x, z) ----
        static readonly Vector2[] MASALAR = { new Vector2(-4.2f, -1.0f), new Vector2(-1.2f, -1.0f), new Vector2(-4.2f, 2.0f), new Vector2(-1.2f, 2.0f) };
        static readonly int[] BILGISAYAR_MASALARI = { 0, 1, 2 };
        const int TELEFON_MASASI = 3;
        static readonly Vector2 TERMINAL = new Vector2(3.6f, -4.45f);
        static readonly Vector2 OGUTUCU = new Vector2(6.3f, -4.4f);
        static readonly Vector2 DOLAP = new Vector2(6.55f, -2.6f);
        static readonly Vector2 SEBIL = new Vector2(7.65f, 4.4f);
        static readonly float[] RAFLAR = { -3.6f, -2.4f, -1.2f, 0.0f };
        static readonly Vector3 SARTEL = new Vector3(9.0f, 1.45f, -4.9f);
        static readonly Vector3 TV = new Vector3(-6.62f, 2.25f, -2.0f);
        static readonly Vector2[] DOSYA_NOKTALARI = { new Vector2(-6.45f, -4.45f), new Vector2(-6.45f, 3.4f), new Vector2(4.9f, 4.5f), new Vector2(1.6f, -4.5f), new Vector2(6.4f, 1.6f), new Vector2(-2.6f, 4.5f) };
        static readonly Vector2 BASLANGIC = new Vector2(1.2f, 3.4f);

        static class R
        {
            public static readonly Color duvar = C(0.62f, 0.57f, 0.45f), supurgelik = C(0.3f, 0.27f, 0.22f), tavan = C(0.68f, 0.67f, 0.6f);
            public static readonly Color hali1 = C(0.28f, 0.31f, 0.27f), hali2 = C(0.25f, 0.28f, 0.24f), zemin1 = C(0.5f, 0.52f, 0.55f), zemin2 = C(0.44f, 0.46f, 0.49f);
            public static readonly Color masa = C(0.56f, 0.45f, 0.31f), bej = C(0.78f, 0.74f, 0.62f), bej2 = C(0.68f, 0.64f, 0.53f), koyu = C(0.16f, 0.16f, 0.18f);
            public static readonly Color metal = C(0.42f, 0.44f, 0.47f), ahsap = C(0.42f, 0.29f, 0.18f), sandalye = C(0.18f, 0.2f, 0.3f), kirmizi = C(0.75f, 0.1f, 0.08f);
        }
        static Color C(float r, float g, float b) => new Color(r, g, b, 1);

        /// <summary>HTML koordinatından Unity koordinatına.</summary>
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, -z);
        public static Vector3 V(Vector3 h) => new Vector3(h.x, h.y, -h.z);
        /// <summary>Unity konumunun HTML (x, z) karşılığı.</summary>
        static Vector2 Html2(Vector3 u) => new Vector2(u.x, -u.z);

        Geo g;
        Transform carpKok, sabitKok, ekranKok;
        readonly List<(Vector3 p, Vector3 s)> tavanIsiklari = new List<(Vector3, Vector3)>();
        readonly Dictionary<string, MeshRenderer> ekranRenderer = new Dictionary<string, MeshRenderer>();
        readonly List<Sabit> sabitler = new List<Sabit>();

        void KutuGeo(float cx, float cy, float cz, float sx, float sy, float sz, Color c, float emi = 0, float ton = 0.05f)
            => g.Kutu(V(cx, cy, cz), new Vector3(sx, sy, sz), c, emi, ton);

        /// <summary>Tabanı y0'da olan kutu (mobilya kurmak için).</summary>
        GameObject Kutu(float cx, float y0, float cz, float sx, float sy, float sz, Color c, bool carpsin = false, float emi = 0)
        {
            KutuGeo(cx, y0 + sy / 2, cz, sx, sy, sz, c, emi);
            return carpsin ? Carp(cx - sx / 2, y0, cz - sz / 2, cx + sx / 2, y0 + sy, cz + sz / 2) : null;
        }

        GameObject Carp(float x1, float y1, float z1, float x2, float y2, float z2)
        {
            var go = new GameObject("Carpisan");
            go.transform.SetParent(carpKok, false);
            go.transform.position = V((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2);
            go.AddComponent<BoxCollider>().size = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
            return go;
        }

        /// <summary>Dokulu dörtgen ekran. yon: ekranın baktığı yön (Unity koordinatı).</summary>
        void EkranEkle(string ad, float x, float y, float z, Vector3 yon, float w, float h)
        {
            var go = new GameObject("Ekran_" + ad);
            go.transform.SetParent(ekranKok, false);
            go.transform.SetPositionAndRotation(V(x, y, z), Quaternion.LookRotation(-yon));
            go.transform.localScale = new Vector3(w, h, 1);
            go.AddComponent<MeshFilter>().sharedMesh = Geo.Dortgen();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(matOpak) { name = "Ekran_" + ad };
            mr.sharedMaterial.SetFloat("_UseTex", 1);
            ekranRenderer[ad] = mr;
        }

        void EkranlariBagla()
        {
            foreach (var kv in ekranRenderer)
                if (Ekranlar.dokular.TryGetValue(kv.Key, out var rt)) kv.Value.sharedMaterial.SetTexture("_MainTex", rt);
        }

        void CamEkle(float x, float y, float z, float uz, float yuk)
        {
            var go = new GameObject("Cam");
            go.transform.SetParent(ekranKok, false);
            go.transform.SetPositionAndRotation(V(x, y, z), Quaternion.LookRotation(Vector3.right));
            go.transform.localScale = new Vector3(uz, yuk, 1);
            go.AddComponent<MeshFilter>().sharedMesh = Geo.Dortgen();
            go.AddComponent<MeshRenderer>().sharedMaterial = matCam;
        }

        void SahneKur()
        {
            g = new Geo();
            carpKok = new GameObject("Carpisanlar").transform; carpKok.SetParent(transform, false);
            sabitKok = new GameObject("Etkilesimler").transform; sabitKok.SetParent(transform, false);
            ekranKok = new GameObject("Ekranlar").transform; ekranKok.SetParent(transform, false);

            // --- Zemin karoları ---
            for (int x = -7; x < 7; x++) for (int z = -5; z < 5; z++)
                KutuGeo(x + 0.5f, -0.05f, z + 0.5f, 1, 0.1f, 1, ((x + z) & 1) != 0 ? R.hali1 : R.hali2, 0, 0.03f);
            for (int x = 7; x < 11; x++) for (int z = -5; z < 5; z++)
                KutuGeo(x + 0.5f, -0.05f, z + 0.5f, 1, 0.1f, 1, ((x + z) & 1) != 0 ? R.zemin1 : R.zemin2, 0, 0.02f);
            Carp(-8, -1, -6, 12, 0, 6);

            // --- Tavan + asma tavan ızgarası ---
            KutuGeo(2, 3.05f, 0, 18.4f, 0.1f, 10.4f, R.tavan, 0, 0);
            for (float x = -6; x <= 10; x += 1.2f) KutuGeo(x, 2.995f, 0, 0.04f, 0.02f, 10, C(0.5f, 0.5f, 0.46f), 0, 0);
            for (float z = -4.4f; z <= 4.4f; z += 1.2f) KutuGeo(2, 2.995f, z, 18, 0.02f, 0.04f, C(0.5f, 0.5f, 0.46f), 0, 0);
            Carp(-8, 3, -6, 12, 4, 6);

            // --- Duvarlar ---
            Kutu(2, 0, -5.1f, 18.4f, 3, 0.2f, R.duvar, true);               // kuzey
            Kutu(-5.9f, 0, 5.1f, 2.6f, 3, 0.2f, R.duvar, true);             // güney (kapının solu)
            Kutu(3.9f, 0, 5.1f, 14.6f, 3, 0.2f, R.duvar, true);             // güney (kapının sağı)
            Kutu(-4.0f, 2.2f, 5.1f, 1.2f, 0.8f, 0.2f, R.duvar);             // kapı üstü
            Kutu(-7.1f, 0, 0, 0.2f, 3, 10.4f, R.duvar, true);               // batı
            Kutu(11.1f, 0, 0, 0.2f, 3, 10.4f, C(0.55f, 0.57f, 0.6f), true); // doğu (sunucu odası)
            Kutu(0, 0, -4.98f, 14, 0.12f, 0.04f, R.supurgelik); Kutu(-6.98f, 0, 0, 0.04f, 0.12f, 10, R.supurgelik);
            Kutu(1.8f, 0, 4.98f, 10.4f, 0.12f, 0.04f, R.supurgelik); Kutu(-5.85f, 0, 4.98f, 2.3f, 0.12f, 0.04f, R.supurgelik);

            // --- Müfettiş kapısı (buzlu camlı, kapalı) ---
            Kutu(-4.0f, 0, 5.03f, 1.2f, 2.2f, 0.08f, R.ahsap, true);
            Kutu(-4.62f, 0, 4.98f, 0.08f, 2.24f, 0.12f, C(0.3f, 0.2f, 0.12f)); Kutu(-3.38f, 0, 4.98f, 0.08f, 2.24f, 0.12f, C(0.3f, 0.2f, 0.12f));
            Kutu(-4.0f, 2.2f, 4.98f, 1.32f, 0.08f, 0.12f, C(0.3f, 0.2f, 0.12f));
            Kutu(-3.6f, 1.0f, 4.95f, 0.06f, 0.06f, 0.1f, C(0.75f, 0.66f, 0.3f));          // kapı kolu
            Kutu(-4.0f, 2.42f, 4.96f, 0.5f, 0.16f, 0.06f, C(0.15f, 0.8f, 0.35f), false, 1); // ACİL ÇIKIŞ
            EkranEkle("kapi", -4.0f, 1.5f, 4.985f, Vector3.forward, 0.9f, 1.1f);

            // --- Cam bölme (ofis | sunucu odası), kapı boşluğu z ∈ [-0.6, 0.6] ---
            foreach (var (z1, z2) in new[] { (-5f, -0.6f), (0.6f, 5f) })
            {
                float zc = (z1 + z2) / 2, uz = z2 - z1;
                Kutu(7, 0, zc, 0.14f, 0.9f, uz, C(0.5f, 0.52f, 0.55f));
                Carp(6.93f, 0, z1, 7.07f, 3, z2);
                CamEkle(7, 1.9f, zc, uz, 2.0f);
            }
            foreach (float z in new[] { -5f, -2.8f, -0.6f, 0.6f, 2.8f, 5f }) Kutu(7, 0, z, 0.1f, 3, 0.08f, R.metal);
            Kutu(7, 2.9f, 0, 0.12f, 0.1f, 10, R.metal);
            Kutu(7, 2.2f, 0, 0.12f, 0.7f, 1.2f, C(0.5f, 0.52f, 0.55f));

            // --- Dev borsa ekranı ---
            Kutu(0, 0.55f, -4.95f, 5.5f, 2.4f, 0.1f, C(0.06f, 0.06f, 0.07f));
            EkranEkle("borsa", 0, 1.75f, -4.895f, Vector3.back, 5.2f, 2.2f);
            Kutu(0, 0.3f, -4.85f, 0.3f, 0.25f, 0.2f, R.koyu); // hoparlör

            // --- Masalar, sandalyeler, bilgisayarlar ---
            var rnd = new System.Random(11);
            for (int i = 0; i < MASALAR.Length; i++)
            {
                float cx = MASALAR[i].x, cz = MASALAR[i].y;
                Kutu(cx, 0.71f, cz, 1.6f, 0.05f, 0.8f, R.masa);
                foreach (var (dx, dz) in new[] { (-0.74f, -0.34f), (0.74f, -0.34f), (-0.74f, 0.34f), (0.74f, 0.34f) })
                    Kutu(cx + dx, 0, cz + dz, 0.05f, 0.71f, 0.05f, R.metal);
                Kutu(cx, 0.2f, cz - 0.37f, 1.5f, 0.5f, 0.03f, C(0.45f, 0.36f, 0.25f));
                Carp(cx - 0.8f, 0, cz - 0.4f, cx + 0.8f, 0.76f, cz + 0.4f);
                // sandalye
                Kutu(cx, 0.42f, cz + 0.78f, 0.5f, 0.08f, 0.48f, R.sandalye);
                Kutu(cx, 0.5f, cz + 1.02f, 0.5f, 0.6f, 0.06f, R.sandalye);
                Kutu(cx, 0.05f, cz + 0.78f, 0.06f, 0.37f, 0.06f, R.metal);
                Kutu(cx, 0, cz + 0.78f, 0.5f, 0.05f, 0.05f, R.metal); Kutu(cx, 0, cz + 0.78f, 0.05f, 0.05f, 0.5f, R.metal);
                Carp(cx - 0.27f, 0, cz + 0.52f, cx + 0.27f, 1.1f, cz + 1.06f);
                // kâğıt yığını
                Kutu(cx + 0.55f, 0.76f, cz + 0.05f, 0.22f, 0.04f + (float)rnd.NextDouble() * 0.06f, 0.3f, C(0.9f, 0.9f, 0.86f));
                if (System.Array.IndexOf(BILGISAYAR_MASALARI, i) >= 0)
                {
                    Kutu(cx, 0.76f, cz - 0.15f, 0.44f, 0.4f, 0.4f, R.bej);           // tüplü monitör
                    Kutu(cx, 0.8f, cz - 0.37f, 0.32f, 0.32f, 0.12f, R.bej2);
                    Kutu(cx, 0.76f, cz - 0.15f, 0.3f, 0.02f, 0.3f, R.bej2);
                    Kutu(cx - 0.55f, 0.76f, cz - 0.1f, 0.18f, 0.38f, 0.4f, R.bej2);  // kasa
                    EkranEkle("pc" + i, cx, 0.965f, cz + 0.052f, Vector3.back, 0.34f, 0.27f);
                }
            }
            // kırmızı telefon
            var tm = MASALAR[TELEFON_MASASI];
            Kutu(tm.x - 0.1f, 0.76f, tm.y + 0.05f, 0.26f, 0.07f, 0.2f, R.kirmizi);
            Kutu(tm.x - 0.1f, 0.83f, tm.y + 0.02f, 0.1f, 0.01f, 0.1f, C(0.9f, 0.85f, 0.8f));

            // --- Ana terminal (Hisse Geri Alım) ---
            float ex = TERMINAL.x, ez = TERMINAL.y;
            Kutu(ex, 0, ez, 0.9f, 1.0f, 0.5f, C(0.2f, 0.22f, 0.24f), true);
            Kutu(ex, 1.0f, ez - 0.05f, 0.52f, 0.42f, 0.36f, C(0.26f, 0.28f, 0.3f));
            Kutu(ex, 0.82f, ez + 0.255f, 0.16f, 0.08f, 0.04f, C(0.9f, 0.1f, 0.08f), false, 0.6f);
            Kutu(ex, 1.0f, ez + 0.2f, 0.6f, 0.03f, 0.18f, C(0.3f, 0.32f, 0.34f));
            EkranEkle("terminal", ex, 1.22f, ez + 0.131f, Vector3.back, 0.42f, 0.31f);

            // --- Kâğıt öğütücü + faks ---
            float ox = OGUTUCU.x, oz = OGUTUCU.y;
            Kutu(ox, 0, oz, 0.62f, 0.8f, 0.46f, C(0.2f, 0.21f, 0.23f));
            Carp(ox - 0.33f, 0, oz - 0.25f, ox + 0.33f, 0.92f, oz + 0.25f);
            Kutu(ox, 0.8f, oz, 0.66f, 0.12f, 0.5f, C(0.32f, 0.33f, 0.35f));
            Kutu(ox, 0.92f, oz, 0.5f, 0.012f, 0.06f, C(0.02f, 0.02f, 0.02f));
            Kutu(ox, 0.55f, oz + 0.235f, 0.4f, 0.12f, 0.02f, C(0.85f, 0.65f, 0.1f)); // uyarı bandı
            var agiz = new GameObject("OgutucuAgzi") { layer = 2 };
            agiz.transform.SetParent(sabitKok, false);
            agiz.transform.position = V(ox, 1.075f, oz);
            var ab = agiz.AddComponent<BoxCollider>(); ab.isTrigger = true; ab.size = new Vector3(0.66f, 0.35f, 0.5f);
            agiz.AddComponent<OgutucuAgzi>();
            Kutu(5.3f, 0, -4.6f, 0.6f, 0.75f, 0.5f, R.bej2, true);
            Kutu(5.3f, 0.75f, -4.62f, 0.46f, 0.15f, 0.36f, R.bej);
            Kutu(5.3f, 0.9f, -4.7f, 0.3f, 0.12f, 0.04f, C(0.95f, 0.95f, 0.9f));

            // --- Dosya dolabı (İngiliz anahtarı üstünde) ---
            Kutu(DOLAP.x, 0, DOLAP.y, 0.55f, 1.0f, 0.6f, C(0.48f, 0.5f, 0.46f), true);
            foreach (float y in new[] { 0.15f, 0.45f, 0.75f }) Kutu(DOLAP.x - 0.28f, y, DOLAP.y, 0.02f, 0.2f, 0.5f, C(0.4f, 0.42f, 0.38f));

            // --- Televizyon + poster + bitki + çöp kovası ---
            Kutu(-6.85f, TV.y - 0.32f, TV.z, 0.45f, 0.62f, 0.72f, C(0.12f, 0.12f, 0.13f));
            Kutu(-6.98f, TV.y - 0.4f, TV.z, 0.1f, 0.1f, 0.2f, R.metal);
            EkranEkle("tv", TV.x, TV.y, TV.z, Vector3.right, 0.56f, 0.42f);
            EkranEkle("poster", -6.985f, 1.65f, 1.6f, Vector3.right, 0.85f, 1.15f);
            Kutu(-6.4f, 0, 4.4f, 0.45f, 0.45f, 0.45f, C(0.5f, 0.3f, 0.2f), true);
            for (int i = 0; i < 6; i++)
                KutuGeo(-6.4f + (float)rnd.NextDouble() * 0.4f - 0.2f, 0.7f + i * 0.12f, 4.4f + (float)rnd.NextDouble() * 0.4f - 0.2f, 0.35f, 0.18f, 0.35f, C(0.2f, 0.42f + i * 0.03f, 0.18f));
            Kutu(5.75f, 0, -4.55f, 0.3f, 0.4f, 0.3f, C(0.25f, 0.27f, 0.3f), true);

            // --- Sunucu odası ---
            Kutu(SEBIL.x, 0, SEBIL.y, 0.42f, 1.0f, 0.42f, C(0.88f, 0.88f, 0.85f), true);
            Kutu(SEBIL.x, 0.62f, SEBIL.y + 0.22f, 0.06f, 0.05f, 0.05f, C(0.2f, 0.35f, 0.9f));
            Kutu(SEBIL.x + 0.1f, 0.62f, SEBIL.y + 0.22f, 0.06f, 0.05f, 0.05f, C(0.85f, 0.2f, 0.15f));
            for (int i = 0; i < RAFLAR.Length; i++)
            {
                float zc = RAFLAR[i];
                var raf = Kutu(10.4f, 0, zc, 1.0f, 2.05f, 0.7f, C(0.1f, 0.11f, 0.13f), true);
                raf.AddComponent<RafIsaret>().no = i;
                for (float y = 0.25f; y < 2.0f; y += 0.22f) Kutu(9.895f, y, zc, 0.01f, 0.12f, 0.6f, C(0.17f, 0.18f, 0.21f));
                RafSabiti(i, zc);
            }
            Kutu(10.4f, 2.05f, -1.8f, 0.4f, 0.08f, 4.4f, R.metal);          // kablo kanalı
            Kutu(9.0f, 0, 3.8f, 0.8f, 0.5f, 0.6f, C(0.2f, 0.2f, 0.22f), true); // UPS
            Kutu(SARTEL.x, SARTEL.y - 0.35f, SARTEL.z - 0.02f, 0.5f, 0.7f, 0.12f, C(0.55f, 0.58f, 0.55f));
            Kutu(SARTEL.x, SARTEL.y + 0.42f, SARTEL.z, 0.4f, 0.08f, 0.04f, C(0.9f, 0.75f, 0.1f));

            // --- Tavan lambaları (dinamik çizilir, elektrik kesilince söner) ---
            foreach (var (x, z) in new[] { (-4.5f, -2.5f), (-4.5f, 2.5f), (1.5f, -2.5f), (1.5f, 2.5f), (9.0f, -1.5f) })
                tavanIsiklari.Add((V(x, 2.97f, z), new Vector3(1.2f, 0.04f, 0.55f)));

            var statik = new GameObject("StatikSahne");
            statik.transform.SetParent(transform, false);
            statik.AddComponent<MeshFilter>().sharedMesh = g.MeshYap("Ofis");
            statik.AddComponent<MeshRenderer>().sharedMaterial = matOpak;
            g = null;

            SabitleriKur();
        }

        // ---------- Etkileşim noktaları ----------
        void SabitEkle(Sabit s, float x1, float y1, float z1, float x2, float y2, float z2, int rafNo = -1)
        {
            var go = new GameObject("Sabit_" + s.ad);
            go.transform.SetParent(sabitKok, false);
            go.transform.position = V((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2);
            var bc = go.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
            var h = go.AddComponent<SabitHedef>();
            h.sabit = s; h.rafNo = rafNo;
            sabitler.Add(s);
        }

        void SabitleriKur()
        {
            // Bilgisayarlar: klavyeyi yumruklayarak sahte haber bas
            for (int i = 0; i < BILGISAYAR_MASALARI.Length; i++)
            {
                int k = i;
                var m = MASALAR[BILGISAYAR_MASALARI[i]];
                SabitEkle(new Sabit
                {
                    ad = "Bilgisayar",
                    ipucu = () =>
                    {
                        var p = oyun.pc[k];
                        if (!oyun.elektrik) return "Bilgisayar kapalı (elektrik yok)";
                        if (p.bekle > 0) return $"Haber yayında · {Mathf.CeilToInt(p.bekle)} sn";
                        return $"{Hud.Tus("[E / Tık]")} Klavyeyi yumrukla: sahte haber ({p.yumruk}/{A.yumrukGereken})";
                    },
                    e = () => Yumrukla(k),
                    tik = () => Yumrukla(k),
                }, m.x - 0.32f, 0.72f, m.y - 0.4f, m.x + 0.32f, 1.2f, m.y + 0.32f);
            }
            // Kırmızı telefon
            var t = MASALAR[TELEFON_MASASI];
            SabitEkle(new Sabit
            {
                ad = "Telefon",
                ipucu = () => oyun.telefonCaliyor ? $"{Hud.Tus("[E]")} Telefonu aç ve yalan söyle!" : "Kırmızı telefon (alarmda yatırımcılar arar)",
                e = TelefonAc, tik = TelefonAc,
            }, t.x - 0.3f, 0.72f, t.y - 0.15f, t.x + 0.1f, 1.0f, t.y + 0.25f);
            // Ana terminal
            SabitEkle(new Sabit
            {
                ad = "Terminal",
                ipucu = () =>
                {
                    if (!oyun.elektrik) return "Terminal kapalı (elektrik yok)";
                    if (oyun.terminalBekle > 0) return $"Geri alım hazırlanıyor · {Mathf.CeilToInt(oyun.terminalBekle)} sn";
                    return $"{Hud.Tus("[E]")} HİSSE GERİ ALIM: çöküşü frenle";
                },
                e = GeriAlim, tik = GeriAlim,
            }, TERMINAL.x - 0.45f, 0, TERMINAL.y - 0.3f, TERMINAL.x + 0.45f, 1.45f, TERMINAL.y + 0.3f);
            // Öğütücü
            SabitEkle(new Sabit
            {
                ad = "Öğütücü",
                ipucu = () =>
                {
                    var e = oyun.elde;
                    if (oyun.sikisik) return e != null && e.tip == "anahtar" ? $"{Hud.Tus("[Tık]")} Vur! ({oyun.tamir}/{A.tamirVurus})" : "Öğütücü SIKIŞTI! İngiliz anahtarı lazım (dosya dolabının üstünde)";
                    if (!oyun.elektrik) return "Öğütücü çalışmıyor (elektrik yok)";
                    if (e != null && e.tip == "kutu") return $"{Hud.Tus("[E]")} Dosyayı öğütücüye at";
                    return "Kâğıt öğütücü (dosyaları buraya at)";
                },
                e = () => { if (oyun.elde != null && oyun.elde.tip == "kutu") OgutucuyeAt(oyun.elde); },
                tik = () =>
                {
                    if (oyun.elde != null && oyun.elde.tip == "anahtar") AnahtarVur();
                    else if (oyun.elde != null && oyun.elde.tip == "kutu") OgutucuyeAt(oyun.elde);
                },
            }, OGUTUCU.x - 0.35f, 0, OGUTUCU.y - 0.27f, OGUTUCU.x + 0.35f, 1.0f, OGUTUCU.y + 0.27f);
            // Şartel
            SabitEkle(new Sabit
            {
                ad = "Şartel",
                ipucu = () => oyun.elektrik ? "Sigorta kutusu (şartel yukarıda)" : $"{Hud.Tus("[E]")} Şarteli kaldır",
                e = () => { if (!oyun.elektrik) ElektrikVer(); },
                tik = () => { if (!oyun.elektrik) ElektrikVer(); },
            }, SARTEL.x - 0.3f, SARTEL.y - 0.4f, SARTEL.z - 0.2f, SARTEL.x + 0.3f, SARTEL.y + 0.4f, SARTEL.z + 0.1f);
            // Sebil
            SabitEkle(new Sabit
            {
                ad = "Sebil",
                ipucu = () => esyalar.Exists(e => e.tip == "damacana") ? "Su sebili" :
                    $"Yeni damacana geliyor · {Mathf.Max(0, Mathf.CeilToInt(oyun.damacanaSayac))} sn",
                e = () => { }, tik = () => { },
            }, SEBIL.x - 0.25f, 0, SEBIL.y - 0.25f, SEBIL.x + 0.25f, 1.0f, SEBIL.y + 0.25f);
        }

        void RafSabiti(int i, float zc)
        {
            Sabit s = null;
            s = new Sabit
            {
                ad = "Sunucu",
                ipucu = () =>
                {
                    if (oyun.elde != null && oyun.elde.tip == "damacana") return $"{Hud.Tus("[E]")} Damacanayı sunucuya boşalt (ya da fırlat!)";
                    if (oyun.raflar[i].bekle > 0) return "Sunucu kabini";
                    return $"{Hud.Tus("[E]")} Kabini tekmele (küçük sabotaj)";
                },
                e = () =>
                {
                    if (oyun.elde != null && oyun.elde.tip == "damacana") { DamacanaPatlat(oyun.elde, i); return; }
                    var r = oyun.raflar[i];
                    if (r.bekle > 0) return;
                    r.bekle = 2.5f;
                    Ses.Tekme();
                    Sabotaj(A.etkiTekme, "SUNUCU TEKMELENDİ");
                },
            };
            s.tik = () => s.e();
            SabitEkle(s, 9.88f, 0, zc - 0.36f, 10.9f, 2.05f, zc + 0.36f, i);
        }
    }
}
