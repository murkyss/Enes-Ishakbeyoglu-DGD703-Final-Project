using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Bölüm sonuçları (PlayerPrefs): batırıldı mı, en çok yıldız, en iyi sarı yüzdesi.</summary>
    public static class SaveData
    {
        static string K(LevelData b, string alan) => $"BorsaciPanigi.bolum{b.no}.{alan}";

        public static bool Batti(LevelData b) => PlayerPrefs.GetInt(K(b, "batti"), 0) == 1;
        public static int Yildiz(LevelData b) => PlayerPrefs.GetInt(K(b, "yildiz"), 0);
        public static int EnIyiSari(LevelData b) => PlayerPrefs.GetInt(K(b, "sari"), 0);

        /// <summary>Domino kuralı: bir şirket, öncekisi batınca açılır.</summary>
        public static bool Acik(LevelData[] bolumler, int i) => i <= 0 || Batti(bolumler[i - 1]);

        /// <summary>Henüz batırılmamış ilk şirket; hepsi battıysa sonuncusu.</summary>
        public static int Siradaki(LevelData[] bolumler)
        {
            for (int i = 0; i < bolumler.Length; i++) if (!Batti(bolumler[i])) return i;
            return bolumler.Length - 1;
        }

        /// <summary>Yalnızca iyileşen değerler yazılır.</summary>
        public static void Yaz(LevelData b, bool batti, int yildiz, int sariOran)
        {
            if (batti) PlayerPrefs.SetInt(K(b, "batti"), 1);
            PlayerPrefs.SetInt(K(b, "yildiz"), Mathf.Max(yildiz, Yildiz(b)));
            if (batti) PlayerPrefs.SetInt(K(b, "sari"), Mathf.Max(sariOran, EnIyiSari(b)));
            PlayerPrefs.Save();
        }
    }
}
