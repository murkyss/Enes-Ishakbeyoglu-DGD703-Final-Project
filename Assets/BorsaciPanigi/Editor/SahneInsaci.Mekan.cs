using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// Şirketlerin mekanları: aynı oda iskeleti (borsa ekranı, masalar, terminal, sunucu odası) üstüne
    /// her şirkete kendi dekoru. Her mekan sahnede kapalı bir grup; oyun bölüm seçilince açar ve odayı boyar.
    /// Koordinatlar HTML sürümündeki gibi (V ile çevrilir).
    /// </summary>
    public static partial class SahneInsaci
    {
        /// <summary>Mekanları kurar; oyun nesnesine modem/şebeke ışıklarını ve devriye müfettişini bağlar.</summary>
        static MekanKaydi[] MekanlariKur(Transform K, Oyun oyun, GameObject poster, GameObject bitki, GameObject izgara, List<EkranKaydi> ekranlar)
        {
            var kok = Grup("Mekanlar", K, Vector3.zero);
            var liste = new List<MekanKaydi>
            {
                Garaj(kok, oyun, poster, bitki, izgara),
                KontrolOdasi(kok, oyun, poster, bitki),
                Havalimani(kok, oyun, poster, ekranlar),
            };
            foreach (var m in liste) m.kok.SetActive(false);
            return liste.ToArray();
        }

        // ================= Patiköy.com: 2000, garaj girişimi =================
        static MekanKaydi Garaj(Transform kok, Oyun oyun, GameObject poster, GameObject bitki, GameObject izgara)
        {
            var g = Grup("Mekan_Garaj", kok, Vector3.zero);

            // Kuzey duvarda garaj kepengi (borsa ekranının solunda)
            var kepenk = Grup("GarajKepengi", g, V(-4.9f, 0, -4.97f));
            var kepenkMat = M("Kepenk", 0.62f, 0.62f, 0.6f);
            Kutu("Arka", kepenk, -4.9f, 0, -4.99f, 2.9f, 2.5f, 0.02f, Koyu);
            for (int i = 0; i < 10; i++) Kutu("Lamel_" + (i + 1), kepenk, -4.9f, 0.02f + i * 0.25f, -4.96f, 2.8f, 0.21f, 0.05f, kepenkMat);
            Kutu("Ray_Sol", kepenk, -6.35f, 0, -4.95f, 0.08f, 2.55f, 0.08f, Metal);
            Kutu("Ray_Sag", kepenk, -3.45f, 0, -4.95f, 0.08f, 2.55f, 0.08f, Metal);
            Kutu("Kulp", kepenk, -4.9f, 0.3f, -4.92f, 0.4f, 0.05f, 0.05f, Koyu);

            // Briket duvar derzleri (batı ve güney duvarı) ve betonda yağ lekeleri
            var derz = M("Derz", 0.3f, 0.3f, 0.29f);
            for (int i = 1; i < 7; i++)
            {
                Kutu("Derz_Bati", g, -6.985f, i * 0.42f, 0, 0.02f, 0.025f, 10f, derz);
                Kutu("Derz_Guney", g, 3.9f, i * 0.42f, 4.985f, 14.4f, 0.025f, 0.02f, derz);
            }
            var leke = M("YagLekesi", 0.12f, 0.12f, 0.11f);
            foreach (var (x, z, s) in new[] { (-2.7f, 3.6f, 1.1f), (1.6f, 0.6f, 0.8f), (-5.6f, -3.2f, 1.3f) })
                Kutu("YagLekesi", g, x, 0.002f, z, s, 0.004f, s * 0.7f, leke);

            // Açık tavan kirişleri (asma tavan ızgarası yok)
            var kirisMat = M("Kiris", 0.3f, 0.22f, 0.15f);
            for (int i = 0; i < 7; i++) Kutu("Kiris_" + (i + 1), g, -6f + i * 2f, 2.82f, 0, 0.18f, 0.18f, 10f, kirisMat);

            // Dev maskot: Çorap Köpek (batı duvarında, TV ile posterin arası)
            var maskot = Grup("CorapKopek", g, V(-6.35f, 0, 0.3f));
            var corap = M("Corap", 0.92f, 0.9f, 0.85f);
            var serit = M("CorapSeridi", 0.8f, 0.15f, 0.15f);
            Kutu("Taban", maskot, -6.3f, 0, 0.3f, 0.6f, 0.15f, 0.55f, Koyu, true);
            Kutu("Govde", maskot, -6.35f, 0.15f, 0.3f, 0.48f, 1.3f, 0.45f, corap, true);
            Kutu("Serit_1", maskot, -6.35f, 0.85f, 0.3f, 0.5f, 0.08f, 0.47f, serit);
            Kutu("Serit_2", maskot, -6.35f, 1.05f, 0.3f, 0.5f, 0.08f, 0.47f, serit);
            Kutu("Kafa", maskot, -6.25f, 1.45f, 0.3f, 0.62f, 0.42f, 0.55f, corap);
            Kutu("Agiz", maskot, -5.95f, 1.5f, 0.3f, 0.04f, 0.06f, 0.4f, serit);
            Kutu("Goz_Sol", maskot, -5.95f, 1.7f, 0.15f, 0.04f, 0.09f, 0.09f, M("Siyah", 0.02f, 0.02f, 0.02f));
            Kutu("Goz_Sag", maskot, -5.95f, 1.7f, 0.45f, 0.04f, 0.09f, 0.09f, M("Siyah", 0.02f, 0.02f, 0.02f));
            Kutu("Kulak_Sol", maskot, -6.3f, 1.35f, 0.0f, 0.3f, 0.45f, 0.06f, corap);
            Kutu("Kulak_Sag", maskot, -6.3f, 1.35f, 0.6f, 0.3f, 0.45f, 0.06f, corap);

            // Armut koltuklar
            foreach (var (x, z, r) in new[] { (4.0f, 0.4f, M("ArmutMor", 0.45f, 0.2f, 0.55f)), (5.2f, 1.0f, M("ArmutTuruncu", 0.85f, 0.45f, 0.12f)), (3.6f, 1.7f, M("ArmutYesil", 0.3f, 0.6f, 0.25f)) })
            {
                var a = Grup("ArmutKoltuk", g, V(x, 0, z));
                Kutu("Alt", a, x, 0, z, 0.85f, 0.3f, 0.85f, r, true);
                Kutu("Ust", a, x, 0.3f, z, 0.65f, 0.15f, 0.65f, r);
                Kutu("Sirt", a, x, 0.3f, z - 0.3f, 0.7f, 0.4f, 0.22f, r);
            }

            // Güney duvarda beyaz tahta: "halka arz" grafiği (yükselen basamaklar)
            var tahta = Grup("BeyazTahta", g, V(2.8f, 1.0f, 4.97f));
            Kutu("Cerceve", tahta, 2.8f, 0.95f, 4.97f, 2.3f, 1.15f, 0.04f, Metal);
            Kutu("Yuzey", tahta, 2.8f, 1.0f, 4.94f, 2.2f, 1.05f, 0.02f, M("Tahta", 0.95f, 0.95f, 0.93f));
            var kalem = M("TahtaKalemi", 0.85f, 0.15f, 0.12f);
            for (int i = 0; i < 6; i++) Kutu("Grafik_" + (i + 1), tahta, 1.95f + i * 0.33f, 1.2f + i * 0.13f, 4.925f, 0.33f, 0.035f, 0.01f, kalem);
            Kutu("Ok", tahta, 3.85f, 1.86f, 4.925f, 0.06f, 0.14f, 0.01f, kalem);

            // Mama kolileri ve masada pizza kutuları
            var koli = M("Koli", 0.62f, 0.45f, 0.26f);
            var pati = M("Pati", 0.35f, 0.2f, 0.1f);
            foreach (var (x, y, z) in new[] { (5.7f, 0f, 3.6f), (6.25f, 0f, 3.6f), (5.95f, 0.5f, 3.6f), (5.7f, 0f, 3.05f) })
            {
                Kutu("Koli", g, x, y, z, 0.5f, 0.5f, 0.5f, koli, true);
                Kutu("Pati", g, x, y + 0.2f, z - 0.255f, 0.14f, 0.14f, 0.01f, pati);
            }
            for (int i = 0; i < 3; i++) Kutu("PizzaKutusu", g, -1.75f, 0.76f + i * 0.045f, -0.85f, 0.38f, 0.04f, 0.38f, M("Pizza", 0.85f, 0.75f, 0.55f));

            // Çevirmeli modem: terminalin yanındaki sehpada; ışıkları kopunca kırmızı yanıp söner
            var modem = Grup("Modem", g, V(2.75f, 0, -4.55f));
            Kutu("Sehpa", modem, 2.75f, 0.68f, -4.55f, 0.5f, 0.04f, 0.45f, MasaM);
            foreach (var (dx, dz) in new[] { (-0.22f, -0.19f), (0.22f, -0.19f), (-0.22f, 0.19f), (0.22f, 0.19f) })
                Kutu("Ayak", modem, 2.75f + dx, 0, -4.55f + dz, 0.04f, 0.68f, 0.04f, Metal);
            Carp("SehpaCarpisma", modem, 2.5f, 0, -4.78f, 3.0f, 0.72f, -4.32f);
            Kutu("Kutu", modem, 2.75f, 0.72f, -4.58f, 0.34f, 0.07f, 0.24f, Bej);
            Kutu("Kablo", modem, 2.75f, 0.73f, -4.85f, 0.02f, 0.02f, 0.3f, Koyu);
            var ledMat = M("ModemLed", 0.3f, 1, 0.35f, 1);
            var ledler = new List<Renderer>();
            for (int i = 0; i < 4; i++)
                ledler.Add(KupM("Led_" + (i + 1), modem, 2.62f + i * 0.08f, 0.755f, -4.455f, 0.03f, 0.02f, 0.01f, ledMat, false, false).GetComponent<Renderer>());
            Etkilesim(SabitTur.Modem, -1, modem, 2.5f, 0.6f, -4.8f, 3.0f, 1.0f, -4.3f);
            oyun.modemLedleri = ledler.ToArray();

            return new MekanKaydi
            {
                tur = MekanTur.Garaj, kok = g.gameObject, gizle = new[] { poster, bitki, izgara },
                duvar = C(0.5f, 0.52f, 0.54f), zemin = new Color(1.8f, 1.6f, 1.75f), tavan = C(0.36f, 0.33f, 0.3f),
                isik = new Color(1.0f, 0.78f, 0.48f), ortam = new Color(0.2f, 0.16f, 0.12f), sis = new Color(0.05f, 0.04f, 0.035f),
            };
        }

        // ================= Kesintron Enerji: 2001, kontrol odası =================
        static MekanKaydi KontrolOdasi(Transform kok, Oyun oyun, GameObject poster, GameObject bitki)
        {
            var g = Grup("Mekan_KontrolOdasi", kok, Vector3.zero);

            // Batı duvarında dev şebeke haritası: hatlar ve düğümler (kesinti yaklaşınca kehribar yanar)
            var harita = Grup("SebekeHaritasi", g, V(-6.95f, 1.1f, 1.7f));
            Kutu("Cerceve", harita, -6.96f, 1.05f, 1.7f, 0.06f, 1.7f, 3.5f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            Kutu("Zemin", harita, -6.93f, 1.12f, 1.7f, 0.02f, 1.56f, 3.36f, M("HaritaZemin", 0.04f, 0.07f, 0.13f, 0.3f));
            var hat = M("SebekeHatti", 0.15f, 0.45f, 0.6f, 0.8f);
            float[] ys = { 1.45f, 1.9f, 2.35f }, zs = { 0.35f, 1.0f, 1.7f, 2.4f, 3.05f };
            foreach (float y in ys) Kutu("Hat", harita, -6.915f, y - 0.01f, 1.7f, 0.01f, 0.02f, 2.8f, hat);
            foreach (float z in zs) Kutu("Hat", harita, -6.915f, ys[0], z, 0.01f, ys[2] - ys[0], 0.02f, hat);
            var dugumMat = M("SebekeDugumu", 0.25f, 0.95f, 0.45f, 1);
            var dugumler = new List<Renderer>();
            foreach (float y in ys) foreach (float z in zs)
                dugumler.Add(KupM("Dugum", harita, -6.9f, y, z, 0.03f, 0.1f, 0.1f, dugumMat, false, false).GetComponent<Renderer>());
            Kutu("Simsek", harita, -6.92f, 2.55f, 0.35f, 0.02f, 0.25f, 0.12f, M("KesintronSari", 0.95f, 0.75f, 0.1f, 0.6f));
            oyun.sebekeLedleri = dugumler.ToArray();

            // Güney duvarında kontrol konsolları (renkli düğme sıraları)
            var konsolMat = M("Konsol", 0.22f, 0.25f, 0.29f);
            var dugmeler = new[] { M("DugmeKirmizi", 0.9f, 0.15f, 0.1f, 0.8f), M("DugmeYesil", 0.2f, 0.9f, 0.3f, 0.8f), M("DugmeSari", 0.95f, 0.7f, 0.1f, 0.8f) };
            foreach (float cx in new[] { 0.9f, 2.5f })
            {
                var k = Grup("Konsol", g, V(cx, 0, 4.6f));
                Kutu("Govde", k, cx, 0, 4.62f, 1.4f, 0.85f, 0.7f, konsolMat, true);
                Kutu("Ust", k, cx, 0.85f, 4.86f, 1.4f, 0.38f, 0.22f, konsolMat);
                for (int sira = 0; sira < 2; sira++)
                    for (int i = 0; i < 8; i++)
                        Kutu("Dugme", k, cx - 0.56f + i * 0.16f, 0.85f, 4.38f + sira * 0.14f, 0.07f, 0.025f, 0.07f, dugmeler[(i + sira * 2) % 3]);
            }

            // Tavanda kablo kanalları, bölmede yüksek gerilim şeritleri, öğütülmüş belge torbaları
            foreach (float z in new[] { -2f, 2f }) Kutu("KabloKanali", g, 0, 2.84f, z, 12f, 0.1f, 0.3f, Metal);
            var sari = M("UyariSari", 0.9f, 0.7f, 0.1f);
            for (int i = 0; i < 9; i++)
            {
                if (i == 4) continue; // kapı boşluğu
                Kutu("UyariSeridi", g, 6.92f, 0.6f, -4.5f + i * 1.12f, 0.02f, 0.2f, 0.5f, i % 2 == 0 ? sari : Koyu);
            }
            Kutu("YuksekGerilim", g, 6.91f, 2.35f, 0, 0.02f, 0.3f, 0.4f, sari);
            Kutu("YuksekGerilimIsareti", g, 6.9f, 2.42f, 0, 0.02f, 0.14f, 0.08f, Koyu);
            var torba = M("CopTorbasi", 0.2f, 0.22f, 0.24f);
            Kutu("Torba", g, 5.55f, 0, -3.75f, 0.5f, 0.6f, 0.45f, torba, true);
            Kutu("Torba", g, 5.0f, 0, -3.9f, 0.45f, 0.5f, 0.45f, torba, true);

            return new MekanKaydi
            {
                tur = MekanTur.KontrolOdasi, kok = g.gameObject, gizle = new[] { poster, bitki },
                duvar = C(0.24f, 0.28f, 0.33f), zemin = new Color(0.75f, 0.85f, 1.1f), tavan = C(0.28f, 0.3f, 0.34f),
                isik = new Color(0.62f, 0.78f, 1.0f), ortam = new Color(0.1f, 0.12f, 0.16f), sis = new Color(0.02f, 0.03f, 0.05f),
            };
        }

        // ================= Firar Havayolları: 2001, havalimanı salonu =================
        static MekanKaydi Havalimani(Transform kok, Oyun oyun, GameObject poster, List<EkranKaydi> ekranlar)
        {
            var g = Grup("Mekan_Havalimani", kok, Vector3.zero);

            // Batı duvarında kalkış panosu (CEO'nun uçağı mesai bitince kalkar)
            var pano = Grup("KalkisPanosu", g, V(-6.9f, 2.0f, 1.6f));
            Kutu("Cerceve", pano, -6.95f, 1.12f, 1.6f, 0.08f, 1.66f, 3.2f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            Ekran("pano", pano, -6.9f, 1.95f, 1.6f, Vector3.right, 3.0f, 1.5f, Varlik.RT("pano", 256, 128), ekranlar);

            // Güney duvarında pist manzaralı cam: gökyüzü paneli, kayıtlar, uçak silueti
            var cam = Grup("PistCami", g, V(3.3f, 1.0f, 4.97f));
            Kutu("Gokyuzu", cam, 3.3f, 1.0f, 4.975f, 6.4f, 1.5f, 0.02f, M("Gokyuzu", 0.45f, 0.62f, 0.85f, 0.9f));
            Kutu("Pist", cam, 3.3f, 1.0f, 4.965f, 6.4f, 0.22f, 0.01f, M("Pist", 0.25f, 0.27f, 0.3f, 0.5f));
            for (int i = 0; i <= 6; i++) Kutu("Kayit", cam, 0.1f + i * 1.067f, 1.0f, 4.95f, 0.07f, 1.5f, 0.04f, Metal);
            Kutu("Pervaz", cam, 3.3f, 0.95f, 4.93f, 6.5f, 0.06f, 0.12f, Metal);
            var ucak = M("Ucak", 0.95f, 0.95f, 0.97f, 0.9f);
            Kutu("Govde", cam, 2.0f, 1.45f, 4.96f, 2.2f, 0.22f, 0.01f, ucak);
            Kutu("Kanat", cam, 1.9f, 1.4f, 4.958f, 0.5f, 0.08f, 0.01f, ucak);
            Kutu("Kuyruk", cam, 1.0f, 1.62f, 4.958f, 0.22f, 0.35f, 0.01f, ucak);

            // Bekleme koltukları: iki sıra, dörder kişilik
            var koltuk = M("Koltuk", 0.2f, 0.3f, 0.55f);
            foreach (float z in new[] { 1.2f, 2.5f })
            {
                var s = Grup("KoltukSirasi", g, V(3.7f, 0, z));
                Kutu("Kiris", s, 3.7f, 0.36f, z, 2.4f, 0.05f, 0.45f, Metal);
                Kutu("Ayak_1", s, 2.65f, 0, z, 0.06f, 0.36f, 0.4f, Metal);
                Kutu("Ayak_2", s, 4.75f, 0, z, 0.06f, 0.36f, 0.4f, Metal);
                for (int i = 0; i < 4; i++)
                {
                    float x = 2.8f + i * 0.6f;
                    Kutu("Oturak", s, x, 0.41f, z, 0.52f, 0.07f, 0.45f, koltuk);
                    Kutu("Sirtlik", s, x, 0.45f, z + 0.22f, 0.52f, 0.45f, 0.06f, koltuk);
                }
                Carp("KoltukCarpisma", s, 2.55f, 0, z - 0.25f, 4.85f, 0.9f, z + 0.28f);
            }
            Kutu("Bavul", g, 5.25f, 0, 1.3f, 0.42f, 0.6f, 0.25f, M("Bavul", 0.7f, 0.15f, 0.12f), true);
            Kutu("Bavul", g, 5.3f, 0, 2.7f, 0.3f, 0.45f, 0.2f, M("Bavul2", 0.12f, 0.15f, 0.3f), true);

            // Tavandan sarkan "KAPI 7" tabelası
            var tabela = Grup("KapiTabelasi", g, V(0.6f, 2.4f, 0.8f));
            Kutu("Cubuk_1", tabela, 0.2f, 2.62f, 0.8f, 0.02f, 0.38f, 0.02f, Metal);
            Kutu("Cubuk_2", tabela, 1.0f, 2.62f, 0.8f, 0.02f, 0.38f, 0.02f, Metal);
            Kutu("Tabela", tabela, 0.6f, 2.3f, 0.8f, 1.1f, 0.32f, 0.06f, M("TabelaSari", 0.95f, 0.78f, 0.1f, 0.6f));
            Kutu("Ok", tabela, 0.25f, 2.42f, 0.765f, 0.2f, 0.08f, 0.01f, Koyu);
            Kutu("Yedi", tabela, 0.95f, 2.38f, 0.765f, 0.08f, 0.16f, 0.01f, Koyu);

            // Devriye müfettişi: trençkot, şapka, elinde klasör; önü Unity +z (HTML -z)
            float mx = -4.0f, mz = 4.3f;
            var muf = Grup("DevriyeMufettisi", g, V(mx, 0, mz));
            var palto = M("Trenckot", 0.55f, 0.45f, 0.3f);
            var koyuGri = M("MufettisKoyu", 0.12f, 0.12f, 0.14f);
            Kutu("Bacak_Sol", muf, mx - 0.1f, 0, mz, 0.14f, 0.8f, 0.16f, koyuGri);
            Kutu("Bacak_Sag", muf, mx + 0.1f, 0, mz, 0.14f, 0.8f, 0.16f, koyuGri);
            Kutu("Palto", muf, mx, 0.7f, mz, 0.52f, 0.78f, 0.32f, palto);
            Kutu("Kol_Sol", muf, mx - 0.32f, 0.78f, mz, 0.12f, 0.66f, 0.14f, palto);
            Kutu("Kol_Sag", muf, mx + 0.32f, 0.78f, mz - 0.08f, 0.12f, 0.6f, 0.14f, palto);
            Kutu("Bas", muf, mx, 1.5f, mz, 0.24f, 0.26f, 0.24f, M("Ten", 0.85f, 0.68f, 0.52f));
            Kutu("SapkaKenari", muf, mx, 1.74f, mz, 0.42f, 0.03f, 0.42f, koyuGri);
            Kutu("Sapka", muf, mx, 1.77f, mz, 0.26f, 0.13f, 0.26f, koyuGri);
            Kutu("Klasor", muf, mx + 0.32f, 0.95f, mz - 0.2f, 0.06f, 0.3f, 0.24f, M("Klasor", 0.85f, 0.2f, 0.15f));
            oyun.devriyeMufettis = muf;

            // Devriye yolu: kapıdan girer, masaların arasından borsa ekranına, salonun doğusundan geri kapıya
            var yol = Grup("DevriyeYolu", g, Vector3.zero);
            var noktalar = new List<Transform>();
            foreach (var (x, z) in new[] { (-4.0f, 4.3f), (-2.7f, 0.5f), (-2.7f, -3.2f), (2.0f, -3.2f), (2.0f, 3.6f), (-4.0f, 4.3f) })
                noktalar.Add(Grup("Nokta_" + (noktalar.Count + 1), yol, V(x, 0, z)));
            oyun.devriyeYolu = noktalar.ToArray();

            return new MekanKaydi
            {
                tur = MekanTur.Havalimani, kok = g.gameObject, gizle = new[] { poster },
                duvar = C(0.8f, 0.82f, 0.85f), zemin = new Color(2.4f, 2.3f, 2.6f), tavan = C(0.86f, 0.87f, 0.89f),
                isik = new Color(1.0f, 0.98f, 0.92f), ortam = new Color(0.25f, 0.26f, 0.28f), sis = new Color(0.08f, 0.09f, 0.1f),
            };
        }
    }
}
