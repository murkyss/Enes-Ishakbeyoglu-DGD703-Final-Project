using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Ayarlar ekranındaki oyuncu tercihleri (PlayerPrefs). Denge ayarlarından (Ayarlar sınıfı) ayrıdır.</summary>
    public static class Tercihler
    {
        public static int genelSes = 70;      // 0-100
        public static int muzik = 100;        // menü müziği; 0: kapalı
        public static int ofis = 60;          // oyun içi ofis sesleri (uğultu, uzaktan klavye, telefon, fotokopi...); 0: kapalı
        public static bool konusma = true;    // macOS Yelda sesi
        public static int psx = 1;            // 0: 240p, 1: 300p (bölümün kendi ayarı), 2: 480p
        public static int crt = 40;           // tarama çizgisi yoğunluğu
        public static bool sarsinti = true;
        public static int cakar;              // 0: tam, 1: hafif, 2: yok
        public static float fare = 4.5f;      // 1-10; 4.5 = bölümün kendi hassasiyeti
        public static bool ters;

        public static readonly int[] PSX_Y = { 240, 300, 480 };
        public static float PsxCarpan => PSX_Y[Mathf.Clamp(psx, 0, 2)] / 300f;
        public static float FareCarpan => fare / 4.5f;
        public static float CakarCarpan => cakar == 0 ? 1 : cakar == 1 ? 0.35f : 0;
        public static float TaramaAlfa => crt / 40f;

        const string K = "BorsaciPanigi.tercih.";

        public static void Yukle()
        {
            genelSes = PlayerPrefs.GetInt(K + "ses", genelSes);
            muzik = PlayerPrefs.GetInt(K + "muzik", muzik);
            ofis = PlayerPrefs.GetInt(K + "ofis", ofis);
            konusma = PlayerPrefs.GetInt(K + "konusma", konusma ? 1 : 0) == 1;
            psx = PlayerPrefs.GetInt(K + "psx", psx);
            crt = PlayerPrefs.GetInt(K + "crt", crt);
            sarsinti = PlayerPrefs.GetInt(K + "sarsinti", sarsinti ? 1 : 0) == 1;
            cakar = PlayerPrefs.GetInt(K + "cakar", cakar);
            fare = PlayerPrefs.GetFloat(K + "fare", fare);
            ters = PlayerPrefs.GetInt(K + "ters", ters ? 1 : 0) == 1;
        }

        public static void Kaydet()
        {
            PlayerPrefs.SetInt(K + "ses", genelSes);
            PlayerPrefs.SetInt(K + "muzik", muzik);
            PlayerPrefs.SetInt(K + "ofis", ofis);
            PlayerPrefs.SetInt(K + "konusma", konusma ? 1 : 0);
            PlayerPrefs.SetInt(K + "psx", psx);
            PlayerPrefs.SetInt(K + "crt", crt);
            PlayerPrefs.SetInt(K + "sarsinti", sarsinti ? 1 : 0);
            PlayerPrefs.SetInt(K + "cakar", cakar);
            PlayerPrefs.SetFloat(K + "fare", fare);
            PlayerPrefs.SetInt(K + "ters", ters ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Sesi, konuşmayı ve görüntü çözünürlüğünü hemen uygular.</summary>
        public static void Uygula()
        {
            Ses.anaSes = genelSes / 100f;
            Ses.muzikSes = muzik / 100f;
            Ses.ortamSes = ofis / 100f;
            AudioListener.volume = Ses.acik ? Ses.anaSes : 0;
            if (Oyun.O != null && !Oyun.O.testModu) Konusma.etkin = konusma;
            if (!konusma) Konusma.Sustur();
            if (Oyun.O != null) Oyun.O.TercihleriUygula();
        }
    }
}
