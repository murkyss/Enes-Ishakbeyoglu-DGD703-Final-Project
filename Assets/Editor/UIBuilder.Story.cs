using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi.EditorTools
{
    public static partial class UIBuilder
    {
        const int AZAMI_KARE = 6; // bir sahnedeki en çok belge
        const int EGITIM_KUTU = 10;

        static Texture HikayeGorsel(string ad)
        {
            string hedef = $"{KOK}/Story/{AssetNames.StoryPicture(ad)}.png";
            if (!File.Exists(hedef))
            {
                AssetUtils.Klasor($"{KOK}/Story");
                File.Copy($"docs/Design/kaynak/hikaye/{ad}.png", hedef);
                AssetDatabase.ImportAsset(hedef);
                var imp = (TextureImporter)AssetImporter.GetAtPath(hedef);
                imp.mipmapEnabled = false; imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.npotScale = TextureImporterNPOTScale.None; imp.filterMode = FilterMode.Bilinear; imp.wrapMode = TextureWrapMode.Clamp;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture>(hedef);
        }

        // ===================== Hikaye: masaya düşen belgeler =====================
        static void HikayeKur(RectTransform kok)
        {
            var e = Ekran(kok, "hikaye");
            var siyah = UI.Panel(e, Color.black, "Siyah"); UI.Gerdir(siyah.rectTransform);
            siyah.rectTransform.offsetMin = new Vector2(-2000, -2000); siyah.rectTransform.offsetMax = new Vector2(2000, 2000);
            ArkaPlan("hik.arka", e);
            siyah.rectTransform.SetAsFirstSibling();
            var gorseller = new Texture[Story.GORSELLER.Length];
            for (int i = 0; i < gorseller.Length; i++) gorseller[i] = HikayeGorsel(Story.GORSELLER[i]);
            B.hikayeGorselleri = gorseller;

            // Belgeler (oyunda yerleri ve açıları her adımda değişir)
            var tv = Parca("hik.tv");
            var ek = O("hik.tv.ekran");
            var ic = Kutu("hik.tv.icerik", tv, ek.ix, ek.iy, ek.iw, ek.ih);
            var bb = O("hik.tv.baslik"); Panel("hik.tv.baslikArka", ic, bb.x, bb.y, bb.w, bb.h, Hx("#0a1aa6"));
            var kb = O("hik.tv.kayan"); Panel("hik.tv.kayanArka", ic, kb.x, kb.y, kb.w, kb.h, Hx("#ff5555"));
            foreach (var a in new[] { "hik.tv.bas", "hik.tv.saat", "hik.tv.baslik", "hik.tv.metin", "hik.tv.kayan" }) Yazi(a, ic);
            var kay = B.T("hik.tv.kayan"); kay.horizontalOverflow = HorizontalWrapMode.Overflow;

            var gz = Parca("hik.gazete");
            var gf = O("hik.gazete.foto"); DokuResim("hik.gazete.foto", gz, null, gf.x, gf.y, gf.w, gf.h, Color.white);
            Yazi("hik.gazete.tarih"); Yazi("hik.gazete.spot");
            var ms = Yazi("hik.gazete.manset"); ms.resizeTextForBestFit = true; ms.resizeTextMinSize = 40; ms.resizeTextMaxSize = ms.fontSize; ms.verticalOverflow = VerticalWrapMode.Truncate;

            Parca("hik.faks"); Yazi("hik.faks.ust"); Yazi("hik.faks.metin"); Yazi("hik.faks.imza");

            var pl = Parca("hik.polaroid");
            var pf = O("hik.polaroid.foto"); DokuResim("hik.polaroid.foto", pl, null, pf.x, pf.y, pf.w, pf.h, new Color(1, 0.96f, 0.9f));
            var py2 = Yazi("hik.polaroid.yazi");
            py2.horizontalOverflow = HorizontalWrapMode.Wrap; py2.resizeTextForBestFit = true; py2.resizeTextMinSize = 20; py2.resizeTextMaxSize = py2.fontSize;
            py2.rectTransform.sizeDelta = new Vector2(py2.rectTransform.sizeDelta.x, 64); py2.verticalOverflow = VerticalWrapMode.Truncate;
            py2.alignment = TextAnchor.UpperLeft;

            var rp = Parca("hik.rapor");
            var rf = O("hik.rapor.foto"); DokuResim("hik.rapor.foto", rp, null, rf.x, rf.y, rf.w, rf.h, Color.white, rf.aci);
            Yazi("hik.rapor.konu"); Yazi("hik.rapor.metin");
            var r0 = O("hik.rapor");
            Parca("hik.gizli", rp, "hik.gizli", r0.x + 330, r0.y + 560, -14);

            // Pager: menüdeki pager, büyütülmüş
            var pg = O("ana.pager");
            var pk = Kutu("hik.pager", e, W / 2 - pg.w / 2, H / 2 - pg.h / 2, pg.w, pg.h);
            float dx = W / 2 - pg.w / 2 - pg.x, dy = H / 2 - pg.h / 2 - pg.y;
            Parca("ana.pager", pk, "hik.pager.resim", pg.x + dx, pg.y + dy, 0);
            var p1 = O("ana.p1"); var p1s = O("ana.p1s");
            YaziYap("hik.pager.ust", pk, p1.ix + dx, p1.iy + dy, 160, p1.ih, "VT323-Regular", 26, Hx("#18210e"), TextAnchor.MiddleLeft, "1 YENİ MESAJ");
            YaziYap("hik.pager.saat", pk, p1s.ix + dx - 20, p1s.iy + dy, p1s.iw + 20, p1s.ih, "VT323-Regular", 26, Hx("#18210e"), TextAnchor.MiddleRight, "17:57");
            var py = YaziYap("hik.pager.yazi", pk, p1.ix + dx, p1.iy + dy + 28, 250, 80, "VT323-Regular", 24, Hx("#18210e"), TextAnchor.UpperLeft, "");
            py.lineSpacing = 0.95f;

            Parca("hik.kart"); Yazi("hik.kart.ust"); Yazi("hik.kart.ad");
            var il = O("hik.ilerle");
            for (int i = 0; i < AZAMI_KARE; i++) Panel("hik.i" + i, e, il.x + 136 - (AZAMI_KARE - i) * 36 + 8, il.y, 28, 10, Hx("#333333"));
            Parca("hik.gec");
            var flas = UI.Panel(e, new Color(1, 1, 1, 0), "hik.flas"); UI.Gerdir(flas.rectTransform); DikeyTasir(flas.rectTransform); B.Kaydet("hik.flas", flas.gameObject);
            var tik = Alan("hik.tik", e, 0, 0, W, H, "hik.tik");
            tik.SetSiblingIndex(2);
        }

        // ===================== Eğitim notu (oyun ekranının üstünde) =====================
        static void EgitimKur(RectTransform oyun)
        {
            var eski = ekran; ekran = oyun;
            var g = Kutu("egt", oyun, 0, 0, W, H, 0);
            g.anchorMin = g.anchorMax = new Vector2(0, 1); g.pivot = new Vector2(0, 1); g.anchoredPosition = Vector2.zero;
            orijin[g] = Vector2.zero;
            var not = Parca("egt.not", g);
            Yazi("egt.baslik"); Yazi("egt.adim"); Yazi("egt.h");
            var p = Yazi("egt.p"); p.verticalOverflow = VerticalWrapMode.Overflow;
            var k = O("egt.kutular");
            for (int i = 0; i < EGITIM_KUTU; i++)
            {
                float x = k.x + i * 28;
                Panel($"egt.k{i}.dolgu", not, x, k.y, 22, 22, new Color(0, 0, 0, 0.08f));
                Cerceve($"egt.k{i}", not, x, k.y, 22, 22, 3, Hx("#111111"));
                YaziYap($"egt.k{i}.v", not, x - 4, k.y - 8, 30, 34, "Mansalva-Regular", 26, Hx("#1b2f8f"), TextAnchor.MiddleCenter, "✓");
            }
            Yazi("egt.alt");
            Parca("egt.tamam", not);
            Parca("egt.ok", g);
            ekran = eski;
        }

        static void FinalDugmesiKur(RectTransform son)
        {
            var s = O("son.sonraki"); var f = O("ortak.final");
            var r = Parca("ortak.final", son, "son.final", s.x + s.w - f.w, s.y, 0);
            Dugme(r, "son.final");
        }
    }
}
