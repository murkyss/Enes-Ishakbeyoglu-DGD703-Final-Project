using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// Test için: istenen bölümden oyunu doğrudan başlatır (öncekiler batmış sayılır), bütün bölümleri açar ya da ilerlemeyi sıfırlar.
    /// Sadece editörde; oyunun derlenmiş sürümüne girmez. İlerleme PlayerPrefs'te (Kayit.cs) tutulur.
    /// </summary>
    public static class GelistiriciMenusu
    {
        const string Kok = "Borsacı Paniği/Geliştirici/";
        public const string DevBolumAnahtar = "BorsaciPanigi.DevBolum";

        static BolumVerisi[] Bolumler()
        {
            var b = Resources.LoadAll<BolumVerisi>("Bolumler");
            System.Array.Sort(b, (x, y) => x.no.CompareTo(y.no));
            return b;
        }

        [MenuItem(Kok + "1. Bölümden Başla (İflas Holding)", false, 0)] static void B1() => Basla(0);
        [MenuItem(Kok + "2. Bölümden Başla (Patiköy)", false, 1)] static void B2() => Basla(1);
        [MenuItem(Kok + "3. Bölümden Başla (Kesintron)", false, 2)] static void B3() => Basla(2);
        [MenuItem(Kok + "4. Bölümden Başla (Firar Havayolları)", false, 3)] static void B4() => Basla(3);

        [MenuItem(Kok + "1. Bölümden Başla (İflas Holding)", true)]
        [MenuItem(Kok + "2. Bölümden Başla (Patiköy)", true)]
        [MenuItem(Kok + "3. Bölümden Başla (Kesintron)", true)]
        [MenuItem(Kok + "4. Bölümden Başla (Firar Havayolları)", true)]
        static bool OyunDisinda() => !EditorApplication.isPlayingOrWillChangePlaymode;

        /// <summary>Öncekileri batmış sayar, bölümün sahnesini açar ve oyunu o bölümle başlatır.</summary>
        static void Basla(int sira)
        {
            var bolumler = Bolumler();
            if (sira >= bolumler.Length) { Debug.LogWarning("[Geliştirici] Böyle bir bölüm yok."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            for (int i = 0; i < sira; i++) PlayerPrefs.SetInt(Anahtar(bolumler[i], "batti"), 1);
            PlayerPrefs.Save();

            string sahne = string.IsNullOrEmpty(bolumler[sira].sahne) ? "BorsaciPanigi" : bolumler[sira].sahne;
            string yol = $"Assets/BorsaciPanigi/Sahne/{sahne}.unity";
            if (EditorSceneManager.GetActiveScene().path != yol)
            {
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Geliştirici] Sahne bulunamadı: " + yol); return; }
                EditorSceneManager.OpenScene(yol);
            }
            SessionState.SetInt(DevBolumAnahtar, sira);
            Debug.Log($"[Geliştirici] {sira + 1}. bölümden başlıyor ({bolumler[sira].name}).");
            EditorApplication.isPlaying = true;
        }

        [MenuItem(Kok + "Bütün Bölümleri Aç", false, 20)]
        static void HepsiniAc()
        {
            var bolumler = Bolumler();
            for (int i = 0; i < bolumler.Length - 1; i++) PlayerPrefs.SetInt(Anahtar(bolumler[i], "batti"), 1);
            PlayerPrefs.Save();
            Debug.Log("[Geliştirici] Bütün bölümler açıldı (şema ekranından seçebilirsin).");
        }

        [MenuItem(Kok + "İlerlemeyi Sıfırla", false, 21)]
        static void Sifirla()
        {
            if (!EditorUtility.DisplayDialog("İlerlemeyi sıfırla", "Bütün bölüm sonuçları (batırılan şirketler, yıldızlar) silinecek.", "Sıfırla", "Vazgeç")) return;
            foreach (var b in Bolumler())
                foreach (var alan in new[] { "batti", "yildiz", "sari" }) PlayerPrefs.DeleteKey(Anahtar(b, alan));
            PlayerPrefs.Save();
            Debug.Log("[Geliştirici] İlerleme sıfırlandı.");
        }

        // Kayit.cs ile aynı anahtar düzeni
        static string Anahtar(BolumVerisi b, string alan) => $"BorsaciPanigi.bolum{b.no}.{alan}";
    }
}
