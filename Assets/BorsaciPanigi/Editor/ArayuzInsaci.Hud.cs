using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi.EditorAraclari
{
    public static partial class ArayuzInsaci
    {
        const int AZAMI_SUPHE = 5;

        // ===================== Oyun içi (HUD) + olay efektleri =====================
        static void HudKur(RectTransform kok)
        {
            var e = Ekran(kok, "oyun");
            // Olay katmanları HUD'un altında (ekranı kaplayan ışıklar), üst şeritler HUD'un üstünde
            var olayAlt = Tam("olay.alt", e);
            PolisIsiklari(olayAlt);
            DokuResim("olay.flas", olayAlt, Varlik.Png(UI.KoseKarartma(new Color(1, 0.08f, 0.08f), 0.35f, 0.9f), "AlarmKarartma"), 0, 0, W, H, new Color(1, 1, 1, 0));
            UI.Gerdir(B.R("olay.flas"));

            // Hedef çerçevesi ve istem (oyunda nesnenin yanına taşınır)
            var hk = Kutu("hud.hedef", e, 0, 0, 120, 120);
            for (int i = 0; i < 4; i++)
            {
                bool sag = i % 2 == 1, alt = i >= 2;
                var k = Kutu("hud.hedef.k" + i, hk, 0, 0, 22, 22, 0, true);
                k.anchorMin = k.anchorMax = new Vector2(sag ? 1 : 0, alt ? 0 : 1);
                k.pivot = k.anchorMin;
                k.anchoredPosition = Vector2.zero;
                Panel("y", k, 0, 0, 22, 4, Color.white, 0, false).rectTransform.anchoredPosition = new Vector2(11, alt ? -20 : -2);
                Panel("d", k, 0, 0, 4, 22, Color.white, 0, false).rectTransform.anchoredPosition = new Vector2(sag ? 20 : 2, -11);
                foreach (var g in k.GetComponentsInChildren<Image>()) g.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.8f);
            }
            var ist = O("hud.istem");
            var istem = Kutu("hud.istem", e, ist.x, ist.y, 700, ist.h);
            var it = O("hud.istem.tus");
            Tus("hud.istem.tus", istem, it.x, it.y, it.h, "E", 24);
            var ey = Yazi("hud.istem.eylem", istem);
            ey.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -2);
            ey.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            var ns = Yazi("hud.istem.nesne", istem, null, 0, 0, "SAHTE HABER");
            ns.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -2);
            var ni = O("hud.nisan");
            var nisan = Panel("hud.nisan", e, W / 2 - 3, H / 2 - 3, 6, 6, Color.white);
            nisan.gameObject.AddComponent<Outline>().effectColor = Color.black;

            // Görev notu (sol üst)
            Parca("hud.gorev");
            for (int i = 1; i <= 3; i++)
            {
                var s = O("hud.g" + i);
                Yazi($"hud.g{i}.ad"); Yazi($"hud.g{i}.d");
                Panel($"hud.g{i}.cizgi", kap["hud.gorev"], s.x, s.y + s.h / 2, s.w, 2, new Color(0.1f, 0.1f, 0.1f, 0.8f));
            }

            // Müfettiş şüphesi (sağ üst)
            var sb = Yazi("hud.supheBas");
            sb.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -2);
            var d1 = O("hud.dsyDolu");
            var sup = Kutu("hud.suphe", e, d1.x - 400, d1.y, 400 + d1.w, d1.h);
            for (int i = 0; i < AZAMI_SUPHE; i++)
            {
                var slot = Kutu("hud.dsy" + i, sup, d1.x, d1.y, d1.w, d1.h);
                Parca("hud.dsyBos", slot, $"hud.dsy{i}.bos", d1.x, d1.y, 0);
                Parca("hud.dsyDolu", slot, $"hud.dsy{i}.dolu", d1.x, d1.y, 0);
            }
            Parca("hud.tedbir"); Yazi("hud.tedbir.b"); Yazi("hud.tedbir.s");
            var tl = O("hud.telsiz");
            var tels = Panel("hud.telsiz", e, tl.x, tl.y, tl.w, tl.h, Hx("#0b0b0b"));
            Cerceve("hud.telsiz.cerceve", tels.rectTransform, tl.x, tl.y, tl.w, tl.h, 2, Hx("#333333"));
            var led = O("hud.telsiz.led");
            DokuResim("hud.telsiz.led", tels.rectTransform, Doku("Led", () => DaireUret(32, Color.white, Color.white, 0)), led.x - 4, led.y - 4, led.w + 8, led.h + 8, Hx("#ffcf1a"));
            Yazi("hud.telsiz.yazi", tels.rectTransform);

            // Altyazı (alt orta)
            var ay = O("hud.altyazi");
            var alty = Kutu("hud.altyazi", e, W / 2 - 600, ay.y, 1200, ay.h);
            var km = O("hud.altyazi.kim");
            Panel("hud.altyazi.kimArka", alty, km.x, km.y, km.w, km.h, Hx("#ff1e1e"));
            Yazi("hud.altyazi.kim", alty);
            var sz = O("hud.altyazi.soz");
            Panel("hud.altyazi.sozArka", alty, sz.x, sz.y, sz.w, sz.h, new Color(0.03f, 0.03f, 0.03f, 0.86f));
            Yazi("hud.altyazi.soz", alty);
            alty.gameObject.AddComponent<Shadow>();

            // Fişler (pager'dan çıkan bildirimler)
            for (int i = 1; i <= 2; i++)
            {
                var f = O("hud.fis" + i);
                var fis = Kutu("hud.fis" + i, e, f.x, f.y, 420, f.h);
                var im = Dilimli($"hud.fis{i}.kagit", fis, "ortak.fis", f.x - 64, f.y - 64, 420 + 128, f.h + 128);
                im.type = Image.Type.Tiled;
                var fy = O("hud.fis2.yazi");
                YaziYap($"hud.fis{i}.yazi", fis, f.x + 14, f.y, 400, f.h, "Handjet-SemiBold", i == 1 ? 27 : 30, Hx("#1a1a1a"), TextAnchor.MiddleLeft, "▼ SAHTE HABER YAYILDI");
            }

            // Pager (sol alt)
            var pager = Parca("hud.pager");
            var lcd = Parca("hud.lcd");
            Yazi("hud.kod"); Yazi("hud.fiyat"); Yazi("hud.ok");
            var gr = O("hud.grafik");
            var gk = Kutu("hud.grafik", lcd, gr.x, gr.y, gr.w, gr.h);
            var sekil = gk.gameObject.AddComponent<UISekil>(); sekil.H = gr.h; sekil.raycastTarget = false;
            Parca("hud.bolgeSerit"); Parca("hud.ibre");
            Yazi("hud.bolgeAd"); Yazi("hud.hiz"); Yazi("hud.mesai"); Yazi("hud.durum");
            var dn = O("ortak.dondu");
            var dondu = Parca("ortak.dondu", e, "olay.dondu", 160, 830, -6);

            // Elindeki eşya: delil etiketi (sağ alt)
            var elde = Parca("hud.elde");
            Yazi("hud.elde.ad");
            var t = O("hud.elde.t");
            // Tuş + eylem + tuş + eylem (tuş genişliği Tus() ile aynı hesap)
            float tw1 = Mathf.Max(28, 16 * 0.62f * 7 + 16 * 0.8f), tw2 = 28;
            float x = t.ix;
            Tus("hud.elde.tus1", elde, x, t.iy, 28, "Sol tık", 16); x += tw1 + 8;
            YaziYap("hud.elde.e1", elde, x, t.iy, 90, 28, "BitcountSingle-Regular", 18, Hx("#2a2010"), TextAnchor.MiddleLeft, "fırlat"); x += 84;
            Tus("hud.elde.tus2", elde, x, t.iy, 28, "Q", 16); x += tw2 + 8;
            YaziYap("hud.elde.e2", elde, x, t.iy, 90, 28, "BitcountSingle-Regular", 18, Hx("#2a2010"), TextAnchor.MiddleLeft, "bırak");
            Parca("hud.kacak");

            // Üst şeritler ve olay kutuları
            var olay = Tam("olay.ust", e);
            Siren(olay); DevreKesici(olay); Kesinti(olay); Modem(olay); SonDakika(olay); SpkYazisi(olay);

            // Köşelere bağla (farklı ekran oranında köşede kalsınlar), sonra HUD kökünü ekrana yay
            foreach (RectTransform c in e)
                if (c.anchorMin == c.anchorMax) KoseyeBagla(c);
            UI.Gerdir(e);
            B.R("hud.hedef").anchorMin = B.R("hud.hedef").anchorMax = Vector2.zero;
            B.R("hud.istem").anchorMin = B.R("hud.istem").anchorMax = Vector2.zero;
        }

        static void PolisIsiklari(RectTransform p)
        {
            Texture2D Yan(bool sol, Color c) => Doku(sol ? "PolisSol" : "PolisSag", () =>
            {
                const int n = 128;
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float u = (x + 0.5f) / n, v = (y + 0.5f) / n;
                        float dx = (sol ? u : 1 - u) / 0.45f, dy = (v - 0.5f) / 0.8f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        t.SetPixel(x, y, new Color(c.r, c.g, c.b, c.a * Mathf.Clamp01(1 - d / 0.7f)));
                    }
                t.Apply(); return t;
            });
            var s = DokuResim("olay.polisSol", p, Yan(true, new Color(1, 0.08f, 0.08f, 0.75f)), 0, 0, W, H, new Color(1, 1, 1, 0));
            UI.Gerdir(s.rectTransform);
            var g = DokuResim("olay.polisSag", p, Yan(false, new Color(0.12f, 0.35f, 1, 0.7f)), 0, 0, W, H, new Color(1, 1, 1, 0));
            UI.Gerdir(g.rectTransform);
        }

        /// <summary>Üst kenara yayılan şerit (ekran genişliği değişse de tam kaplar).</summary>
        static RectTransform UstSerit(string ad, RectTransform p, float y, float h, Color renk)
        {
            var im = Panel(ad, p, 0, y, W, h, renk);
            var r = im.rectTransform;
            r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1);
            r.pivot = new Vector2(0.5f, 1);
            r.offsetMin = new Vector2(0, -(y + h)); r.offsetMax = new Vector2(0, -y);
            return r;
        }

        static void Siren(RectTransform p)
        {
            var s = UstSerit("olay.siren", p, 0, 176, Hx("#c80d12"));
            var ic = Kutu("olay.siren.ic", s, 0, 0, W, 176);
            ic.anchorMin = ic.anchorMax = ic.pivot = new Vector2(0.5f, 0.5f); ic.anchoredPosition = Vector2.zero;
            orijin[ic] = Vector2.zero;
            var lamba = Parca("ortak.lamba", ic, "olay.lamba", 40, 46, 0);
            YaziYap("olay.siren.b", ic, 154, 26, 1300, 84, "SofiaSansExtraCondensed-Black", 76, Color.white, TextAnchor.MiddleLeft, "MANİPÜLASYON ALARMI");
            YaziYap("olay.siren.s", ic, 156, 108, 1300, 34, "BitcountSingle-Regular", 26, Color.white, TextAnchor.MiddleLeft, "Kırmızı telefonu aç ya da çöküşü yavaşlat!");
            Panel("olay.siren.kutu", ic, W - 40 - 150, 18, 150, 140, Color.white);
            YaziYap("olay.siren.say", ic, W - 40 - 150, 22, 150, 100, "BlackOpsOne-Regular", 96, Hx("#c80d12"), TextAnchor.MiddleCenter, "8");
            YaziYap("olay.siren.k", ic, W - 40 - 150, 122, 150, 28, "SofiaSansExtraCondensed-Black", 22, Color.black, TextAnchor.MiddleCenter, "POLİS GELİYOR");
            s.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -10);
        }

        static void DevreKesici(RectTransform p)
        {
            var serit = Doku("TehlikeSeridi", () =>
            {
                const int n = 64;
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                        t.SetPixel(x, y, ((x + y) % n) < n / 2 ? UI.Hex("#ffd400") : UI.Hex("#111111"));
                t.Apply(); return t;
            }, true);
            var kap = Kutu("olay.devre", p, -60, 40, W + 120, 170, -2);
            kap.anchorMin = kap.anchorMax = new Vector2(0.5f, 1); kap.anchoredPosition = new Vector2(0, -125);
            orijin[kap] = new Vector2(-60, 40);
            var ri = DokuResim("olay.devre.serit", kap, serit, -60, 40, W + 120, 170, Color.white);
            ri.uvRect = new Rect(0, 0, (W + 120) / 92f, 170 / 92f);
            Panel("olay.devre.kutu", kap, W / 2 - 400, 58, 640, 134, Hx("#111111"));
            YaziYap("olay.devre.b", kap, W / 2 - 400, 64, 640, 76, "SofiaSansExtraCondensed-Black", 70, Hx("#ffd400"), TextAnchor.MiddleCenter, "İŞLEMLER DURDURULDU");
            YaziYap("olay.devre.s", kap, W / 2 - 400, 144, 640, 34, "BitcountSingle-Regular", 24, Color.white, TextAnchor.MiddleCenter, "devre kesici — hissen dondu, mesai akıyor");
            DokuResim("olay.devre.daire", kap, Doku("DevreDaire", () => DaireUret(160, UI.Hex("#ffd400"), UI.Hex("#111111"), 9)), W / 2 + 270, 50, 150, 150, Color.white);
            YaziYap("olay.devre.say", kap, W / 2 + 270, 50, 150, 150, "BlackOpsOne-Regular", 100, Hx("#111111"), TextAnchor.MiddleCenter, "6");
        }

        static void Kesinti(RectTransform p)
        {
            var k = Panel("olay.kesinti", p, W / 2 - 330, 40, 660, 118, Color.black).rectTransform;
            k.anchorMin = k.anchorMax = new Vector2(0.5f, 1); k.anchoredPosition = new Vector2(0, -99);
            orijin[k] = new Vector2(W / 2 - 330, 40);
            Cerceve("olay.kesinti.cerceve", k, W / 2 - 330, 40, 660, 118, 3, Color.white);
            YaziYap("olay.kesinti.b", k, W / 2 - 330, 50, 660, 66, "SofiaSansExtraCondensed-Black", 60, Color.white, TextAnchor.MiddleCenter, "ELEKTRİK YOK");
            YaziYap("olay.kesinti.s", k, W / 2 - 330, 116, 660, 32, "BitcountSingle-Regular", 24, Hx("#ffd400"), TextAnchor.MiddleCenter, "planlı kesinti — 10 sn");
            for (int i = 0; i < 2; i++)
            {
                var c = UstSerit("olay.titre" + i, p, 520 + i * 180, 3, new Color(1, 1, 1, 0.35f));
            }
        }

        static void Modem(RectTransform p)
        {
            var m = Panel("olay.modem", p, 560, 160, 800, 260, Hx("#0a1aa6")).rectTransform;
            m.anchorMin = m.anchorMax = new Vector2(0.5f, 1); m.anchoredPosition = new Vector2(0, -290);
            orijin[m] = new Vector2(560, 160);
            Panel("olay.modem.golge", p, 576, 176, 800, 260, new Color(0, 0, 0, 0.6f)).transform.SetSiblingIndex(m.GetSiblingIndex());
            var golge = B.R("olay.modem.golge");
            golge.anchorMin = golge.anchorMax = new Vector2(0.5f, 1); golge.anchoredPosition = new Vector2(16, -306);
            Cerceve("olay.modem.c1", m, 560, 160, 800, 260, 2, Hx("#55ffff"));
            Cerceve("olay.modem.c2", m, 564, 164, 792, 252, 2, Hx("#55ffff"));
            Panel("olay.modem.bar", m, 566, 166, 788, 48, Hx("#ff5555"));
            YaziYap("olay.modem.baslik", m, 584, 166, 700, 48, "BitcountSingle-SemiBold", 30, Color.white, TextAnchor.MiddleLeft, "■ HAT KOPTU");
            var t = YaziYap("olay.modem.yazi", m, 586, 226, 750, 180, "BitcountSingle-Regular", 28, Hx("#eeeeee"), TextAnchor.UpperLeft, "");
            t.lineSpacing = 1.15f;
        }

        static void SonDakika(RectTransform p)
        {
            var s = UstSerit("olay.tv", p, 70, 110, Hx("#f4f4f0"));
            var ic = Kutu("olay.tv.ic", s, 0, 70, W, 110);
            ic.anchorMin = Vector2.zero; ic.anchorMax = Vector2.one; ic.offsetMin = ic.offsetMax = Vector2.zero;
            var k = Panel("olay.tv.k", ic, 0, 70, 330, 110, Hx("#d4141c")).rectTransform;
            k.anchorMin = k.anchorMax = k.pivot = new Vector2(0, 0.5f); k.anchoredPosition = Vector2.zero;
            YaziYap("olay.tv.kYazi", k, 0, 70, 330, 110, "SofiaSansExtraCondensed-BlackItalic", 66, Color.white, TextAnchor.MiddleCenter, "SON DAKİKA");
            var saat = Panel("olay.tv.saatArka", ic, W - 140, 70, 140, 110, Hx("#0a1aa6")).rectTransform;
            saat.anchorMin = saat.anchorMax = saat.pivot = new Vector2(1, 0.5f); saat.anchoredPosition = Vector2.zero;
            YaziYap("olay.tv.saat", saat, W - 140, 70, 140, 110, "Jersey15-Regular", 54, Color.white, TextAnchor.MiddleCenter, "17:59");
            var bant = Kutu("olay.tv.bant", ic, 356, 70, W - 520, 110);
            bant.anchorMin = new Vector2(0, 0); bant.anchorMax = new Vector2(1, 1); bant.offsetMin = new Vector2(356, 0); bant.offsetMax = new Vector2(-150, 0);
            bant.gameObject.AddComponent<RectMask2D>();
            var y = YaziYap("olay.tv.yazi", bant, 356, 70, 2400, 110, "SofiaSansExtraCondensed-Black", 50, Hx("#111111"), TextAnchor.MiddleLeft, "");
            y.rectTransform.anchorMin = y.rectTransform.anchorMax = y.rectTransform.pivot = new Vector2(0, 0.5f);
            y.rectTransform.anchoredPosition = Vector2.zero;
            s.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -10);
        }

        static void SpkYazisi(RectTransform p)
        {
            var mk = O("ortak.mektup");
            var m = Parca("ortak.mektup", p, "olay.mektup", 110, 210, 3);
            m.anchorMin = m.anchorMax = new Vector2(0, 0.5f); m.anchoredPosition = new Vector2(110 + mk.w / 2, H / 2 - (210 + mk.h / 2));
            YaziYap("olay.mektup.h", m, 110 + 34, 210 + 96, 532, 56, "SofiaSansExtraCondensed-Black", 50, Hx("#111111"), TextAnchor.MiddleLeft, "TEK FİYAT");
            var t = YaziYap("olay.mektup.p", m, 110 + 34, 210 + 156, 532, 120, "Tinos-Regular", 23, Hx("#111111"), TextAnchor.UpperLeft, "");
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            var dk = Kutu("olay.mektup.damga", m, 110 + 360, 210 + 262, 210, 50, -10);
            Cerceve("olay.mektup.damgaC", dk, 110 + 360, 210 + 262, 210, 50, 4, Hx("#4a2c9e", 0.9f));
            YaziYap("olay.mektup.damgaY", dk, 110 + 360, 210 + 262, 210, 50, "BlackOpsOne-Regular", 30, Hx("#4a2c9e", 0.9f), TextAnchor.MiddleCenter, "TEDBİR 2/3");
        }

        // ===================== Kazanma / kaybetme geçişi =====================
        static void GecisKur(RectTransform kok)
        {
            var e = Ekran(kok, "gecis");
            var sol = Panel("gecis.kirmizi", e, 0, 0, W / 2, H, new Color(1, 0, 0, 0.65f));
            sol.rectTransform.anchorMin = Vector2.zero; sol.rectTransform.anchorMax = new Vector2(0.5f, 1); sol.rectTransform.offsetMin = sol.rectTransform.offsetMax = Vector2.zero;
            var sag = Panel("gecis.mavi", e, W / 2, 0, W / 2, H, new Color(0.08f, 0.27f, 1, 0.65f));
            sag.rectTransform.anchorMin = new Vector2(0.5f, 0); sag.rectTransform.anchorMax = Vector2.one; sag.rectTransform.offsetMin = sag.rectTransform.offsetMax = Vector2.zero;
            var bk = Kutu("gecis.baskin", e, 0, 380, W, 300, -4);
            var b1 = YaziYap("gecis.baskin.b", bk, 0, 380, W, 210, "BlackOpsOne-Regular", 190, Color.white, TextAnchor.MiddleCenter, "MALİ POLİS!");
            b1.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(10, -10);
            b1.GetComponent<Shadow>().effectColor = Color.black;
            var b2 = YaziYap("gecis.baskin.s", bk, 0, 600, W, 64, "SofiaSansExtraCondensed-Black", 56, Color.white, TextAnchor.MiddleCenter, "ÇÖKÜŞ FAZLA HIZLIYDI — KİMSE KIPIRDAMASIN");
            b2.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(4, -4);
            b2.GetComponent<Shadow>().effectColor = Color.black;
            var ifl = O("ortak.iflas");
            var damga = Parca("ortak.iflas", e, "gecis.iflas", W / 2 - ifl.w / 2, H / 2 - ifl.h / 2, -11);
            Yazi("ortak.iflas.alt", damga, "gecis.iflas.alt", W / 2 - ifl.w / 2 - ifl.x, H / 2 - ifl.h / 2 - ifl.y);
            var dm = Kutu("gecis.damga", e, W / 2 - 500, H / 2 - 120, 1000, 240, -9);
            var im = dm.gameObject.AddComponent<Image>(); im.preserveAspect = true; im.raycastTarget = false;
            B.Kaydet("gecis.damgaResim", dm.gameObject);
        }
    }
}
