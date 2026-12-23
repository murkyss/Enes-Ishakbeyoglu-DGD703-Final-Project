using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi.EditorTools
{
    public static partial class UIBuilder
    {
        static Color Hx(string h, float a = 1) => UI.Hex(h, a);

        /// <summary>Kayan borsa bandı (siyah şerit + kayan yazı + kopyası).</summary>
        static void Bant(string ad, RectTransform ebeveyn)
        {
            var o = O(ad);
            var arka = Panel(ad, ebeveyn, -200, o.y, W + 400, o.h, Hx("#0a0b09"));
            Panel(ad + ".ust", (RectTransform)arka.transform, -200, o.y, W + 400, 2, Hx("#2b2d26"), 0, false);
            arka.gameObject.AddComponent<RectMask2D>();
            var r = (RectTransform)arka.transform;
            for (int i = 0; i < 2; i++)
            {
                var t = YaziYap(ad + ".yazi" + i, r, 0, o.y + 2, 3000, o.h - 4, "VT323-Regular", 34, Hx("#ffb22e"), TextAnchor.MiddleLeft, "");
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        }

        // ===================== Ana menü (v1: masadaki manila klasör) =====================
        static void AnaKur(RectTransform kok)
        {
            var e = Ekran(kok, "ana");
            ArkaPlan("ana.arka", e);
            var klasor = Parca("ana.klasor");
            var s1 = O("ana.s1"); var s2 = O("ana.s2");
            for (int i = 1; i <= 5; i++)
            {
                var s = O("ana.s" + i);
                float dy = s.y - s1.y, dy2 = s.y - s2.y;
                Panel($"ana.s{i}.cizgi", klasor, s.x, s.y + s.h - 1, s.w, 1, Hx("#46320f", 0.45f));
                var fos = Panel($"ana.s{i}.fosfor", klasor, O("ana.s1.ad").x - 14, s.y + 12 + 7, 300, 34, Hx("#f4ff3a", 0.85f), -0.8f);
                Yazi("ana.s" + (i == 1 ? 2 : i) + ".no", klasor, $"ana.s{i}.no", 0, i == 1 ? s1.y - s2.y : 0, (i).ToString("00"));
                Yazi("ana.ok", klasor, $"ana.s{i}.ok", 0, dy);
                Yazi($"ana.s{i}.ad", klasor);
                Yazi($"ana.s{i}.alt", klasor);
                var alan = Alan($"ana.s{i}.alan", klasor, s.x - 40, s.y, s.w + 60, s.h, "ana", i - 1);
                alan.SetAsLastSibling();
            }
            Parca("ana.pager");
            Yazi("ana.p1"); Yazi("ana.p1s"); Yazi("ana.p2"); Yazi("ana.p3");
            var kupur = Parca("ana.kupur");
            Yazi("ana.kupur.tarih"); Yazi("ana.kupur.manset");
            var m = O("ana.kupur.metin");
            float sw = (m.iw - 16) / 2;
            for (int k = 0; k < 2; k++)
            {
                var t = Yazi("ana.kupur.metin", kupur, "ana.kupur.metin" + (k + 1), k * (sw + 16), 0);
                t.rectTransform.sizeDelta = new Vector2(sw, t.rectTransform.sizeDelta.y);
                t.rectTransform.anchoredPosition += new Vector2((sw - m.iw) / 2, 0);
                t.verticalOverflow = VerticalWrapMode.Truncate;
            }
            Yazi("ana.surum");
            Bant("ana.bant", e);
        }

        // ===================== Holding şeması (v1: mantar pano) =====================
        static readonly Vector3[] KART_YERI = { new Vector3(80, 252, -4), new Vector3(360, 382, 3), new Vector3(640, 484, -1), new Vector3(950, 600, 4) };
        const int AZAMI_KART = 6;

        static void SemaKur(RectTransform kok)
        {
            var e = Ekran(kok, "sema");
            ArkaPlan("sema.arka", e);
            Parca("sema.etiket");
            Parca("sema.ozet"); Yazi("sema.ozet.el"); Yazi("sema.ozet.alt");
            // Kırmızı ip: kartların raptiyelerini birleştiren çizgi (oyunda çizilir)
            var ip = UI.Kutu(e, "sema.ip"); UI.Gerdir(ip);
            var sekil = ip.gameObject.AddComponent<UIShape>(); sekil.H = H; sekil.raycastTarget = false;
            B.Kaydet("sema.ip", ip.gameObject);

            var kN = O("sema.kart"); var kS = O("sema.kartS");
            for (int k = 0; k < AZAMI_KART; k++)
            {
                var yer = KART_YERI[Mathf.Min(k, KART_YERI.Length - 1)];
                var kart = Kutu($"sema.k{k}", e, yer.x, yer.y, kN.w, kN.h, yer.z);
                // Normal ve seçili görünüm ayrı gruplar (boyları farklı)
                var gN = Kutu($"sema.k{k}.n", kart, yer.x, yer.y, kN.w, kN.h);
                KartIci(gN, $"sema.k{k}.n", "sema.kart", yer.x - kN.x, yer.y - kN.y, false);
                var gS = Kutu($"sema.k{k}.s", kart, yer.x, yer.y, kS.w, kS.h);
                KartIci(gS, $"sema.k{k}.s", "sema.kartS", yer.x - kS.x, yer.y - kS.y, true);
                Dugme(kart, "sema.kart", k);
            }
            ip.SetSiblingIndex(e.Find("sema.k0").GetSiblingIndex());

            Parca("sema.kisayol");
            var dosya = Parca("sema.dosya");
            foreach (var a in new[] { "sema.d.ust", "sema.d.mekan", "sema.d.unvan", "sema.d.kod", "sema.d.yil", "sema.d.mesai", "sema.d.fiyat",
                         "sema.d.ikon", "sema.d.kuralBaslik", "sema.d.kuralMetin", "sema.d.r4", "sema.d.eniyi" })
                Yazi(a);
            Parca("sema.d.yeni");
            for (int g = 1; g <= 3; g++) { Yazi($"sema.d.g{g}.k"); Yazi($"sema.d.g{g}.ad"); Yazi($"sema.d.g{g}.y"); }
            for (int r = 1; r <= 3; r++)
            {
                var o = O($"sema.d.r{r}");
                for (int i = 0; i < 5; i++)
                {
                    float x = o.x + 1 + i * 20;
                    Cerceve($"sema.d.r{r}.c{i}", dosya, x, o.y + 2, 16, 14, 2, Hx("#1d1b17"));
                    Panel($"sema.d.r{r}.i{i}", dosya, x, o.y + 2, 16, 14, Hx("#1d1b17"));
                }
            }
            var fd = Parca("sema.d.faksDugme");
            Dugme(fd, "sema.faks");
            Bant("sema.bant", e);
        }

        /// <summary>Bir şirket kartının içi: çerçeve, fotoğraf, mühür, kilit, yazılar, raptiye.</summary>
        static void KartIci(RectTransform g, string on, string sablon, float dx, float dy, bool secili)
        {
            var c = Parca(sablon, g, on + ".cerceve", O(sablon).x + dx, O(sablon).y + dy, 0);
            var f = O(sablon + ".foto");
            var foto = DokuResim(on + ".foto", g, null, f.x + dx, f.y + dy, f.w, f.h, Color.white);
            // Kilitli şirket: manila "GİZLİ" kapağı fotoğrafın yerine
            var gz = O("sema.gizli");
            var gizli = Parca("sema.gizli", g, on + ".gizli", f.x + dx, f.y + dy, 0);
            gizli.sizeDelta = new Vector2(f.w, f.h);
            var ga = O("sema.gizli.alt");
            Yazi("sema.gizli.alt", gizli, on + ".gizliAlt", f.x + dx - gz.x, f.y + dy - gz.y);
            // BATTI mührü (normal kartın içindeki yerine göre; seçili kart biraz büyük)
            var bt = O("sema.batti");
            float olc = secili ? O("sema.kartS").w / O("sema.kart").w : 1;
            float bx = (bt.x - O("sema.kart").x) * olc + O(sablon).x + dx, by = (bt.y - O("sema.kart").y) * olc + O(sablon).y + dy;
            Parca("sema.batti", g, on + ".batti", bx, by, bt.aci);
            string p = secili ? "sema.kartS" : "sema.kart";
            Yazi(p + ".kod", g, on + ".kod", dx, dy);
            Yazi(p + ".bilgi", g, on + ".bilgi", dx, dy);
            Yazi(p + ".ad", g, on + ".ad", dx, dy);
            Yazi(p + ".yildiz", g, on + ".yildiz", dx, dy);
            if (secili)
            {
                var sr = O("sema.sirada");
                Parca("sema.sirada", g, on + ".sirada", sr.x + dx, sr.y + dy, sr.aci);
                var cm = O("sema.cember");
                Parca("sema.cember", g, on + ".cember", cm.x + dx, cm.y + dy, 0);
            }
            var rp = O(secili ? "sema.raptiyeS" : "sema.raptiye");
            Parca("sema.raptiye", g, on + ".raptiye", rp.x + dx, rp.y + dy, 0);
            Parca("sema.raptiyeS", g, on + ".raptiyeS", rp.x + dx, rp.y + dy, 0);
        }

        // ===================== Faks (bölüm başı) =====================
        const int FAKS_SATIR = 5;

        static void FaksKur(RectTransform kok)
        {
            var e = Ekran(kok, "faks");
            Perde(e, new Color(0, 0, 0, 0.66f));
            Yazi("faks.sira"); Yazi("faks.sirket"); Yazi("faks.solNot");
            var kagit = Parca("faks.kagit");
            Yazi("faks.u1"); Yazi("faks.u2"); Yazi("faks.u3"); Yazi("faks.konu"); Yazi("faks.metin");
            var imza = Yazi("faks.imza", null, null, 0, 0, "C.E.O.");
            imza.font = Fnt("Mansalva-Regular"); imza.fontSize = 38; imza.horizontalOverflow = HorizontalWrapMode.Overflow;
            var not = YaziYap("faks.imzaNot", kagit, O("faks.imza").ix + 120, O("faks.imza").iy + 6, 400, 36, "Tinos-Italic", 20, Hx("#222222"), TextAnchor.MiddleLeft, "(karanlıkta)");
            not.rectTransform.localEulerAngles = new Vector3(0, 0, 3);

            // Kural tablosu: kâğıda basılı çerçeve; satırlar oyunda dizilir
            var t = O("faks.t");
            var tablo = Kutu("faks.t", kagit, t.x, t.y, t.w, t.h);
            var murekkep = Hx("#23252a");
            Cerceve("faks.t.cerceve", tablo, t.x, t.y, t.w, t.h, 3, murekkep);
            var bas = O("faks.t.bas");
            Panel("faks.t.bas", tablo, bas.x, bas.y, bas.w, bas.h, murekkep);
            Yazi("faks.t.basSol", tablo); Yazi("faks.t.basSag", tablo);
            var yR = O("faks.t.yeni"); var yI = O("faks.t.yeni.i"); var yM = O("faks.t.yeni.m");
            for (int i = 0; i < FAKS_SATIR; i++)
            {
                var sat = Kutu($"faks.t.s{i}", tablo, yR.x, yR.y, yR.w, yR.h);
                Panel($"faks.t.s{i}.cizgi", sat, yR.x, yR.y, yR.w, 2, Hx("#777777", 0.8f));
                Panel($"faks.t.s{i}.vurgu", sat, yM.ix - 6, yM.iy + 2, 300, 24, Hx("#ff3c9e", 0.45f), 0);
                Cerceve($"faks.t.s{i}.kutu", sat, yI.x, yI.y, yI.w, yI.h, 2, murekkep);
                Yazi("faks.t.yeni.i", sat, $"faks.t.s{i}.i");
                var m = Yazi("faks.t.yeni.m", sat, $"faks.t.s{i}.m");
                m.verticalOverflow = VerticalWrapMode.Overflow;
                var dmg = Parca("faks.t.yeniDamga", sat, $"faks.t.s{i}.damga");
            }
            var yz = O("faks.t.yildiz");
            var ys = Kutu("faks.t.yildizSatir", tablo, yz.x, yz.y, yz.w, yz.h);
            Panel("faks.t.yildizCizgi", ys, yz.x, yz.y, yz.w, 2, murekkep);
            Yazi("faks.t.yildiz", ys, "faks.t.yildizYazi");

            Parca("faks.makine");
            Parca("faks.foto");
            Dugme(Parca("faks.basla"), "faks.basla");
            Dugme(Parca("faks.geri"), "faks.geri");
            Parca("faks.ipucu");
        }

        // ===================== Duraklat ("Çay molası" + DOS menüsü) =====================
        static void DuraklatKur(RectTransform kok)
        {
            var e = Ekran(kok, "duraklat");
            Perde(e, new Color(0, 0, 0, 0.7f));
            Parca("dur.cay"); Parca("dur.buhar"); Parca("dur.baslik");
            var d = O("dur.dos");
            var dos = Panel("dur.dos", e, d.x, d.y, d.w, d.h, Hx("#0a1aa6")).rectTransform;
            Panel("dur.golge", e, d.x + 18, d.y + 18, d.w, d.h, new Color(0, 0, 0, 0.55f)).transform.SetSiblingIndex(dos.GetSiblingIndex());
            var c = O("dur.cerceve");
            Cerceve("dur.cerceve1", dos, c.x, c.y, c.w, c.h, 2, Hx("#55ffff"));
            Cerceve("dur.cerceve2", dos, c.x + 4, c.y + 4, c.w - 8, c.h - 8, 2, Hx("#55ffff"));
            var bar = O("dur.bar");
            Panel("dur.bar", dos, bar.x, bar.y, bar.w, bar.h, Hx("#55ffff"));
            Yazi("dur.bar1"); Yazi("dur.bar2"); Yazi("dur.bar3");
            for (int i = 1; i <= 5; i++)
            {
                var m = O("dur.m" + i);
                Panel($"dur.m{i}.vurgu", dos, m.x, m.y, m.w, m.h, Hx("#ffff55"));
                Yazi($"dur.m{i}.ad"); Yazi($"dur.m{i}.h");
                Alan($"dur.m{i}.alan", dos, m.x, m.y, m.w, m.h, "dur", i - 1);
            }
            var ay = O("dur.ayrac");
            Panel("dur.ayrac", dos, ay.x, ay.y, ay.w, 3, Hx("#55ffff", 0.5f));
            Yazi("dur.h1"); Yazi("dur.h2");
            for (int i = 1; i <= 9; i++)
            {
                var s = O("dur.s" + i);
                Panel($"dur.s{i}.cizgi", dos, s.x, s.y + s.h - 2, s.w, 2, new Color(0.93f, 0.93f, 0.93f, 0.22f));
                Yazi($"dur.s{i}.ad"); Yazi($"dur.s{i}.d");
            }
            Parca("dur.alt");
            Parca("dur.kontrol");
        }

        // ===================== Bahamalar Kataloğu (market) =====================
        static void MarketKur(RectTransform kok)
        {
            var e = Ekran(kok, "market");
            ArkaPlan("mkt.arka", e);
            var katalog = Parca("mkt.katalog");
            for (int r = 1; r <= Shop.URUN_SAYISI; r++)
            {
                var s = O($"mkt.r{r}");
                Panel($"mkt.r{r}.vurgu", katalog, s.x - 14, s.y, s.w + 28, s.h, Hx("#ff3c9e", 0.24f));
                Alan($"mkt.r{r}.alan", katalog, s.x - 14, s.y, s.w + 28, s.h, "mkt.urun", r - 1);
                Yazi($"mkt.r{r}.fiyat");
            }
            Yazi("mkt.mesaj");
            Dugme(Parca("mkt.devam"), "mkt.devam");
            Parca("mkt.hesap"); Yazi("mkt.bakiye"); Yazi("mkt.kazanc");
            Parca("mkt.yan");
        }

        // ===================== Ayarlar (sarı talep formu) =====================
        static readonly int[] AYAR_CETVEL = { 1, 2, 3, 6, 9 };
        static readonly int[] AYAR_KUTU_SAYISI = { 0, 0, 0, 2, 3, 0, 2, 3, 0, 2 };

        static void AyarKur(RectTransform kok)
        {
            var e = Ekran(kok, "ayar");
            ArkaPlan("ayar.arka", e);
            var form = Parca("ayar.form");
            var top = Doku("AyarDugmesi", () => DaireUret(64, Hx("#1d47c9"), Hx("#111111"), 7));
            for (int r = 1; r <= AYAR_KUTU_SAYISI.Length; r++)
            {
                var s = O($"ayar.r{r}");
                var v = Panel($"ayar.r{r}.vurgu", form, s.x - 14, s.y, s.w + 28, s.h, Hx("#ff3c9e", 0.28f));
                Alan($"ayar.r{r}.alan", form, s.x - 14, s.y, s.w + 28, s.h, "ayar.satir", r - 1);
                if (System.Array.IndexOf(AYAR_CETVEL, r) >= 0)
                {
                    var c = O($"ayar.r{r}.cetvel");
                    Alan($"ayar.r{r}.cetvel", form, c.x, c.y - 8, c.w, c.h + 16, "ayar.cetvel", r - 1);
                    DokuResim($"ayar.r{r}.top", form, top, c.x - 13, c.y + c.h - 13, 26, 26, Color.white);
                    Yazi($"ayar.r{r}.deger");
                }
                for (int k = 1; k <= AYAR_KUTU_SAYISI[r - 1]; k++)
                {
                    var kb = O($"ayar.r{r}.k{k}");
                    YaziYap($"ayar.r{r}.k{k}.v", form, kb.x - 6, kb.y - 10, kb.w + 12, kb.h + 12, "Mansalva-Regular", 30, Hx("#1b2f8f"), TextAnchor.MiddleCenter, "✓");
                    Alan($"ayar.r{r}.k{k}.alan", form, kb.x - 4, kb.y - 6, 96, kb.h + 12, "ayar.kutu", (r - 1) * 10 + (k - 1));
                }
            }
            Dugme(Parca("ayar.kaydet"), "ayar.kaydet");
            Dugme(Parca("ayar.vazgec"), "ayar.vazgec");
            Parca("ayar.yan");
        }

        // ===================== Oyun sonu: ertesi günün gazetesi =====================
        static void SonKur(RectTransform kok)
        {
            var e = Ekran(kok, "son");
            ArkaPlan("son.arka", e);
            // Kaybedince kenarlarda polis çakarının kırmızısı ve mavisi
            var renk = Doku("PolisKenar", () =>
            {
                var t = new Texture2D(256, 1, TextureFormat.RGBA32, false);
                for (int x = 0; x < 256; x++)
                {
                    float u = x / 255f;
                    var c = u < 0.3f ? new Color(1, 0, 0, 0.22f * (1 - u / 0.3f)) : u > 0.7f ? new Color(0.12f, 0.31f, 1, 0.22f * ((u - 0.7f) / 0.3f)) : Color.clear;
                    t.SetPixel(x, 0, c);
                }
                t.Apply(); return t;
            });
            var tint = UI.Resim(e, renk, Color.white); tint.name = "son.polis"; UI.Gerdir(tint.rectTransform); DikeyTasir(tint.rectTransform);
            tint.rectTransform.SetSiblingIndex(1); B.Kaydet("son.polis", tint.gameObject);

            var gz = Parca("son.gazete");
            Yazi("son.tarih"); Yazi("son.spot");
            // Uzun manşet iki satıra sığsın diye küçülür
            var ms = Yazi("son.manset");
            ms.resizeTextForBestFit = true; ms.resizeTextMinSize = 64; ms.resizeTextMaxSize = ms.fontSize;
            ms.verticalOverflow = VerticalWrapMode.Truncate; ms.lineSpacing = 0.92f;
            // sağdaki yıldız mühürlerine değmesin
            float dar = 80;
            ms.rectTransform.sizeDelta -= new Vector2(dar, 0);
            ms.rectTransform.anchoredPosition -= new Vector2(dar / 2, 0);
            var sp = O("son.spot");
            Panel("son.spotCizgi", gz, sp.x, sp.y, 12, sp.h, Hx("#d4141c"));
            var f = O("son.foto");
            DokuResim("son.foto", gz, null, f.x, f.y, f.w, f.h, Color.white);
            Yazi("son.fotoAlti"); Yazi("son.harf");
            var y = O("son.yazi");
            Yazi("son.yazi", gz, "son.yazi1");
            Yazi("son.yazi", gz, "son.yazi2");
            var tb = O("son.tablo");
            Cerceve("son.tablo", gz, tb.x, tb.y, tb.w, tb.h, 3, Hx("#111111"));
            var bs = O("son.tablo.bas");
            Panel("son.tablo.basArka", gz, bs.x, bs.y, bs.w, bs.h, Hx("#111111"));
            Yazi("son.tablo.bas");
            for (int i = 1; i <= 7; i++)
            {
                var s = O("son.t" + i);
                Panel($"son.t{i}.cizgi", gz, s.x, s.y, s.w, 1, Hx("#999999"));
                Yazi($"son.t{i}.ad"); Yazi($"son.t{i}.d");
            }
            Yazi("son.kose.b"); Yazi("son.kose.p");
            for (int i = 1; i <= 3; i++)
            {
                var o = O("son.ym" + i);
                var c = Kutu($"son.ym{i}", gz, o.x, o.y, o.w, o.h, o.aci);
                var dolu = Parca("ortak.ymDolu", c, $"son.ym{i}.dolu", o.x, o.y, 0);
                var bos = Parca("ortak.ymBos", c, $"son.ym{i}.bos", o.x, o.y, 0);
                var t = YaziYap($"son.ym{i}.y", c, o.x, o.y, o.w, o.h, "BlackOpsOne-Regular", 17, Hx("#6a3df0"), TextAnchor.MiddleCenter, "");
                t.lineSpacing = 0.95f;
            }
            Parca("son.baskin", gz);
            Yazi("son.not");
            Dugme(Parca("son.tekrar"), "son.tekrar");
            Dugme(Parca("son.sema"), "son.sema");
            Dugme(Parca("son.sonraki"), "son.sonraki");
            Dugme(Parca("son.k.sema"), "son.sema");
            Dugme(Parca("son.k.tekrar"), "son.tekrar");
        }
    }
}
