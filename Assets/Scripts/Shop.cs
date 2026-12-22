using System.Collections.Generic;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bahamalar hesabı ve kataloğu (oyun içi ekonomi): her şirkette ilk kez kazanılan yıldız hesaba komisyon yatırır
    /// (aynı yıldız iki kez ödenmez, aynı bölümü tekrar oynayıp para kasılmaz). Katalogdan ısmarlanan malzeme kalıcıdır ve
    /// sonraki bütün şirketlerde işe yarar. Kayıt PlayerPrefs'te; test modunda yalnızca bellekte (oyuncunun kaydına dokunmaz).
    /// Ekran: Hud.Shop.cs · tasarım: docs/Design/html/13_market.html.
    /// </summary>
    public static class Shop
    {
        public enum Product { Grafik, Ayna, KirmiziHat, Sigorta }
        public const int URUN_SAYISI = 4;
        public static readonly string[] AD = { "Canlı borsa grafiği", "Koridor aynası", "Kırmızı hat", "Yedek sigorta" };
        public static readonly int[] FIYAT = { 300, 500, 400, 600 };
        /// <summary>Yıldız başına komisyon: ★ batır, ★★ sarıda kal, ★★★ şirketin görevi.</summary>
        public static readonly int[] YILDIZ_ODUL = { 300, 200, 300 };

        /// <summary>Koridor aynası: müfettişin ayak sesleri bu kadar önce duyulur (sn).</summary>
        public const float AYNA_SURE = 2f;

        const string K = "BorsaciPanigi.market.";
        static bool yuklendi, bellekte;
        static int bakiye;
        static readonly bool[] sahip = new bool[URUN_SAYISI];
        static readonly HashSet<string> odenen = new HashSet<string>();

        /// <summary>Son biten mesaideki komisyon (katalogda gösterilir).</summary>
        public static int SonKazanc { get; private set; }
        public static string SonKazancYazi { get; private set; } = "";

        static void Yukle()
        {
            if (yuklendi) return;
            yuklendi = true;
            bakiye = PlayerPrefs.GetInt(K + "bakiye", 0);
            for (int i = 0; i < URUN_SAYISI; i++) sahip[i] = PlayerPrefs.GetInt(K + "urun" + i, 0) == 1;
        }

        static void Kaydet()
        {
            if (bellekte) return;
            PlayerPrefs.SetInt(K + "bakiye", bakiye);
            for (int i = 0; i < URUN_SAYISI; i++) PlayerPrefs.SetInt(K + "urun" + i, sahip[i] ? 1 : 0);
            PlayerPrefs.Save();
        }

        static string OdemeAnahtari(LevelData b, int yildiz) => $"{K}odendi.{b.no}.{yildiz}";
        static bool Odendi(LevelData b, int yildiz) =>
            bellekte ? odenen.Contains(OdemeAnahtari(b, yildiz)) : PlayerPrefs.GetInt(OdemeAnahtari(b, yildiz), 0) == 1;

        /// <summary>Test için: kayda dokunmadan verilen bakiyeyle, hiçbir malzeme yokken başlar.</summary>
        public static void TestBasla(int baslangic = 0)
        {
            bellekte = yuklendi = true;
            bakiye = baslangic;
            for (int i = 0; i < URUN_SAYISI; i++) sahip[i] = false;
            odenen.Clear();
            SonKazanc = 0; SonKazancYazi = "";
        }

        public static int Bakiye { get { Yukle(); return bakiye; } }
        public static bool Sahip(Product u) { Yukle(); return sahip[(int)u]; }

        /// <summary>Ismarlar: parası yetiyorsa ve yoksa. Başarılıysa true.</summary>
        public static bool Al(Product u)
        {
            Yukle();
            int i = (int)u;
            if (sahip[i] || bakiye < FIYAT[i]) return false;
            bakiye -= FIYAT[i];
            sahip[i] = true;
            Kaydet();
            return true;
        }

        /// <summary>Şirket batınca: kazanılan ama daha önce ödenmemiş yıldızların komisyonu hesaba yatar.</summary>
        /// <param name="yildizlar">batır, sarıda kal, görev</param>
        public static int YildizOde(LevelData b, bool[] yildizlar)
        {
            Yukle();
            int top = 0;
            var parca = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                if (!yildizlar[i] || Odendi(b, i)) continue;
                top += YILDIZ_ODUL[i];
                parca.Add($"{new string('★', i + 1)} +${YILDIZ_ODUL[i]}");
                if (bellekte) odenen.Add(OdemeAnahtari(b, i));
                else PlayerPrefs.SetInt(OdemeAnahtari(b, i), 1);
            }
            bakiye += top;
            Kaydet();
            SonKazanc = top;
            SonKazancYazi = top > 0 ? $"{b.kod}: {string.Join(" · ", parca)}" : $"{b.kod}: yeni yıldız yok, komisyon yok";
            return top;
        }

        // ---- Malzemelerin oyuna etkisi ----
        /// <summary>Kırmızı hat: telefon beklemesi 45 sn yerine 30 sn.</summary>
        public static float TelefonCarpan => Sahip(Product.KirmiziHat) ? 2f / 3f : 1f;
        /// <summary>Yedek sigorta: her şirkette bir fazla devre kesici hakkı.</summary>
        public static int EkDevreKesici => Sahip(Product.Sigorta) ? 1 : 0;
        /// <summary>Koridor aynası: ayak sesleriyle giriş arası uzar.</summary>
        public static float AynaEk => Sahip(Product.Ayna) ? AYNA_SURE : 0f;
    }
}
