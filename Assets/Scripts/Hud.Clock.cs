using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Mesai saati: her bölüm 12:00'de başlar, bitişi bölümün süresine göre (ScreenDisplays.BitisDakika).
    /// Sağ alt köşede küçük bir pano: duvar saati, dijital saat, "MESAİ BİTİŞİ" ve 12'den bitişe saat şeridi.
    /// Son saatte sarı, son çeyrekte kırmızı yanar. Elde eşya etiketi varken onun üstüne çıkar.
    /// </summary>
    public static partial class Hud
    {
        static RectTransform saKok;
        static UIShape saSekil;
        static Text saSaat, saEtiket, saBitis;
        const float SA_W = 372, SA_H = 80, SA_X = 1920 - 24 - SA_W, SA_Y = 1080 - 24 - SA_H;   // sağ alt köşe
        static float saY = SA_Y;

        /// <summary>Test için: mesai saati panosu görünüyor mu.</summary>
        public static bool SaatAcik => saKok != null && saKok.gameObject.activeSelf;

        static bool TvBandiAcik => B.Var("olay.tv") && B.G("olay.tv").activeSelf;

        /// <summary>Elde eşya etiketi (sağ altta) açıksa panonun inebileceği en alt nokta: etiketin üst kenarının biraz üstü.</summary>
        static float SaatHedefY(RectTransform kok)
        {
            float altY = kok.rect.height - 24 - SA_H;   // ekranın gerçek altı (4:3'te tuval 1080'den uzun)
            if (!B.Var("hud.elde")) return altY;
            var elde = B.R("hud.elde");
            if (elde == null || !elde.gameObject.activeInHierarchy) return altY;
            var c = new Vector3[4];
            elde.GetWorldCorners(c);
            float ust = float.MinValue;
            foreach (var k in c) ust = Mathf.Max(ust, kok.InverseTransformPoint(k).y);
            float ustY = kok.rect.yMax - ust;   // kökün üstünden aşağı
            return Mathf.Min(altY, ustY - SA_H - 12);
        }

        static void SaatKur(RectTransform kok)
        {
            var levha = PrefabFontu("olay.kesinti.b");
            saKok = UI.Kutu(kok, "mesai.saat");
            UI.SolUst(saKok, SA_X, SA_Y, SA_W, SA_H);
            saSekil = UI.Sekil(saKok, SA_H);
            saSaat = MpYazi(saKok, levha, 42, UI.Hex("#f4efe2"), TextAnchor.MiddleLeft, 92, 2, 140, 58);
            saEtiket = MpYazi(saKok, PrefabFontu("hud.altyazi.soz"), 16, UI.Hex("#a9a39a"), TextAnchor.MiddleLeft, 240, 8, 124, 22);
            saBitis = MpYazi(saKok, levha, 30, UI.Hex("#f4efe2"), TextAnchor.MiddleLeft, 240, 28, 124, 34);
            saEtiket.text = "MESAİ BİTİŞİ";
        }

        static void SaatCiz(GameState o, float t)
        {
            var A = sonAyar;
            bool acik = A != null;
            if (saKok.gameObject.activeSelf != acik) saKok.gameObject.SetActive(acik);
            if (!acik) return;
            // Sağ alt köşe; elde eşya varken etiketin üstüne yumuşakça kayar
            float hedefY = SaatHedefY((RectTransform)saKok.parent);
            saY = Mathf.Abs(saY - hedefY) < 0.5f ? hedefY : Mathf.Lerp(saY, hedefY, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 12));
            UI.SolUst(saKok, SA_X, saY, SA_W, SA_H);

            float dk = ScreenDisplays.MesaiDakika(o.gecen, A.sure);
            float bitisDk = ScreenDisplays.BitisDakika(A.sure), basDk = ScreenDisplays.MESAI_BAS * 60;
            float kalanDk = bitisDk - dk;
            bool sonSaat = kalanDk <= 60, sonCeyrek = kalanDk <= 15;
            bool yanik = Mathf.FloorToInt(t * 2) % 2 == 0;
            var acikRenk = UI.Hex("#f4efe2");
            var vurgu = UI.Hex(sonCeyrek ? "#ff5a4a" : sonSaat ? "#ffd23a" : "#8dffb0");
            var koyu = UI.Hex("#232323");

            var s = saSekil;
            s.Temizle();
            s.Dortgen(0, 0, SA_W, SA_H, new Color(0.06f, 0.07f, 0.08f, 0.84f));
            s.Dortgen(0, SA_H - 3, SA_W, 3, new Color(0, 0, 0, 0.5f));

            // Duvar saati: kadran, saat çizgileri, akrep ve yelkovan
            float cx = 46, cy = 40, r = 30;
            s.Elips(cx, cy, r + 3, r + 3, koyu);
            s.Elips(cx, cy, r, r, UI.Hex("#efe9da"));
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6, r1 = i % 3 == 0 ? r - 8 : r - 5;
                s.Cizgi(cx + Mathf.Sin(a) * r1, cy - Mathf.Cos(a) * r1, cx + Mathf.Sin(a) * (r - 2), cy - Mathf.Cos(a) * (r - 2), i % 3 == 0 ? 2.5f : 1.5f, koyu);
            }
            float aSaat = (dk / 60f % 12) / 12f * Mathf.PI * 2, aDk = (dk % 60) / 60f * Mathf.PI * 2;
            s.Cizgi(cx, cy, cx + Mathf.Sin(aSaat) * 15, cy - Mathf.Cos(aSaat) * 15, 4, koyu);
            s.Cizgi(cx, cy, cx + Mathf.Sin(aDk) * 23, cy - Mathf.Cos(aDk) * 23, 2.5f, koyu);
            s.Elips(cx, cy, 3, 3, UI.Hex("#c8261b"));

            // 12'den bitişe şerit: her saat bir dilim (yarım saatlik son dilim kısa), geçen kısım dolu
            float x0 = 92, w = SA_W - 14 - x0, y = 66, toplam = Mathf.Max(1, bitisDk - basDk);
            for (float h = 0; h < toplam; h += 60)
            {
                float a = h / toplam, b = Mathf.Min(1, (h + 60) / toplam);
                s.Dortgen(x0 + w * a + 1, y, w * (b - a) - 2, 6, new Color(1, 1, 1, 0.13f));
            }
            float oran = Mathf.Clamp01((dk - basDk) / toplam);
            s.Dortgen(x0, y, w * oran, 6, vurgu);

            Yaz2(saSaat, ScreenDisplays.SaatYaz(dk));
            Yaz2(saBitis, ScreenDisplays.BitisSaati(A.sure));
            saSaat.color = sonCeyrek ? (yanik ? vurgu : acikRenk) : sonSaat ? vurgu : acikRenk;
            saBitis.color = sonSaat ? vurgu : acikRenk;
        }
    }
}
