using System;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bahamalar Kataloğu ekranı: şirket batınca "Sonraki şirket"ten önce ve holding şemasından (M) açılır.
    /// ↑ ↓ malzeme seçer, Enter ısmarlar, Esc (ya da "Faksa geç") devam eder. Durum ve kurallar: Market.cs.
    /// </summary>
    public static partial class Hud
    {
        static int mktSec;
        static Action marketDevam;
        static string mktMesaj = "";

        /// <summary>Kataloğu açar; devam: kapanınca ne olacağı (sonraki şirketin faksı ya da şemaya dönüş).</summary>
        public static void MarketAc(Action devam)
        {
            if (B == null) { devam?.Invoke(); return; }
            marketDevam = devam;
            mktSec = 0;
            mktMesaj = Market.SonKazanc > 0 ? "Komisyon hesabına yattı. Bir malzeme seç." : "Sipariş için bir malzeme seç.";
            Goster("market");
        }

        static void MarketYenile()
        {
            for (int i = 0; i < Market.URUN_SAYISI; i++)
            {
                int r = i + 1;
                bool var_ = Market.Sahip((Market.Urun)i);
                Ac($"mkt.r{r}.vurgu", i == mktSec);
                Yaz($"mkt.r{r}.fiyat", var_ ? "ALINDI" : "$" + Market.FIYAT[i]);
                Renk($"mkt.r{r}.fiyat", var_ ? H("#11935a") : Market.Bakiye < Market.FIYAT[i] ? H("#b0303a") : H("#4a2c9e"));
            }
            Yaz("mkt.bakiye", Para(Market.Bakiye));
            Yaz("mkt.kazanc", Market.SonKazancYazi == "" ? "Bu mesaide komisyon yok." : Market.SonKazancYazi);
            Yaz("mkt.mesaj", mktMesaj);
        }

        static string Para(int v) => "$" + v.ToString("N0", TR);

        static void MarketGirdi()
        {
            if (Yukari) { mktSec = (mktSec + Market.URUN_SAYISI - 1) % Market.URUN_SAYISI; MarketYenile(); Ses_(440); }
            if (Asagi) { mktSec = (mktSec + 1) % Market.URUN_SAYISI; MarketYenile(); Ses_(440); }
            if (Tamam) MarketAl(mktSec);
            else if (Geri) MarketDevam();
        }

        static void MarketAl(int i)
        {
            var u = (Market.Urun)i;
            if (Market.Sahip(u)) { mktMesaj = $"{Market.AD[i]} zaten masanda."; Ses_(330); }
            else if (Market.Bakiye < Market.FIYAT[i]) { mktMesaj = $"Bakiye yetmiyor: {Para(Market.FIYAT[i] - Market.Bakiye)} eksik."; Ses_(330); }
            else if (Market.Al(u))
            {
                mktMesaj = $"Faksla ısmarlandı: {Market.AD[i]}. Sonraki mesaide masanda.";
                Ses_(990);
                if (Oyun.O != null && !Oyun.O.testModu) Ses.Kagit();
            }
            MarketYenile();
        }

        static void MarketDevam()
        {
            Ses_(440);
            var d = marketDevam;
            marketDevam = null;
            if (d != null) d(); else Goster("sema");
        }

        /// <summary>Test için: bir malzemeyi seçip ısmarlar (ekrandaki gibi).</summary>
        public static void MarketSec(int i) { mktSec = i; MarketAl(i); }
        /// <summary>Test için: kataloğu kapatır.</summary>
        public static void MarketKapat() => MarketDevam();
        public static string MarketMesaji => mktMesaj;
    }
}
