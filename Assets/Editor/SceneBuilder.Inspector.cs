using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// İçeri giren müfettiş: model (trençkot, şapka, klasör, fener) ve gezinme ağı.
    /// Ağ, masaların arasındaki koridorları ve oda kapılarını bağlayan noktalardan oluşur; 0 numaralı nokta kapıdır.
    /// Oyun bu ağda rastgele rota çizer ya da oyuncuya giden en kısa yolu bulur (Game.Location.cs).
    /// </summary>
    public static partial class SceneBuilder
    {
        /// <param name="noktalar">Unity koordinatıyla (x, z); ilki kapı</param>
        static void MufettisKur(Transform K, Game oyun, Vector2[] noktalar, (int a, int b)[] kenarlar)
        {
            var kok = Grup("Mufettis", K, Vector3.zero);
            float mx = noktalar[0].x, mz = noktalar[0].y;
            // Model önü +z (yürüdüğü yöne döner). AK plan/Unity koordinatı alır.
            var muf = AG("DevriyeMufettisi", kok, mx, 0, mz);
            var palto = M("Trenckot", 0.55f, 0.45f, 0.3f);
            var koyuGri = M("MufettisKoyu", 0.12f, 0.12f, 0.14f);
            AK("Bacak_Sol", muf, mx - 0.1f, 0, mz, 0.14f, 0.8f, 0.16f, koyuGri);
            AK("Bacak_Sag", muf, mx + 0.1f, 0, mz, 0.14f, 0.8f, 0.16f, koyuGri);
            AK("Palto", muf, mx, 0.7f, mz, 0.52f, 0.78f, 0.32f, palto);
            AK("Kol_Sol", muf, mx - 0.32f, 0.78f, mz, 0.12f, 0.66f, 0.14f, palto);
            AK("Kol_Sag", muf, mx + 0.32f, 0.78f, mz + 0.08f, 0.12f, 0.6f, 0.14f, palto);
            AK("Bas", muf, mx, 1.5f, mz, 0.24f, 0.26f, 0.24f, M("Ten", 0.85f, 0.68f, 0.52f));
            // Yüz: oyuncu nereye baktığını görebilsin (gözler, kalın bıyık)
            AK("Goz_Sol", muf, mx - 0.055f, 1.63f, mz + 0.125f, 0.04f, 0.04f, 0.015f, M("Siyah", 0.02f, 0.02f, 0.02f));
            AK("Goz_Sag", muf, mx + 0.055f, 1.63f, mz + 0.125f, 0.04f, 0.04f, 0.015f, M("Siyah", 0.02f, 0.02f, 0.02f));
            AK("Biyik", muf, mx, 1.55f, mz + 0.125f, 0.14f, 0.035f, 0.015f, koyuGri);
            AK("SapkaKenari", muf, mx, 1.74f, mz, 0.42f, 0.03f, 0.42f, koyuGri);
            AK("Sapka", muf, mx, 1.77f, mz, 0.26f, 0.13f, 0.26f, koyuGri);
            AK("Klasor", muf, mx - 0.32f, 0.85f, mz + 0.18f, 0.06f, 0.3f, 0.24f, M("Klasor", 0.85f, 0.2f, 0.15f));
            var fener = AG("Fener", muf, mx + 0.32f, 0.95f, mz + 0.2f);
            AK("Govde", fener, mx + 0.32f, 0.92f, mz + 0.22f, 0.07f, 0.07f, 0.2f, Koyu);
            AK("Cam", fener, mx + 0.32f, 0.92f, mz + 0.325f, 0.08f, 0.08f, 0.01f, M("FenerCami", 1f, 0.95f, 0.7f, 1));
            oyun.devriyeMufettis = muf;
            oyun.mufettisFeneri = fener.gameObject;
            muf.gameObject.SetActive(false);

            var ag = Grup("GezinmeAgi", kok, Vector3.zero);
            oyun.devriyeDugum = noktalar.Select((p, i) => AG(i == 0 ? "Kapi" : "Nokta_" + i, ag, p.x, 0, p.y)).ToArray();
            oyun.devriyeKenar = kenarlar.Select(k => new Vector2Int(k.a, k.b)).ToArray();
        }

        // Eski ofis (HTML koordinatı: Unity z = -z). Masa sıraları arasındaki koridorlar, doğuda dolap/öğütücü önü, sunucu odası.
        static void MufettisKurOfis(Transform K, Game oyun)
        {
            var html = new[]
            {
                (-4.0f, 4.3f),  // 0 kapı
                (-2.7f, 3.6f), (-2.7f, 0.5f), (-2.7f, -3.2f), (2.0f, -3.2f), (2.0f, 0.5f), (2.0f, 3.6f), // 1-6 orta koridorlar
                (5.0f, -1.6f), (5.0f, -3.2f),  // 7-8 doğu (terminal, öğütücü önü)
                (7.0f, 0.0f), (8.4f, 0.8f),     // 9-10 sunucu kapısı, sunucu odası
                (-5.5f, 0.5f), (-5.5f, -3.2f),  // 11-12 batı koridoru
            };
            MufettisKur(K, oyun, html.Select(p => new Vector2(p.Item1, -p.Item2)).ToArray(), new[]
            {
                (0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 1), (2, 5), (5, 7), (7, 8), (8, 4), (7, 9), (9, 10), (2, 11), (11, 12), (12, 3),
            });
        }

        // Cuma 17:57 planı (Unity koordinatı). Açık ofisin koridorları + CEO odası, çay ocağı, arşiv, sunucu odası kapıları.
        static void MufettisKurAtlas(Transform K, Game oyun)
        {
            MufettisKur(K, oyun, new[]
            {
                new Vector2(6.5f, 0.4f),                                                     // 0 kapı
                new Vector2(6.5f, 2.95f), new Vector2(3.95f, 2.95f), new Vector2(3.95f, 6.0f), // 1-3
                new Vector2(3.95f, 8.2f), new Vector2(6.5f, 8.2f), new Vector2(9.1f, 8.2f),    // 4-6 borsa ekranı önü
                new Vector2(9.1f, 6.0f), new Vector2(9.1f, 2.95f), new Vector2(6.5f, 6.0f),    // 7-9
                new Vector2(3.5f, 2.25f), new Vector2(2.7f, 3.4f),                             // 10-11 çay ocağı
                new Vector2(3.5f, 6.5f), new Vector2(2.4f, 6.2f),                              // 12-13 CEO odası
                new Vector2(9.5f, 2.25f), new Vector2(10.6f, 2.4f),                            // 14-15 arşiv
                new Vector2(9.5f, 6.5f), new Vector2(10.4f, 6.6f),                             // 16-17 sunucu odası
            }, new[]
            {
                (0, 1), (1, 2), (1, 8), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 8), (9, 5), (9, 3), (9, 7),
                (2, 10), (10, 11), (3, 12), (12, 13), (8, 14), (14, 15), (7, 16), (16, 17),
            });
        }
    }
}
