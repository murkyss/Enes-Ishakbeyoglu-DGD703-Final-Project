using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Ana sahnedeki şirket mekanları: aynı oda iskeleti üstüne her şirkete kendi dekoru (şimdilik garaj).
    /// Her mekan sahnede kapalı bir grup; oyun bölüm seçilince açar ve odayı boyar.
    /// Kontrol odası ve havalimanı Atlas planında (SceneBuilder.Atlas.cs).
    /// Koordinatlar HTML sürümündeki gibi (V ile çevrilir).
    /// </summary>
    public static partial class SceneBuilder
    {
        /// <summary>Mekanları kurar; oyun nesnesine modem/şebeke ışıklarını ve devriye müfettişini bağlar.</summary>
        static LocationEntry[] MekanlariKur(Transform K, Game oyun, GameObject poster, GameObject bitki, GameObject izgara)
        {
            var kok = Grup("Mekanlar", K, Vector3.zero);
            var liste = new List<LocationEntry> { Garaj(kok, oyun, poster, bitki, izgara) };
            foreach (var m in liste) m.kok.SetActive(false);
            return liste.ToArray();
        }

        // ================= Patiköy.com: 2000, garaj girişimi =================
        static LocationEntry Garaj(Transform kok, Game oyun, GameObject poster, GameObject bitki, GameObject izgara)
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
                Kutu("YagLekesi", g, x, 0.004f, z, s, 0.006f, s * 0.7f, leke);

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
            for (int i = 0; i < 6; i++) Kutu("Grafik_" + (i + 1), tahta, 1.95f + i * 0.33f, 1.2f + i * 0.13f, 4.915f, 0.33f, 0.035f, 0.01f, kalem);
            Kutu("Ok", tahta, 3.85f, 1.86f, 4.915f, 0.06f, 0.14f, 0.01f, kalem);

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
            Etkilesim(InteractableType.Modem, -1, modem, 2.5f, 0.6f, -4.8f, 3.0f, 1.0f, -4.3f);
            oyun.modemLedleri = ledler.ToArray();

            return new LocationEntry
            {
                tur = LocationType.Garaj, kok = g.gameObject, gizle = new[] { poster, bitki, izgara },
                duvar = C(0.5f, 0.52f, 0.54f), zemin = new Color(1.8f, 1.6f, 1.75f), tavan = C(0.36f, 0.33f, 0.3f),
                isik = new Color(1.0f, 0.78f, 0.48f), ortam = new Color(0.2f, 0.16f, 0.12f), sis = new Color(0.05f, 0.04f, 0.035f),
            };
        }
    }
}
