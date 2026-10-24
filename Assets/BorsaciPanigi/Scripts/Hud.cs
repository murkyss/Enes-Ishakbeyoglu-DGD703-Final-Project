using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>Ekranın üstündeki arayüz: HUD, CRT filtresi, menü / duraklatma / oyun sonu (HTML'deki DOM katmanı).</summary>
    public static class Hud
    {
        static HudBaglanti B;
        static float altyaziZaman, bildirimT = 99;
        static readonly Dictionary<Text, string> onceki = new Dictionary<Text, string>();

        public static Action baslaTik, devamTik, tekrarTik;

        static Color H(string h, float a = 1) => UI.Hex(h, a);
        public static string Tus(string t) => $"<color=#ffcf4a><b>{t}</b></color>";

        static RectTransform Yerlestir(RectTransform r, Vector2 capa, Vector2 pivot, Vector2 konum, Vector2 boyut)
        {
            r.anchorMin = r.anchorMax = capa; r.pivot = pivot; r.anchoredPosition = konum; r.sizeDelta = boyut;
            return r;
        }

        static void Golge(Graphic g, Color renk, Vector2 mesafe)
        {
            var s = g.gameObject.AddComponent<Shadow>();
            s.effectColor = renk; s.effectDistance = mesafe;
        }

        static void Cizgi(Graphic g, Color renk)
        {
            var o = g.gameObject.AddComponent<Outline>();
            o.effectColor = renk; o.effectDistance = new Vector2(1, -1);
        }

        // ===================== Kurulum (sadece editör aracı çağırır) =====================

        /// <summary>Arayüz kanvasını ve EventSystem'i kurar. doku: üretilen dokuyu varlık olarak kaydeder.</summary>
        public static HudBaglanti Insa(Func<Texture2D, string, Texture2D> doku)
        {
            var go = new GameObject("Arayuz", typeof(RectTransform)) { layer = 5 };
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            sc.matchWidthOrHeight = 1;
            go.AddComponent<GraphicRaycaster>();
            var b = go.AddComponent<HudBaglanti>();
            var kok = (RectTransform)go.transform;

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();

            // Oyun görüntüsü (düşük çözünürlüklü RenderTexture, pikselli büyütülür) + CRT
            b.oyunGoruntu = UI.Resim(kok, null, Color.white); b.oyunGoruntu.name = "OyunGoruntusu"; UI.Gerdir(b.oyunGoruntu.rectTransform);
            b.alarmKatman = UI.Resim(kok, doku(UI.KoseKarartma(new Color(1, 0.08f, 0.04f), 0.45f, 0.75f), "AlarmKarartma"), new Color(1, 1, 1, 0));
            b.alarmKatman.name = "AlarmKatmani"; UI.Gerdir(b.alarmKatman.rectTransform);
            b.tarama = UI.Resim(kok, doku(UI.TaramaDokusu(0.16f), "Tarama_16"), Color.white); b.tarama.name = "CRT_Tarama"; UI.Gerdir(b.tarama.rectTransform);
            var karart = UI.Resim(kok, doku(UI.KoseKarartma(Color.black, 0.5f, 0.85f), "KoseKarartma"), Color.white);
            karart.name = "CRT_KoseKarartma"; UI.Gerdir(karart.rectTransform);

            B = b;
            HudKur(kok, doku);
            MenuKur(kok);
            DuraklatKur(kok);
            SonKur(kok);
            b.duraklat.SetActive(false);
            b.son.SetActive(false);
            b.hud.gameObject.SetActive(false);
            return b;
        }

        static void HudKur(RectTransform kok, Func<Texture2D, string, Texture2D> doku)
        {
            var b = B;
            b.hud = UI.Kutu(kok, "HUD"); UI.Gerdir(b.hud);
            var hud = b.hud;
            var orta = new Vector2(0.5f, 0.5f);

            b.noktaDoku = doku(UI.DaireDokusu(16, new Color(1, 1, 1, 0.75f), new Color(0, 0, 0, 0.6f), false), "NisangahNokta");
            b.cerceveDoku = doku(UI.CerceveDokusu(22, 2, H("#ffcf4a")), "NisangahCerceve");
            b.nisangah = UI.Resim(hud, b.noktaDoku, Color.white); b.nisangah.name = "Nisangah";
            Yerlestir(b.nisangah.rectTransform, orta, orta, Vector2.zero, new Vector2(6, 6));

            b.ipucu = UI.Yazi(hud, "", 15, Color.white, TextAnchor.UpperCenter, true); b.ipucu.name = "Ipucu";
            Yerlestir(b.ipucu.rectTransform, orta, new Vector2(0.5f, 1), new Vector2(0, -26), new Vector2(900, 30));
            Cizgi(b.ipucu, new Color(0, 0, 0, 0.9f));

            b.altyaziArka = UI.Panel(hud, new Color(0, 0, 0, 0.72f), "Altyazi");
            Yerlestir(b.altyaziArka.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -65), new Vector2(400, 34));
            b.altyaziYazi = UI.Yazi(b.altyaziArka.transform, "", 18, H("#fff7c2"), TextAnchor.MiddleCenter);
            Yerlestir(b.altyaziYazi.rectTransform, orta, orta, Vector2.zero, new Vector2(372, 30));
            b.altyaziArka.gameObject.SetActive(false);

            b.alarmArka = UI.Panel(hud, H("#ff4636"), "AlarmYazisi");
            Yerlestir(b.alarmArka.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(530, 34));
            b.alarmYazi = UI.Yazi(b.alarmArka.transform, "", 22, Color.white, TextAnchor.MiddleCenter, true);
            Yerlestir(b.alarmYazi.rectTransform, orta, orta, Vector2.zero, new Vector2(520, 30));
            b.alarmArka.gameObject.SetActive(false);

            b.bildirim = UI.Yazi(hud, "", 20, H("#6dff8a"), TextAnchor.MiddleCenter, true); b.bildirim.name = "Bildirim";
            Yerlestir(b.bildirim.rectTransform, new Vector2(0.5f, 1), orta, new Vector2(0, -257), new Vector2(900, 30));
            Golge(b.bildirim, new Color(0, 0, 0, 1), new Vector2(0, -2));

            b.suphe = UI.Yazi(hud, "MÜFETTİŞ ŞÜPHESİ\n<size=18><color=#ff4636><b>○○○</b></color></size>", 13, H("#d9d6c4"), TextAnchor.UpperRight);
            b.suphe.name = "Suphe";
            Yerlestir(b.suphe.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-18, -16), new Vector2(300, 50));
            Golge(b.suphe, Color.black, new Vector2(0, -1));

            // Pager (sol alt)
            var pager = UI.Panel(hud, H("#2b2f27"), "Pager");
            Yerlestir(pager.rectTransform, Vector2.zero, Vector2.zero, new Vector2(18, 18), new Vector2(236, 128));
            Golge(pager, H("#050604"), new Vector2(0, -4));
            var pi = UI.Panel(pager.transform, H("#12170f"), "Govde"); UI.SolUst(pi.rectTransform, 3, 3, 230, 122);
            var lcd = UI.Panel(pager.transform, H("#8fa36b"), "LCD"); UI.SolUst(lcd.rectTransform, 13, 13, 210, 88);
            var lc = lcd.transform; var lcdRenk = H("#17200d");
            b.pFiyat = UI.YaziNokta(lc, 8, 4, "$100.00", 26, lcdRenk, TextAnchor.UpperLeft, true); b.pFiyat.name = "Fiyat";
            b.pOk = UI.YaziNokta(lc, 202, 10, "▲", 18, lcdRenk, TextAnchor.UpperRight); b.pOk.name = "Ok";
            b.pBolge = UI.YaziNokta(lc, 8, 36, "ÇOK YAVAŞ", 12, lcdRenk, TextAnchor.UpperLeft, true); b.pBolge.name = "Bolge";
            var bar = UI.Panel(lc, lcdRenk, "Cubuk"); UI.SolUst(bar.rectTransform, 8, 53, 194, 9);
            var s1 = UI.Panel(lc, H("#3c6b2a"), "Yesil"); UI.SolUst(s1.rectTransform, 9, 54, 192 * 0.34f, 7);
            var s2 = UI.Panel(lc, H("#b28f1d"), "Sari"); UI.SolUst(s2.rectTransform, 9 + 192 * 0.34f, 54, 192 * 0.32f, 7);
            var s3 = UI.Panel(lc, H("#9a2a1c"), "Kirmizi"); UI.SolUst(s3.rectTransform, 9 + 192 * 0.66f, 54, 192 * 0.34f, 7);
            b.pIbre = UI.Panel(lc, H("#0b0f06"), "Ibre").rectTransform; UI.SolUst(b.pIbre, 9, 51, 3, 13);
            b.pSure = UI.YaziNokta(lc, 8, 69, "MESAİ 3:00", 12, lcdRenk, TextAnchor.UpperLeft); b.pSure.name = "Sure";
            b.pElektrik = UI.YaziNokta(lc, 202, 69, "", 12, lcdRenk, TextAnchor.UpperRight); b.pElektrik.name = "Elektrik";
            UI.YaziNokta(pager.transform, 118, 110, "BORSA-PAGER 9000", 9, H("#6c7362"), TextAnchor.MiddleCenter).name = "Marka";

            b.elde = UI.Yazi(hud, "", 13, H("#d9d6c4"), TextAnchor.LowerRight); b.elde.name = "Elde";
            b.elde.lineSpacing = 1.25f;
            Yerlestir(b.elde.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-18, 18), new Vector2(500, 80));
            Golge(b.elde, Color.black, new Vector2(0, -1));
        }

        // ---------- Terminal görünümlü paneller ----------
        static RectTransform Terminal(RectTransform kok, string ad, out GameObject ekran)
        {
            var e = UI.Panel(kok, new Color(0.012f, 0.04f, 0.02f, 0.93f), ad);
            UI.Gerdir(e.rectTransform);
            e.raycastTarget = true;
            ekran = e.gameObject;
            var kenar = UI.Panel(e.transform, H("#1d5a2c"), "Kenar");
            Yerlestir(kenar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720, 400));
            var kv = kenar.gameObject.AddComponent<VerticalLayoutGroup>();
            kv.padding = new RectOffset(2, 2, 2, 2);
            kv.childControlWidth = true; kv.childControlHeight = true; kv.childForceExpandWidth = true; kv.childForceExpandHeight = false;
            kenar.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var ic = UI.Panel(kenar.transform, new Color(1 / 255f, 10 / 255f, 4 / 255f, 0.97f), "Ic");
            var v = ic.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(32, 32, 28, 28);
            v.spacing = 10;
            v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return ic.rectTransform;
        }

        static Text Paragraf(Transform p, string metin, int boyut, Color renk, bool kalin = false)
        {
            var t = UI.Yazi(p, metin, boyut, renk, TextAnchor.UpperLeft, kalin);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.lineSpacing = 1.1f;
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(80 / 255f, 1, 120 / 255f, 0.12f);
            return t;
        }

        static RectTransform Tablo(Transform p)
        {
            var r = UI.Kutu(p, "Tablo");
            var v = r.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 2; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.padding = new RectOffset(0, 0, 4, 6);
            return r;
        }

        static void Satir(Transform tablo, string etiket, string deger, float etiketGenislik)
        {
            var r = UI.Kutu(tablo, "Satir");
            var h = r.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 16; h.childControlWidth = true; h.childControlHeight = true; h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            var a = Paragraf(r, etiket, 14, H("#ffcf4a"));
            var la = a.gameObject.AddComponent<LayoutElement>();
            la.minWidth = la.preferredWidth = etiketGenislik; la.flexibleWidth = 0;
            var b = Paragraf(r, deger, 14, H("#c6ffd2"));
            var lb = b.gameObject.AddComponent<LayoutElement>();
            lb.minWidth = 0; lb.preferredWidth = 1; lb.flexibleWidth = 1;
        }

        static Button Dugme(Transform p, string metin)
        {
            var satir = UI.Kutu(p, "DugmeSatiri");
            var h = satir.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.childControlWidth = true; h.childControlHeight = true; h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            h.padding = new RectOffset(0, 0, 8, 0);
            var im = UI.Panel(satir, H("#6dff8a"), "Dugme");
            im.raycastTarget = true;
            var hl = im.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(22, 22, 12, 12);
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
            UI.Yazi(im.transform, metin, 18, H("#021006"), TextAnchor.MiddleCenter, true);
            var b = im.gameObject.AddComponent<Button>();
            var cb = b.colors; cb.highlightedColor = new Color(0.75f, 1, 0.82f); cb.pressedColor = new Color(0.6f, 0.85f, 0.65f); b.colors = cb;
            return b;
        }

        static void MenuKur(RectTransform kok)
        {
            var ic = Terminal(kok, "Menu", out B.menu);
            Paragraf(ic, "BORSACI PANİĞİ", 58, H("#b8ffc8"), true);
            B.menuAlt = Paragraf(ic, "HİSSELERİ ÇÖKERT!_", 22, H("#ffcf4a"), true);
            Paragraf(ic, "1999. CEO paraları alıp kaçtı, ihale sana kaldı. Kapıda müfettişler var. Mesai bitmeden <b>İFLS</b> hissesini <b>$100</b>'dan <b>$0</b>'a indir.", 15, H("#a9f5bb"));
            Paragraf(ic, "Ama kontrollü indir: çok hızlı düşerse Mali Polis “manipülasyon” der ve 10 saniyede kapıyı kırar. Çok yavaş düşerse mesai biter, tutuklanırsın.", 15, H("#a9f5bb"));
            var tb = Tablo(ic);
            Satir(tb, "WASD", "yürü · Shift koş · fareyle bak", 80);
            Satir(tb, "E", "al / kullan / telefonu aç", 80);
            Satir(tb, "SOL TIK", "fırlat · klavyeyi yumrukla · anahtarla vur", 80);
            Satir(tb, "Q", "elindekini bırak", 80);
            Satir(tb, "F", "el feneri · M ses", 80);
            Satir(tb, "SABOTAJ", "dosyaları öğütücüye at · bilgisayarda sahte haber bas · damacanayı sunuculara fırlat", 80);
            Satir(tb, "FREN", "alarmda kırmızı telefonu aç · terminalden hisse geri alımı", 80);
            B.baslaDugme = Dugme(ic, "MESAİYE BAŞLA ▸");
            Paragraf(ic, "Klavye + fare gerekir. Ses açık oynayın. Esc: duraklat.", 12, H("#5fae74"));
        }

        static void DuraklatKur(RectTransform kok)
        {
            var ic = Terminal(kok, "Duraklat", out B.duraklat);
            Paragraf(ic, "DURAKLATILDI", 22, H("#ffcf4a"), true);
            Paragraf(ic, "Müfettişler de çay molasında. Devam etmek için tıkla.", 15, H("#a9f5bb"));
            B.devamDugme = Dugme(ic, "DEVAM ▸");
        }

        static void SonKur(RectTransform kok)
        {
            var ic = Terminal(kok, "Son", out B.son);
            B.sonBaslik = Paragraf(ic, "RESMİ İFLAS İLAN EDİLDİ", 58, H("#b8ffc8"), true);
            B.sonAlt = Paragraf(ic, "KONTROLLÜ ÇÖKÜŞ USTASI", 22, H("#ffcf4a"), true);
            B.sonMetin = Paragraf(ic, "", 15, H("#a9f5bb"));
            B.sonTablo = Tablo(ic);
            B.tekrarDugme = Dugme(ic, "TEKRAR DENE ▸");
        }

        // ===================== Oyun sırasında =====================

        public static void Bagla(HudBaglanti b)
        {
            B = b;
            onceki.Clear();
            altyaziZaman = 0; bildirimT = 99;
            foreach (var t in b.GetComponentsInChildren<Text>(true)) t.font = UI.Font;
            b.baslaDugme.onClick.AddListener(() => baslaTik?.Invoke());
            b.devamDugme.onClick.AddListener(() => devamTik?.Invoke());
            b.tekrarDugme.onClick.AddListener(() => tekrarTik?.Invoke());
            Goster("menu");
        }

        public static void OyunGoruntusu(Texture rt) { if (B != null) B.oyunGoruntu.texture = rt; }

        /// <summary>"menu", "oyun", "duraklat", "son"</summary>
        public static void Goster(string ekran)
        {
            B.menu.SetActive(ekran == "menu");
            B.duraklat.SetActive(ekran == "duraklat");
            B.son.SetActive(ekran == "son");
            B.hud.gameObject.SetActive(ekran == "oyun");
            if (ekran != "oyun") B.alarmKatman.color = new Color(1, 1, 1, 0);
        }

        public static void SonEkrani(bool kazandi, string baslik, string alt, string metin, (string, string)[] tablo)
        {
            B.sonBaslik.text = baslik;
            B.sonBaslik.color = kazandi ? H("#b8ffc8") : H("#ff8a7a");
            B.sonAlt.text = alt;
            B.sonMetin.text = metin;
            for (int i = B.sonTablo.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(B.sonTablo.GetChild(i).gameObject);
            foreach (var (a, b) in tablo) Satir(B.sonTablo, a, b, 170);
            Goster("son");
        }

        public static void Altyazi(string metin, string kim = "", float sure = 3)
        {
            var y = B.altyaziYazi;
            y.text = (kim != "" ? $"<color=#ffcf4a><b>{kim}:</b></color> " : "") + metin;
            // genişlik: tek satır genişliği, en fazla 760; yükseklik sarılmış metne göre
            y.horizontalOverflow = HorizontalWrapMode.Overflow;
            float w = Mathf.Min(732, y.preferredWidth + 2);
            y.horizontalOverflow = HorizontalWrapMode.Wrap;
            y.rectTransform.sizeDelta = new Vector2(w, 30);
            float h = y.preferredHeight;
            y.rectTransform.sizeDelta = new Vector2(w, h);
            B.altyaziArka.rectTransform.sizeDelta = new Vector2(w + 28, h + 12);
            B.altyaziArka.gameObject.SetActive(true);
            altyaziZaman = sure;
        }

        public static void Bildir(string yazi, bool kirmizi = false)
        {
            B.bildirim.text = yazi;
            B.bildirim.color = kirmizi ? H("#ff6a5a") : H("#6dff8a");
            bildirimT = 0;
        }

        static void Yaz(Text t, string deger)
        {
            if (onceki.TryGetValue(t, out var e) && e == deger) return;
            onceki[t] = deger;
            t.text = deger;
        }

        /// <summary>Oyun sırasında her kare.</summary>
        public static void Guncelle(OyunDurumu o, Ayarlar A, string hedefIpucu, bool hedefVar, float dt, float t)
        {
            float s = o.Hiz(A);
            string bolge = o.Bolge(A, s);
            Yaz(B.pFiyat, "$" + Ekranlar.F2(o.fiyat));
            Yaz(B.pOk, s > 0.05f ? "▼" : s < -0.05f ? "▲" : "■");
            Yaz(B.pBolge, Ekranlar.BOLGE_AD[bolge] + (o.alarm ? $" · POLİS {Mathf.CeilToInt(o.alarmSayac)}" : ""));
            UI.SolUst(B.pIbre, 9 + (Mathf.Clamp(s, -1, 3) + 1) / 4 * 192 - 1, 51, 3, 13);
            Yaz(B.pSure, "MESAİ " + Ekranlar.ZamanYaz(A.sure - o.gecen));
            Yaz(B.pElektrik, o.elektrik ? "" : "ELEKTRİK YOK");
            Yaz(B.suphe, "MÜFETTİŞ ŞÜPHESİ\n<size=18><color=#ff4636><b>" + new string('●', o.supheler) + new string('○', Mathf.Max(0, A.supheMax - o.supheler)) + "</b></color></size>");

            Yaz(B.ipucu, hedefIpucu ?? "");
            B.nisangah.texture = hedefVar ? B.cerceveDoku : B.noktaDoku;
            B.nisangah.rectTransform.sizeDelta = hedefVar ? new Vector2(22, 22) : new Vector2(6, 6);

            var e = o.elde;
            Yaz(B.elde, e != null ? $"ELİNDE\n<size=16><color=#ffcf4a><b>{e.t.ad}</b></color></size>\n" +
                (e.tip == "anahtar" ? "[Sol tık] vur · [Q] bırak" : "[Sol tık] fırlat · [Q / E] bırak") : "");

            B.alarmArka.gameObject.SetActive(o.alarm);
            if (o.alarm) Yaz(B.alarmYazi, $"⚠ MANİPÜLASYON ALARMI · POLİS {Mathf.CeilToInt(o.alarmSayac)} SN");
            B.alarmKatman.color = new Color(1, 1, 1, o.alarm ? 0.35f + 0.35f * Mathf.Sin(t * 9) : 0);

            if (altyaziZaman > 0) { altyaziZaman -= dt; if (altyaziZaman <= 0) B.altyaziArka.gameObject.SetActive(false); }
        }

        /// <summary>Her durumda her kare (CRT çizgileri, yanıp sönen imleç, bildirim animasyonu).</summary>
        public static void Cerceve(float dt, float t)
        {
            if (B == null) return;
            B.tarama.uvRect = new Rect(0, 0, 1, Screen.height / 3f);
            if (B.menu.activeSelf) B.menuAlt.text = "HİSSELERİ ÇÖKERT!" + (Mathf.FloorToInt(t * 2) % 2 == 0 ? "_" : " ");

            // bildirim: 0-%12 belirir ve yükselir, %70'e kadar kalır, sonra yukarı kayarak söner (1.4 sn)
            bildirimT += dt;
            float k = bildirimT / 1.4f;
            float a, y;
            if (k < 0.12f) { a = k / 0.12f; y = Mathf.Lerp(10, 0, k / 0.12f); } // y: aşağı pozitif (CSS gibi)
            else if (k < 0.7f) { a = 1; y = -(k - 0.12f) / 0.88f * 24; }
            else if (k < 1) { a = 1 - (k - 0.7f) / 0.3f; y = -(k - 0.12f) / 0.88f * 24; }
            else { a = 0; y = 0; }
            var c = B.bildirim.color; c.a = a; B.bildirim.color = c;
            B.bildirim.rectTransform.anchoredPosition = new Vector2(0, -257 - y);
        }
    }
}
