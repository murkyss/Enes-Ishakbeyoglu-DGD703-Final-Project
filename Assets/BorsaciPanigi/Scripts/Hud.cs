using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>Oyun sonu gazetesi için bilgiler (Oyun.OyunBitti doldurur).</summary>
    public class SonBilgi
    {
        public bool kazandi, sonrakiVar, final;
        public string neden = "", manset = "", spot = "", metin = "", analistBaslik = "", analistSoz = "", not = "";
        public bool[] yildizlar = new bool[3];
        public string[] yildizEtiket = { "", "", "" };
        public (string, string)[] tablo = new (string, string)[0];
        public BolumVerisi bolum;
    }

    /// <summary>
    /// Arayüz: ana menü, holding şeması, faks, HUD ve olaylar, duraklatma, ayarlar, oyun sonu gazetesi.
    /// Görünüm Resources/Arayuz.prefab'da (Borsacı Paniği → Arayüzü Kur, tasarım: Tasarim/html); burası içerik ve davranış.
    /// </summary>
    public static partial class Hud
    {
        static ArayuzBaglanti B;
        public static Action baslaTik, devamTik, tekrarTik, faksBaslaTik, semaTik, sonrakiTik, anaMenuTik;
        public static Action<int> bolumTik;

        /// <summary>"ana", "sema", "faks", "oyun", "duraklat", "ayar", "gecis", "son"</summary>
        public static string Ekran { get; private set; } = "";
        static int gosterKare = -1;
        static readonly CultureInfo TR = new CultureInfo("tr-TR");
<<<<<<< Updated upstream
        static readonly string[] EKRANLAR = { "ana", "sema", "faks", "oyun", "duraklat", "ayar", "gecis", "son", "hikaye", "market" };
=======
        static readonly string[] EKRANLAR = { "ana", "sema", "faks", "oyun", "duraklat", "ayar", "gecis", "son", "hikaye", "jenerik" };
>>>>>>> Stashed changes
        static readonly Dictionary<Text, string> onceki = new Dictionary<Text, string>();
        static readonly Dictionary<string, Vector2> taban = new Dictionary<string, Vector2>();
        static readonly Dictionary<string, Vector2> tabanBoy = new Dictionary<string, Vector2>();
        static Material oyunMat, griMat;

        static BolumVerisi[] bolumler = new BolumVerisi[0];
        static int anaSec, semaSec, durSec, ayarSec;

        static Color H(string h, float a = 1) => UI.Hex(h, a);

        /// <summary>İstemdeki tuş işareti: oyunda klavye tuşu olarak çizilir.</summary>
        public static string Tus(string t) => "\u0001" + t + "\u0002";

        // ===================== Kurulum =====================

        public static void Bagla(ArayuzBaglanti b)
        {
            B = b;
            onceki.Clear(); taban.Clear(); tabanBoy.Clear(); bantGen.Clear(); asilBoy.Clear(); sigacak.Clear();
            Canvas.preWillRenderCanvases -= SigdirBekleyenler;
            Canvas.preWillRenderCanvases += SigdirBekleyenler;
            fisler.Clear(); altyaziZaman = 0; flasT = 0; mektupT = 99;
            oyunMat = new Material(b.doyumMateryali);
            griMat = new Material(b.doyumMateryali);
            griMat.SetFloat("_Doyum", 0.1f); griMat.SetFloat("_Parlaklik", 0.9f);
            b.oyunGoruntu.material = oyunMat;
            foreach (var p in b.parcalar)
                if (p.nesne != null && p.nesne.transform is RectTransform r) { taban[p.ad] = r.anchoredPosition; tabanBoy[p.ad] = r.sizeDelta; }
            HudBagla();
            ArayuzAnimasyon.Bagla(b);
            Tercihler.Yukle();
            Tercihler.Uygula();
            Goster("ana");
        }

        public static void OyunGoruntusu(Texture rt) { if (B != null) B.oyunGoruntu.texture = rt; }

        // ---------- Kısa yardımcılar ----------
        static void Ac(string ad, bool acik)
        {
            var g = B.G(ad);
            if (g != null && g.activeSelf != acik) g.SetActive(acik);
        }

        static void Yaz(string ad, string metin)
        {
            var t = B.T(ad);
            if (t == null) return;
            metin ??= "";
            if (t.GetComponent<BuyukHarf>() != null) metin = metin.ToUpper(TR);
            if (onceki.TryGetValue(t, out var e) && e == metin) return;
            onceki[t] = metin;
            if (asilBoy.TryGetValue(t, out int boy)) t.fontSize = boy;   // yerleşimi hesaplayan kod asıl boyla ölçsün
            t.text = metin;
            sigacak.Add(t);
        }

        static readonly Dictionary<Text, int> asilBoy = new Dictionary<Text, int>();
        static readonly HashSet<Text> sigacak = new HashSet<Text>();

        /// <summary>Bu karede değişen yazılar, kod kutularını yerleştirdikten sonra (çizimden hemen önce) sığdırılır.</summary>
        static void SigdirBekleyenler()
        {
            if (sigacak.Count == 0) return;
            foreach (var t in sigacak) if (t != null) Sigdir(t);
            sigacak.Clear();
        }

        /// <summary>
        /// Yazının üstünde durduğu zemin: kendinden önce çizilen kardeşler ya da üst nesneler arasında, yazının tasarımdaki
        /// kutusunu içine alan ilk görsel (kart, levha, kutu). Kayan bantlar gibi kırpılan yazıların zemini yoktur.
        /// Görsel gölgesiyle birlikte kartın kutusundan büyükse (görselsiz bir parçanın "Resim"i) alan o parçanın kutusudur.
        /// </summary>
        public static RectTransform Zemin(Text t)
        {
            if (t.GetComponentInParent<RectMask2D>(true) != null || t.GetComponentInParent<Mask>(true) != null) return null;
            var tr = t.rectTransform;
            var k = new Vector3[4]; tr.GetWorldCorners(k);
            bool Uygun(Transform x, out Graphic g)
            {
                g = x.GetComponent<Graphic>();
                if (g == null || g is Text || !g.enabled || !x.gameObject.activeSelf || g.color.a < 0.05f) return false;
                var zr = (RectTransform)x;
                var r = zr.rect; r.min -= Vector2.one * 2; r.max += Vector2.one * 2;
                foreach (var p in k) if (!r.Contains(zr.InverseTransformPoint(p))) return false;
                return true;
            }
            RectTransform Alan(Graphic g)
            {
                var z = g.rectTransform;
                if (z.parent is RectTransform p && p.GetComponent<Graphic>() == null)
                {
                    var pk = new Vector3[4]; p.GetWorldCorners(pk);
                    if (pk.All(q => z.rect.Contains(z.InverseTransformPoint(q))) && k.All(q => p.rect.Contains(p.InverseTransformPoint(q)))) return p;
                }
                return z;
            }
            for (Transform c = t.transform; c.parent != null; c = c.parent)
            {
                var p = c.parent;
                for (int i = c.GetSiblingIndex() - 1; i >= 0; i--)
                    if (Uygun(p.GetChild(i), out var g)) return Alan(g);
                if (Uygun(p, out var u)) return Alan(u);
            }
            return null;
        }

        /// <summary>
        /// Yazı zemininden taşıyorsa harfleri küçültür (en çok %60'a): tek satırlıklar yana, çok satırlıklar aşağı taşmasın.
        /// Kenar payı yazının tasarımdaki payıdır (en az 4). Metin kısalınca asıl boyuna döner.
        /// </summary>
        public static void Sigdir(Text t)
        {
            if (!asilBoy.TryGetValue(t, out int boy)) asilBoy[t] = boy = t.fontSize;
            t.fontSize = boy;
            if (string.IsNullOrEmpty(t.text) || t.resizeTextForBestFit) return;
            var zt = Zemin(t);
            if (zt == null) return;
            var tr = t.rectTransform; var zr = zt.rect;
            Vector2 a = zt.InverseTransformPoint(tr.TransformPoint(tr.rect.min)), b = zt.InverseTransformPoint(tr.TransformPoint(tr.rect.max));
            float x0 = Mathf.Min(a.x, b.x), x1 = Mathf.Max(a.x, b.x), y1 = Mathf.Max(a.y, b.y);
            float olcek = zt.InverseTransformVector(tr.TransformVector(Vector3.right)).magnitude;   // yazı biriminden zemin birimine
            float pay = Mathf.Clamp(Mathf.Min(x0 - zr.xMin, zr.xMax - x1), 4, 40);
            int enAz = Mathf.Max(8, Mathf.RoundToInt(boy * 0.6f));
            if (t.horizontalOverflow == HorizontalWrapMode.Overflow)
            {
                float gen = t.preferredWidth * olcek;
                int h = (int)t.alignment % 3;   // 0 sol, 1 orta, 2 sağ
                float sol = h == 0 ? x0 : h == 1 ? (x0 + x1 - gen) / 2 : x1 - gen;
                float tas = Mathf.Max(0, zr.xMin + pay - sol) + Mathf.Max(0, sol + gen - (zr.xMax - pay));
                if (tas > 0.5f && gen > 1) t.fontSize = Mathf.Max(enAz, Mathf.FloorToInt(boy * (gen - tas) / gen));
            }
            else
            {
                // Çok satırlı: üstten başlayıp zeminin altına (payıyla) taşmasın
                float alan = (y1 - (zr.yMin + pay)) / olcek;
                while (t.fontSize > enAz && t.preferredHeight > alan) t.fontSize--;
            }
        }

        static void Renk(string ad, Color c) { var g = B.C<Graphic>(ad); if (g != null) g.color = c; }

        static void Konum(string ad, Vector2 kayma) { var r = B.R(ad); if (r != null && taban.TryGetValue(ad, out var v)) r.anchoredPosition = v + kayma; }

        static float Gen(string ad) { var t = B.T(ad); return t == null ? 0 : t.preferredWidth; }

        static string B1(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0], TR) + s.Substring(1);
        static string F2(float v) => Ekranlar.F2(v);
        static string Virgul(float v) => v.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

        static readonly string[] MEKAN_KISA = { "PLAZA", "GARAJ", "KONTROL", "HAVALİMANI" };
        static readonly string[] MEKAN_AD = { "PLAZA OFİSİ", "GARAJ GİRİŞİMİ", "KONTROL ODASI", "HAVALİMANI" };

        static string GorevKisa(BolumVerisi b) => b.gorev switch
        {
            GorevTur.DosyaOgut => "Dosya öğüt",
            GorevTur.SahteHaber => "Sahte haber",
            GorevTur.SunucuIslat => "Sunucu ıslat",
            GorevTur.AlarmsizBitir => "Alarmsız bitir",
            _ => "Görünmeden bitir",
        };

        static int ToplamYildiz() => bolumler.Sum(Kayit.Yildiz);

        static void Ses_(int f) { if (Oyun.O != null && !Oyun.O.testModu) AgOlay.Yerelde(() => Ses.Bip(f)); }   // menü sesi: online'da yayılmaz

        // ===================== Ekran değiştirme =====================

        /// <summary>Ekranı gösterir. "menu" eski adıdır (ana menü).</summary>
        public static void Goster(string ekran)
        {
            if (B == null) return;
            if (ekran == "menu") ekran = "ana";
            string eski = Ekran;
            Ekran = ekran;
            gosterKare = Time.frameCount;
            fareGoster = Input.mousePosition;
            foreach (var e in EKRANLAR) Ac(e, e == ekran);
            // Tam ekran menülerin altında siyah zemin (oyun, duraklatma, faks ve geçişte oyun görünür)
<<<<<<< Updated upstream
            if (B.Var("menuZemini")) Ac("menuZemini", ekran == "ana" || ekran == "sema" || ekran == "ayar" || ekran == "hikaye" || ekran == "son" || ekran == "market" || ekran == "online");
=======
            if (B.Var("menuZemini")) Ac("menuZemini", ekran == "ana" || ekran == "sema" || ekran == "ayar" || ekran == "hikaye" || ekran == "jenerik" || ekran == "son");
>>>>>>> Stashed changes
            oyunMat.SetFloat("_Doyum", 1);
            oyunMat.SetFloat("_Parlaklik", 1);
            // Menü müziği: ana menü, şema, hikaye ve menüden açılan ayarlarda; faksta kısık; oyunda, duraklatmada ve gazetede susar
            if (ekran != "gecis")
                Ses.Muzik(ekran == "ana" || ekran == "sema" || ekran == "hikaye" || ekran == "market" || ekran == "online" || (ekran == "ayar" && ayarDonus != "duraklat") ? 1 : ekran == "faks" ? 0.5f : 0);
            switch (ekran)
            {
                case "ana": AnaYenile(); break;
                case "sema": SemaYenile(); break;
                case "duraklat": DurYenile(); break;
                case "ayar": AyarYenile(); break;
                case "market": MarketYenile(); break;
                case "oyun": OlaylariSifirla(); break;
            }
            ArayuzAnimasyon.EkranDegisti(eski, ekran);
        }

        /// <summary>Kampanya değişince (açılış, şemaya dönüş) çağrılır: şema ve ana menü bu bilgiden çizilir.</summary>
        public static void Sema(BolumVerisi[] liste, int secili)
        {
            bolumler = liste ?? new BolumVerisi[0];
            semaSec = Mathf.Clamp(secili, 0, Mathf.Max(0, bolumler.Length - 1));
            if (B == null) return;
            if (Ekran == "sema") SemaYenile();
            if (Ekran == "ana") AnaYenile();
        }

        // ===================== Her kare: girdi ve animasyonlar =====================

        public static void Cerceve(float dt, float t)
        {
            if (B == null) return;
            var tr = B.tarama;
            tr.uvRect = new Rect(0, 0, 1, Screen.height / 3f);
            tr.color = new Color(1, 1, 1, Mathf.Clamp(Tercihler.TaramaAlfa, 0, 2.5f));
            bool girdi = Time.frameCount != gosterKare;
            switch (Ekran)
            {
                case "ana": BantKaydir("ana.bant", t); if (girdi) AnaGirdi(); break;
                case "sema": BantKaydir("sema.bant", t); if (girdi) SemaGirdi(); break;
                case "faks": FaksAnimasyon(dt); if (girdi) FaksGirdi(); break;
                case "duraklat": if (girdi) DurGirdi(); break;
                case "ayar": if (girdi) AyarGirdi(); break;
                case "market": if (girdi) MarketGirdi(); break;
                case "gecis": GecisAnimasyon(dt, t); break;
                case "son": if (girdi) SonGirdi(); break;
                case "hikaye": HikayeGuncelle(dt, girdi); break;
                case "jenerik": JenerikGuncelle(dt, girdi); break;
            }
        }

        static bool Bas(KeyCode k) => Input.GetKeyDown(k);
        static bool Yukari => Bas(KeyCode.UpArrow) || Bas(KeyCode.W);
        static bool Asagi => Bas(KeyCode.DownArrow) || Bas(KeyCode.S);
        static bool Sola => Bas(KeyCode.LeftArrow) || Bas(KeyCode.A);
        static bool Saga => Bas(KeyCode.RightArrow) || Bas(KeyCode.D);
        static bool Tamam => Bas(KeyCode.Return) || Bas(KeyCode.KeypadEnter);
        static bool Geri => Bas(KeyCode.Escape);

        /// <summary>Ekran açıldığında farenin yeri: fare kıpırdamadan, altından kayan arayüz seçim değiştirmez.</summary>
        static Vector3 fareGoster;

        public static void FareUstunde(string ad, int sira)
        {
            if ((Input.mousePosition - fareGoster).sqrMagnitude < 9f) return;
            switch (ad)
            {
                case "ana": if (anaSec != sira && sira != ANA_KAPALI) { anaSec = sira; AnaSecim(); } break;
                case "dur": if (durSec != sira) { durSec = sira; DurSecim(); } break;
                case "ayar.satir": if (ayarSec != sira) { ayarSec = sira; AyarYenile(); } break;
                case "mkt.urun": if (mktSec != sira) { mktSec = sira; MarketYenile(); } break;
            }
        }

        public static void FareTik(string ad, int sira, PointerEventData e)
        {
            switch (ad)
            {
                case "ana": if (sira == ANA_KAPALI) Ses_(330); else { anaSec = sira; AnaCalistir(); } break;
                case "sema.kart": KartTik(sira); break;
                case "sema.faks": SemaAc(); break;
                case "faks.basla": Ses_(990); faksBaslaTik?.Invoke(); break;
                case "faks.geri": Ses_(440); semaTik?.Invoke(); break;
                case "dur": durSec = sira; DurCalistir(); break;
                case "ayar.satir": ayarSec = sira; AyarYenile(); break;
                case "ayar.cetvel": ayarSec = sira; CetvelTik(sira, e); break;
                case "ayar.kutu": ayarSec = sira / 10; KutuSec(sira / 10, sira % 10); break;
                case "ayar.kaydet": AyarKaydet(); break;
                case "ayar.vazgec": AyarVazgec(); break;
                case "mkt.urun": mktSec = sira; MarketAl(sira); break;
                case "mkt.devam": MarketDevam(); break;
                case "son.tekrar": Ses_(990); tekrarTik?.Invoke(); break;
                case "son.sema": Ses_(440); semaTik?.Invoke(); break;
                case "son.sonraki": case "son.final": Ses_(990); sonrakiTik?.Invoke(); break;
                case "hik.tik": HikayeIleri(); break;
                case "jen.tik": JenerikIleri(); break;
            }
        }

        // ===================== Ana menü =====================

<<<<<<< Updated upstream
        static readonly string[] ANA_AD = { "Mesaiye devam", "Online mod", "Ayarlar", "Mesaiyi bitir" };
        /// <summary>Ana menüde henüz açık olmayan seçenek: seçilmez, tıklanınca yalnızca boş bip (-1: hepsi açık).</summary>
        const int ANA_KAPALI = -1;
=======
        static readonly string[] ANA_AD = { "Mesaiye devam", "Holding şeması", "Ayarlar", "Emeği geçenler", "Mesaiyi bitir" };
        const int ANA_SATIR = 5;
>>>>>>> Stashed changes

        static void AnaYenile()
        {
            int n = bolumler.Length;
            if (n == 0) return;
            int sira = Kayit.Siradaki(bolumler);
            var b = bolumler[sira];
            bool hepsi = bolumler.All(Kayit.Batti);
            Yaz("ana.s1.alt", hepsi ? "Holding battı · tekrar oyna\nşirket seç" : $"{b.kod} · {b.sirket}\nşirket {sira + 1}/{n}");
            Yaz("ana.s2.alt", "arkadaşlarla · deneme");
            Yaz("ana.s3.alt", "ses · görüntü · fare");
            Yaz("ana.s4.alt", "ekip · kaynaklar");
            Yaz("ana.s5.alt", "masaüstüne dön");
            for (int i = 0; i < ANA_SATIR; i++) Yaz($"ana.s{i + 1}.ad", ANA_AD[i]);

            // Pager: sıradaki şirketin CEO'sundan yeni faks
            string sehir = b.faksGonderen ?? "";
            int nokta = sehir.IndexOf('·');
            if (nokta >= 0) sehir = sehir.Substring(nokta + 1);
            sehir = sehir.Split(',')[0].Trim();
            Yaz("ana.p1", "1 YENİ FAKS"); Yaz("ana.p1s", "17:57");
            Yaz("ana.p2", $"{b.kod} ${F2(b.ayar.baslangicFiyat)}");
            Yaz("ana.p3", $"GÖNDEREN: {sehir.ToUpper(TR)} ▸ OKU");

            // Gazete kupürü: son batırılan şirketin haberi (henüz yoksa CEO'nun kaçışı)
            int j = -1;
            for (int i = 0; i < n; i++) if (Kayit.Batti(bolumler[i])) j = i;
            string tarih, manset, metin;
            if (j >= 0)
            {
                var bj = bolumler[j];
                tarih = $"26 EKİM {bj.yil} · ÖZEL BASKI";
                manset = bj.mansetBatti;
                metin = bj.kazanmaMetni + " Analistler: \"Kimse bir şey fark etmedi.\"";
            }
            else
            {
                tarih = $"25 EKİM {b.yil} · SON BASKI";
                manset = "CEO kaçtı, kasa boş";
                metin = "İflas Holding'in CEO'su dün gece özel jetle ülkeyi terk etti. Şirket bir stajyere emanet. Holding hisseleri açılışta $100'dan işlem görecek.";
            }
            Yaz("ana.kupur.tarih", tarih); Yaz("ana.kupur.manset", manset);
            Akis(B.T("ana.kupur.metin1"), B.T("ana.kupur.metin2"), metin, true);
            BantYaz("ana.bant");
            AnaSecim();
        }

        static int anaOnceki = -1;

        static void AnaSecim()
        {
            if (anaOnceki != anaSec && anaOnceki >= 0) ArayuzAnimasyon.AnaSecim(anaSec);
            anaOnceki = anaSec;
            for (int i = 0; i < ANA_SATIR; i++)
            {
                bool s = i == anaSec;
                Ac($"ana.s{i + 1}.ok", s);
                Ac($"ana.s{i + 1}.no", !s);
                Ac($"ana.s{i + 1}.fosfor", s);
                Renk($"ana.s{i + 1}.ad", s ? Color.black : i == ANA_KAPALI ? H("#231a0b", 0.35f) : H("#231a0b"));
                if (s)
                {
                    var f = B.R($"ana.s{i + 1}.fosfor");
                    float w = Gen($"ana.s{i + 1}.ad") + 32;
                    f.sizeDelta = new Vector2(w, f.sizeDelta.y);
                    if (taban.TryGetValue($"ana.s{i + 1}.fosfor", out var v))
                        f.anchoredPosition = v + new Vector2((w - tabanBoy[$"ana.s{i + 1}.fosfor"].x) / 2, 0);
                }
            }
        }

        static void AnaGirdi()
        {
<<<<<<< Updated upstream
            if (Yukari) { anaSec = (anaSec + 3) % 4; if (anaSec == ANA_KAPALI) anaSec = (anaSec + 3) % 4; AnaSecim(); Ses_(440); }
            if (Asagi) { anaSec = (anaSec + 1) % 4; if (anaSec == ANA_KAPALI) anaSec = (anaSec + 1) % 4; AnaSecim(); Ses_(440); }
=======
            if (Yukari) { anaSec = (anaSec + ANA_SATIR - 1) % ANA_SATIR; AnaSecim(); Ses_(440); }
            if (Asagi) { anaSec = (anaSec + 1) % ANA_SATIR; AnaSecim(); Ses_(440); }
>>>>>>> Stashed changes
            if (Tamam) AnaCalistir();
        }

        /// <summary>Test için: ana menüde bir seçeneği çalıştırır (0 mesaiye devam, 1 online mod, 2 ayarlar, 3 bitir).</summary>
        public static void AnaMenuSec(int i) { anaSec = i; AnaCalistir(); }

        static void AnaCalistir()
        {
            if (anaSec == ANA_KAPALI) { Ses_(330); return; }
            Ses_(990);
            switch (anaSec)
            {
                // Mesaiye devam: holding şemasına (bölüm her zaman oradan seçilir), sıradaki şirket seçili
                case 0: semaSec = Kayit.Siradaki(bolumler); Goster("sema"); break;
                // Online mod: geçici lobi (Ag/AgLobi.cs)
                case 1: AgLobi.Hazirla(); Goster("online"); break;
                case 2: AyarAc("ana"); break;
                case 3: Jenerik(() => Goster("ana")); break;
                case 4:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#endif
                    Application.Quit();
                    break;
            }
        }

        /// <summary>Metni iki kutuya akıtır: birincisine sığmayan kısım ikinciye geçer.</summary>
        static void Akis(Text a, Text b, string metin, bool dengeli = false)
        {
            if (a == null) return;
            a.text = metin;
            var gen = new TextGenerator();
            var ayar = a.GetGenerationSettings(a.rectTransform.rect.size);
            ayar.verticalOverflow = dengeli ? VerticalWrapMode.Overflow : VerticalWrapMode.Truncate;
            gen.Populate(metin, ayar);
            int n = Mathf.Clamp(gen.characterCountVisible, 0, metin.Length);
            // Dengeli: gazete sütunları gibi satırları ikiye böl
            if (dengeli && gen.lineCount > 1) n = gen.lines[(gen.lineCount + 1) / 2].startCharIdx;
            if (n >= metin.Length || b == null) { if (b != null) b.text = ""; return; }
            a.text = metin.Substring(0, n).TrimEnd();
            b.text = metin.Substring(n).TrimStart();
        }

        // ---------- Kayan borsa bandı ----------
        static readonly Dictionary<string, float> bantGen = new Dictionary<string, float>();

        static void BantYaz(string ad)
        {
            var parca = new List<string>();
            for (int i = 0; i < bolumler.Length; i++)
            {
                var b = bolumler[i];
                int y = Kayit.Yildiz(b);
                string yildiz = new string('★', y) + new string('☆', 3 - y);
                if (Kayit.Batti(b)) parca.Add($"{b.kod} <color=#ffd23a>▼ $0.00 BATTI</color> {yildiz}");
                else if (Kayit.Acik(bolumler, i)) parca.Add($"{b.kod} <color=#8a8a7c>■ ${F2(b.ayar.baslangicFiyat)} SIRADA</color>");
                else parca.Add($"{b.kod} <color=#8a8a7c>■ ——— GİZLİ</color>");
            }
            parca.Add("BAHAMALAR <color=#ff4433>▲ +29°C GÜNEŞLİ</color>");
            parca.Add("MALİ POLİS <color=#8a8a7c>■ NÖBETTE</color>");
            string m = string.Join("        ", parca) + "        ";
            Yaz(ad + ".yazi0", m); Yaz(ad + ".yazi1", m);
            bantGen[ad] = Gen(ad + ".yazi0");
        }

        static void BantKaydir(string ad, float t)
        {
            if (!bantGen.TryGetValue(ad, out float w) || w < 10) return;
            if (!taban.TryGetValue(ad + ".yazi0", out var v)) return;
            float x = -((t * 70f) % w);
            var a = B.R(ad + ".yazi0"); var b = B.R(ad + ".yazi1");
            float sol = v.x - a.sizeDelta.x / 2 + 200;
            a.anchoredPosition = new Vector2(sol + x + a.sizeDelta.x / 2, v.y);
            b.anchoredPosition = new Vector2(sol + x + w + b.sizeDelta.x / 2, v.y);
        }

        // ===================== Holding şeması =====================

        static readonly Vector3[] KART_YERI = { new Vector3(80, 252, -4), new Vector3(360, 382, 3), new Vector3(640, 484, -1), new Vector3(950, 600, 4) };
        const int AZAMI_KART = 6;

        static Vector3 KartYeri(int k, int n)
        {
            if (n <= 4) return KART_YERI[k];
            float u = k / (float)(n - 1);
            return new Vector3(Mathf.Lerp(80, 950, u), Mathf.Lerp(252, 600, u), k % 2 == 0 ? -3 : 3);
        }

        static void SemaYenile()
        {
            int n = Mathf.Min(bolumler.Length, AZAMI_KART);
            if (n == 0) return;
            semaSec = Mathf.Clamp(semaSec, 0, n - 1);
            int sirada = Kayit.Siradaki(bolumler);
            var pinler = new List<Vector3>();
            for (int k = 0; k < AZAMI_KART; k++)
            {
                Ac($"sema.k{k}", k < n);
                if (k >= n) continue;
                var b = bolumler[k];
                bool batti = Kayit.Batti(b), acik = Kayit.Acik(bolumler, k), sec = k == semaSec, siradaki = k == sirada && !batti;
                var yer = KartYeri(k, n);
                var kart = B.R($"sema.k{k}");
                kart.anchoredPosition = new Vector2(yer.x + kart.sizeDelta.x / 2, -(yer.y + kart.sizeDelta.y / 2));
                kart.localEulerAngles = new Vector3(0, 0, -yer.z);
                Ac($"sema.k{k}.n", !sec); Ac($"sema.k{k}.s", sec);
                string g = $"sema.k{k}." + (sec ? "s" : "n");
                var foto = B.C<RawImage>(g + ".foto");
                foto.texture = B.mekanFotolari[Mathf.Clamp((int)b.mekan, 0, B.mekanFotolari.Length - 1)];
                foto.material = batti ? griMat : null;
                Ac(g + ".foto", acik);
                Ac(g + ".gizli", !acik);
                if (!acik && k > 0) Yaz(g + ".gizliAlt", $"{bolumler[k - 1].kod} BATINCA AÇILIR");
                Ac(g + ".batti", batti);
                Yaz(g + ".kod", b.kod);
                Yaz(g + ".bilgi", $"{b.yil} · {(acik ? MEKAN_KISA[Mathf.Clamp((int)b.mekan, 0, 3)] : "?")}");
                Yaz(g + ".ad", acik ? b.sirket : b.sirket.Substring(0, Mathf.Min(10, b.sirket.Length)) + "...");
                int y = Kayit.Yildiz(b);
                Yaz(g + ".yildiz", $"<color=#c4232b>{new string('★', y)}</color><color=#0000002e>{new string('★', 3 - y)}</color>");
                if (sec) { Ac(g + ".sirada", siradaki); Ac(g + ".cember", true); }
                Ac(g + ".raptiye", !siradaki);
                Ac(g + ".raptiyeS", siradaki);
                pinler.Add(B.R(g + (siradaki ? ".raptiyeS" : ".raptiye")).position);
            }
            // Seçili kart öbürlerinin üstünde
            B.R($"sema.k{semaSec}").SetSiblingIndex(B.R($"sema.k{n - 1}").GetSiblingIndex());

            // Kırmızı ip: raptiyeleri sırayla birleştirir (düşen grafik gibi)
            var ipR = B.R("sema.ip");
            ipNoktalar.Clear();
            foreach (var p in pinler) { Vector2 a = (Vector2)ipR.InverseTransformPoint(p) - ipR.rect.min; ipNoktalar.Add(new Vector2(a.x, ipR.rect.height - a.y)); }
            IpCiz(ipOran);

            int battiSay = bolumler.Count(Kayit.Batti), kalan = bolumler.Length - battiSay;
            Yaz("sema.ozet.el", $"{battiSay} şirket battı,\n{kalan} kaldı. ★ {ToplamYildiz()}/{bolumler.Length * 3}");
            Yaz("sema.ozet.alt", kalan > 0 ? $"bahamalara {kalan} iştirak" : "bahamalar seni bekliyor");
            DosyaYaz(bolumler[semaSec], semaSec);
            BantYaz("sema.bant");
        }

        static readonly List<Vector2> ipNoktalar = new List<Vector2>();
        static float ipOran = 1;

        /// <summary>Kırmızı ipi raptiyeler boyunca oran kadar çizer (0: hiç, 1: tamamı). Animasyon gerer.</summary>
        public static void IpCiz(float oran)
        {
            ipOran = oran;
            if (B == null) return;
            var ip = B.C<UISekil>("sema.ip");
            ip.Temizle();
            ip.H = B.R("sema.ip").rect.height;
            float toplam = 0;
            for (int i = 1; i < ipNoktalar.Count; i++) toplam += Vector2.Distance(ipNoktalar[i - 1], ipNoktalar[i]);
            float kalan = toplam * Mathf.Clamp01(oran);
            for (int i = 1; i < ipNoktalar.Count && kalan > 0; i++)
            {
                Vector2 a = ipNoktalar[i - 1], c = ipNoktalar[i];
                float l = Vector2.Distance(a, c);
                if (l > kalan) c = Vector2.Lerp(a, c, kalan / l);
                kalan -= l;
                ip.Cizgi(a.x, a.y, c.x, c.y, 4, H("#b81c22"));
            }
        }

        static (string ikon, string baslik, string metin) KuralBilgi(BolumVerisi b)
        {
            var A = b.ayar;
            switch (b.kural)
            {
                case BolumKurali.ModemKopmasi:
                    return ("☎", "Modem kopması", $"Bağlantı arada {Mathf.RoundToInt(A.modemSure)} sn kopar; botlar ve terminal susar, hisse kendi kayar. Fişi sen de çekebilirsin.");
                case BolumKurali.PlanliKesinti:
                    string z = string.Join(" ve ", (A.kesintiZamanlari ?? new float[0]).Select(Ekranlar.ZamanYaz));
                    return ("⚡", "Planlı kesinti", $"{z}'te bina {Mathf.RoundToInt(A.kesintiSure)} sn kararır. Hisse kendi kayar, terminal susar, müfettiş seni göremez. Haritadaki lambalar sararınca kesinti yakın.");
                case BolumKurali.Devriye:
                    return ("◉", "Devriye", "Müfettiş içeri girip dolaşır, bazen seni takip eder. Görüş alanındayken sabotaj ya da kaçak eşya şüphe yazdırır.");
                default:
                    return ("?", "Öğretici bölüm", "Yeni kural yok. Dosyaları öğüt, sahte haber bas, damacanayı sunucuya fırlat; alarmda telefonu aç.");
            }
        }

        static void DosyaYaz(BolumVerisi b, int sira)
        {
            var A = b.ayar;
            bool batti = Kayit.Batti(b), acik = Kayit.Acik(bolumler, sira);
            Yaz("sema.d.ust", $"ŞİRKET DOSYASI · {sira + 1}/{bolumler.Length}");
            Yaz("sema.d.mekan", MEKAN_AD[Mathf.Clamp((int)b.mekan, 0, 3)]);
            Yaz("sema.d.unvan", b.unvan);
            Yaz("sema.d.kod", b.kod); Yaz("sema.d.yil", b.yil);
            Yaz("sema.d.mesai", Ekranlar.ZamanYaz(A.sure)); Yaz("sema.d.fiyat", "$" + Mathf.RoundToInt(A.baslangicFiyat));
            var (ikon, baslik, metin) = KuralBilgi(b);
            Yaz("sema.d.ikon", ikon); Yaz("sema.d.kuralBaslik", baslik); Yaz("sema.d.kuralMetin", metin);
            Ac("sema.d.yeni", b.kural != BolumKurali.Yok);
            int y = Kayit.Yildiz(b);
            string[] ad = { "Hisseyi $0'a indir", $"Sarı bölgede %{A.yildizSari} kal", B1(b.GorevYazi) };
            for (int i = 0; i < 3; i++)
            {
                Yaz($"sema.d.g{i + 1}.ad", ad[i]);
                Yaz($"sema.d.g{i + 1}.k", "★");
                Renk($"sema.d.g{i + 1}.k", i < y ? H("#d39b00") : new Color(0, 0, 0, 0.18f));
                Yaz($"sema.d.g{i + 1}.y", i < y ? "✓" : "—");
            }
            int[] risk =
            {
                Mathf.Clamp(Mathf.RoundToInt(3 + (1.5f - A.kirmiziAlt) / 0.25f + (5 - A.alarmSure) / 2f), 1, 5),
                Mathf.Clamp(Mathf.RoundToInt(3 + (35 - (A.mufettisAralik.x + A.mufettisAralik.y) / 2) / 8f) + (b.kural == BolumKurali.Devriye ? 1 : 0), 1, 5),
                Mathf.Clamp(Mathf.RoundToInt(3 + (18 - A.damacanaGelis) / 4f), 1, 5),
            };
            for (int r = 0; r < 3; r++) for (int i = 0; i < 5; i++) Ac($"sema.d.r{r + 1}.i{i}", i < risk[r]);
            Yaz("sema.d.r4", $"{Mathf.RoundToInt(A.alarmSure)} SN");
            Yaz("sema.d.eniyi", batti ? $"{new string('★', y)} · sarıda %{Kayit.EnIyiSari(b)}" : acik ? "henüz yok" : "kilitli");
            Ac("sema.d.faksDugme", acik);
        }

        static void KartTik(int k)
        {
            if (k >= bolumler.Length || !Kayit.Acik(bolumler, k)) { Ses_(330); ArayuzAnimasyon.SemaKilit(k); return; }
            if (k == semaSec) { SemaAc(); return; }
            semaSec = k; Ses_(440); SemaYenile(); ArayuzAnimasyon.SemaSecim(k);
        }

        /// <summary>Oklarla bir sonraki açık şirkete geçer; ilerisi kilitliyse o kart sallanır.</summary>
        static void KartGez(int yon, int n)
        {
            for (int k = semaSec + yon; k >= 0 && k < n; k += yon)
            {
                if (Kayit.Acik(bolumler, k)) { semaSec = k; Ses_(440); SemaYenile(); ArayuzAnimasyon.SemaSecim(k); return; }
                Ses_(330); ArayuzAnimasyon.SemaKilit(k); return;
            }
        }

        static void SemaAc()
        {
            if (!Kayit.Acik(bolumler, semaSec)) { Ses_(330); return; }
            Ses_(990);
            bolumTik?.Invoke(semaSec);
        }

        static void SemaGirdi()
        {
            int n = Mathf.Min(bolumler.Length, AZAMI_KART);
            if (Sola || Yukari) KartGez(-1, n);
            if (Saga || Asagi) KartGez(1, n);
            if (Tamam) SemaAc();
            if (Bas(KeyCode.M)) { Ses_(990); MarketAc(() => Goster("sema")); return; }   // Bahamalar Kataloğu
            if (Geri) { Ses_(440); Goster("ana"); }
        }

        // ===================== Faks =====================

        static float faksT;
        const int FAKS_SATIR = 5;

        /// <summary>Bölüm başı: kaçan CEO'nun faksı + bölümün ayarından üretilen kural tablosu.</summary>
        public static void Faks(BolumVerisi b, int sira, int toplam)
        {
            if (B == null) return;
            var A = b.ayar;
            Goster("faks");
            Yaz("faks.sira", $"ŞİRKET {sira + 1}/{toplam}");
            Yaz("faks.sirket", b.sirket.Replace(" ", "\n"));
            Yaz("faks.solNot", "Faks geliyor... Kâğıt satır satır iner, makine her satırda tıkırdar.");
            string yy = b.yil.Length >= 4 ? b.yil.Substring(2) : b.yil;
            Yaz("faks.u1", $"25-10-{yy} 17:57");
            Yaz("faks.u2", b.faksGonderen);
            Yaz("faks.u3", "S.01/01");
            Yaz("faks.konu", $"Konu: {b.kod} — {b.unvan}");
            Yaz("faks.metin", b.faksMetni);
            // Metin tasarımdakinden uzunsa imza ve kural tablosu aşağı kayar
            var mt = B.T("faks.metin");
            float kay = Mathf.Max(0, mt.preferredHeight - tabanBoy["faks.metin"].y + 6);
            foreach (var ad in new[] { "faks.imza", "faks.imzaNot", "faks.t" }) Konum(ad, new Vector2(0, -kay));
            string imza = (b.faksImza ?? "").TrimStart('—', ' ');
            int p = imza.IndexOf('(');
            Yaz("faks.imza", p > 0 ? imza.Substring(0, p).Trim() : imza);
            Yaz("faks.imzaNot", p > 0 ? imza.Substring(p) : "");
            if (taban.TryGetValue("faks.imzaNot", out var v) && taban.TryGetValue("faks.imza", out var vi))
            {
                var ir = B.R("faks.imza");
                float sol = vi.x - ir.sizeDelta.x / 2;
                var nr = B.R("faks.imzaNot");
                nr.anchoredPosition = new Vector2(sol + Gen("faks.imza") + 14 + nr.sizeDelta.x / 2, nr.anchoredPosition.y);
            }

            // Kural tablosu: satırlar bölümün ayarından, yükseklikleri yazıya göre
            var satirlar = new List<(string ikon, string metin, string vurgu)>();
            if (b.kural != BolumKurali.Yok)
            {
                var (ikon, baslik, metin) = KuralBilgi(b);
                satirlar.Add((ikon, $"<b>{baslik.ToUpper(TR)}:</b> {metin}", $"<b>{baslik.ToUpper(TR)}:</b>"));
            }
            satirlar.Add(("▼", $"{b.kod}'yi <b>${Mathf.RoundToInt(A.baslangicFiyat)} → $0</b> indir. Sarı bölge: düşüş {F2(A.sariAlt)}–{F2(A.kirmiziAlt)} $/sn.", null));
            satirlar.Add(("!", $"Kırmızıda <b>{Mathf.RoundToInt(A.alarmSure)} sn</b> kalırsan Mali Polis baskını. Kırmızı telefon {Mathf.RoundToInt(A.telefonBekleme * Market.TelefonCarpan)} sn'de bir." +
                (A.devreKesiciSure > 0 && A.devreKesiciHak > 0 ? $" İlk kırmızıda işlemler {Mathf.RoundToInt(A.devreKesiciSure)} sn durur." : ""), null));
            satirlar.Add(("◉", $"Müfettiş her görüşte bir SPK tedbiri; <b>{A.supheMax}. şüphede işlem yasağı.</b>", null));
            Yaz("faks.t.basSol", "Bugünün kuralları");
            Yaz("faks.t.basSag", "Mesai " + Ekranlar.ZamanYaz(A.sure));

            float ust = -taban["faks.t.s0"].y - tabanBoy["faks.t.s0"].y / 2; // ilk satırın tablo içindeki üstü
            float minH = tabanBoy["faks.t.s0"].y;
            float bosluk = minH - B.T("faks.t.s0.m").rectTransform.sizeDelta.y;
            for (int i = 0; i < FAKS_SATIR; i++)
            {
                bool var_ = i < satirlar.Count;
                Ac($"faks.t.s{i}", var_);
                if (!var_) continue;
                var (ikon, metin, vurgu) = satirlar[i];
                Yaz($"faks.t.s{i}.i", ikon);
                var m = B.T($"faks.t.s{i}.m");
                if (vurgu != null)
                {
                    m.text = vurgu; float vw = m.preferredWidth;
                    var vr = B.R($"faks.t.s{i}.vurgu");
                    vr.sizeDelta = new Vector2(vw + 12, vr.sizeDelta.y);
                    vr.anchoredPosition = new Vector2(taban[$"faks.t.s{i}.vurgu"].x + (vw + 12 - tabanBoy[$"faks.t.s{i}.vurgu"].x) / 2, vr.anchoredPosition.y);
                    onceki.Remove(m);
                }
                Yaz($"faks.t.s{i}.m", metin);
                float h = Mathf.Max(minH, m.preferredHeight + bosluk);
                var r = B.R($"faks.t.s{i}");
                r.sizeDelta = new Vector2(r.sizeDelta.x, h);
                r.anchoredPosition = new Vector2(r.anchoredPosition.x, -(ust + h / 2));
                ust += h;
                Ac($"faks.t.s{i}.damga", vurgu != null);
                Ac($"faks.t.s{i}.vurgu", vurgu != null);
            }
            var ys = B.R("faks.t.yildizSatir");
            float yh = tabanBoy["faks.t.yildizSatir"].y;
            ys.anchoredPosition = new Vector2(ys.anchoredPosition.x, -(ust + yh / 2));
            Yaz("faks.t.yildizYazi", $"<color=#b48a00>★</color> batır      <color=#b48a00>★★</color> sarıda %{A.yildizSari}      <color=#b48a00>★★★</color> {b.GorevYazi}");
            ust += yh;
            var c = B.R("faks.t.cerceve");
            float bas = -taban["faks.t.cerceve"].y - tabanBoy["faks.t.cerceve"].y / 2;
            c.sizeDelta = new Vector2(c.sizeDelta.x, ust - bas);
            c.anchoredPosition = new Vector2(c.anchoredPosition.x, -(bas + (ust - bas) / 2));
            faksT = 0;
            FaksAnimasyon(0);
        }

        static void FaksAnimasyon(float dt)
        {
            faksT += dt;
            // Kâğıt makineden kesik kesik iner (16 adımda 1.1 sn)
            float inis = Mathf.Floor(Mathf.Clamp01(faksT / 1.1f) * 16) / 16;
            Konum("faks.kagit", new Vector2(0, (1 - inis) * 1100));
        }

        /// <summary>Faks kâğıdının inişini bitirir (test ve Boşluk tuşu).</summary>
        public static void FaksiBitir() { faksT = 99; FaksAnimasyon(0); }

        static void FaksGirdi()
        {
            if (Bas(KeyCode.Space)) FaksiBitir();
            if (Tamam) { Ses_(990); faksBaslaTik?.Invoke(); }
            else if (Geri) { Ses_(440); semaTik?.Invoke(); }
        }

        // ===================== Duraklat =====================

        static readonly string[] DUR_AD = { "Devam et", "Baştan al", "Ayarlar", "Holding şeması", "Ana menü" };
        static readonly string[] DUR_TUS = { "Esc", "R", "F2", "F9", "F10" };
        static OyunDurumu sonDurum;
        static Ayarlar sonAyar;

        static void DurYenile()
        {
            durOnceki = -1;
            var o = sonDurum; var A = sonAyar;
            var b = Oyun.O != null ? Oyun.O.Bolum : null;
            DurSecim();
            if (o == null || A == null || b == null) return;
            float s = o.gHiz;
            string bolge = o.Bolge(A, s);
            bool online = Oyun.O != null && Oyun.O.agVardiya;
            Yaz("dur.bar1", online ? "■ MOLA" : "■ DURAKLATILDI");
            Yaz("dur.bar2", online ? $"{b.kod} — VARDİYA SÜRÜYOR" : $"{b.kod} — İŞLEMLER BEKLEMEDE");
            int sn = 17 * 3600 + 57 * 60 + Mathf.FloorToInt(o.gecen);
            Yaz("dur.bar3", $"{sn / 3600:00}:{sn / 60 % 60:00}:{sn % 60:00}");
            Yaz("dur.h1", $"{b.kod} — ANLIK DURUM");
            Yaz("dur.h2", "YILDIZLAR");
            string[] ad = { "Hisse", "Bölge", "Kalan mesai", "Müfettiş şüphesi", "SPK tedbiri", "Devre kesici hakkı",
                "★ $0'a indir", $"★★ Sarıda %{A.yildizSari}", $"★★★ {GorevKisa(b)}" };
            int oran = Mathf.RoundToInt(100 * o.ist.sari / Mathf.Max(1, o.gecen));
            int dolu = Mathf.Clamp(Mathf.RoundToInt(10 * (1 - o.gFiyat / Mathf.Max(1, A.baslangicFiyat))), 0, 10);
            string[] d =
            {
                $"${F2(o.gFiyat)} {(s > 0.05f ? "▼" : s < -0.05f ? "▲" : "■")}",
                $"<color={Ekranlar.BOLGE_RENK[bolge]}>{Ekranlar.BOLGE_AD[bolge]}</color>",
                Ekranlar.ZamanYaz(A.sure - o.gecen),
                $"<color=#ff5555>{new string('●', o.supheler)}{new string('○', Mathf.Max(0, A.supheMax - o.supheler))}</color>",
                o.supheler > 0 ? o.Tedbir : "—",
                o.devreHak.ToString(),
                new string('█', dolu) + new string('░', 10 - dolu),
                $"%{oran}",
                b.GorevIlerleme(o),
            };
            for (int i = 0; i < 9; i++) { Yaz($"dur.s{i + 1}.ad", ad[i]); Yaz($"dur.s{i + 1}.d", d[i]); }
        }

        static int durOnceki = -1;

        static void DurSecim()
        {
            if (durOnceki >= 0 && durOnceki != durSec) ArayuzAnimasyon.DurSecim(durSec, durOnceki);
            durOnceki = durSec;
            for (int i = 0; i < 5; i++)
            {
                bool s = i == durSec;
                Ac($"dur.m{i + 1}.vurgu", s);
                Yaz($"dur.m{i + 1}.ad", (s ? "► " : "  ") + DUR_AD[i]);
                Yaz($"dur.m{i + 1}.h", DUR_TUS[i]);
                Renk($"dur.m{i + 1}.ad", s ? Color.black : H("#eeeeee"));
                Renk($"dur.m{i + 1}.h", s ? H("#aa0000") : H("#ffff55"));
            }
        }

        static void DurGirdi()
        {
            if (Yukari) { durSec = (durSec + 4) % 5; DurSecim(); Ses_(440); }
            if (Asagi) { durSec = (durSec + 1) % 5; DurSecim(); Ses_(440); }
            if (Tamam) { DurCalistir(); return; }
            if (Geri) { durSec = 0; DurCalistir(); return; }
            if (Bas(KeyCode.R)) { durSec = 1; DurCalistir(); return; }
            if (Bas(KeyCode.F2)) { durSec = 2; DurCalistir(); return; }
            if (Bas(KeyCode.F9)) { durSec = 3; DurCalistir(); return; }
            if (Bas(KeyCode.F10)) { durSec = 4; DurCalistir(); }
        }

        static void DurCalistir()
        {
            Ses_(990);
            int s = durSec;
            durSec = 0;
            switch (s)
            {
                case 0: devamTik?.Invoke(); break;
                case 1: tekrarTik?.Invoke(); break;
                case 2: AyarAc("duraklat"); break;
                case 3: semaTik?.Invoke(); break;
                case 4: anaMenuTik?.Invoke(); break;
            }
        }

        /// <summary>Duraklatma menüsündeki bir seçeneği çalıştırır (0 devam, 1 baştan, 2 ayarlar, 3 şema, 4 ana menü).</summary>
        public static void DuraklatSec(int i) { durSec = i; DurCalistir(); }

        // ===================== Ayarlar =====================

        static string ayarDonus = "ana";
        static (int, int, int, bool, int, int, bool, int, float, bool) ayarYedek;
        // Satırlar: 1 genel ses, 2 müzik, 3 ofis sesleri, 4 konuşma, 5 PSX, 6 CRT, 7 sarsıntı, 8 çakar, 9 fare, 10 ters
        static readonly int[] CETVEL = { 1, 2, 3, 6, 9 };
        static readonly int[] KUTU = { 0, 0, 0, 2, 3, 0, 2, 3, 0, 2 };
        static int AyarSatirSayisi => KUTU.Length;

        public static void AyarAc(string donus)
        {
            ayarDonus = donus;
            ayarYedek = (Tercihler.genelSes, Tercihler.muzik, Tercihler.ofis, Tercihler.konusma, Tercihler.psx, Tercihler.crt, Tercihler.sarsinti, Tercihler.cakar, Tercihler.fare, Tercihler.ters);
            ayarSec = 0; ayarOnceki = -1;
            Goster("ayar");
        }

        static float CetvelOran(int r) => r switch
        {
            1 => Tercihler.genelSes / 100f,
            2 => Tercihler.muzik / 100f,
            3 => Tercihler.ofis / 100f,
            6 => Tercihler.crt / 100f,
            _ => (Tercihler.fare - 1) / 9f,
        };

        static string CetvelYazi(int r) => r == 9 ? Tercihler.fare.ToString("0.0", CultureInfo.InvariantCulture)
            : (r == 2 || r == 3) && CetvelOran(r) == 0 ? "kapalı" : Mathf.RoundToInt(CetvelOran(r) * 100).ToString();

        static int KutuSecili(int r) => r switch
        {
            4 => Tercihler.konusma ? 0 : 1,
            5 => Tercihler.psx,
            7 => Tercihler.sarsinti ? 0 : 1,
            8 => Tercihler.cakar,
            _ => Tercihler.ters ? 0 : 1,
        };

        static int ayarOnceki = -1;

        static void AyarYenile()
        {
            if (ayarOnceki >= 0 && ayarOnceki != ayarSec) ArayuzAnimasyon.AyarSatir(ayarSec, ayarOnceki);
            ayarOnceki = ayarSec;
            for (int r = 1; r <= AyarSatirSayisi; r++)
            {
                Ac($"ayar.r{r}.vurgu", r - 1 == ayarSec);
                if (Array.IndexOf(CETVEL, r) >= 0)
                {
                    var c = B.R($"ayar.r{r}.cetvel");
                    Konum($"ayar.r{r}.top", new Vector2(CetvelOran(r) * c.sizeDelta.x, 0));
                    Yaz($"ayar.r{r}.deger", CetvelYazi(r));
                }
                for (int k = 0; k < KUTU[r - 1]; k++) Ac($"ayar.r{r}.k{k + 1}.v", k == KutuSecili(r));
            }
        }

        static void CetvelAyarla(int r, float oran)
        {
            oran = Mathf.Clamp01(oran);
            float eski = CetvelOran(r);
            switch (r)
            {
                case 1: Tercihler.genelSes = Mathf.RoundToInt(oran * 20) * 5; break;
                case 2: Tercihler.muzik = Mathf.RoundToInt(oran * 20) * 5; break;
                case 3: Tercihler.ofis = Mathf.RoundToInt(oran * 20) * 5; break;
                case 6: Tercihler.crt = Mathf.RoundToInt(oran * 20) * 5; break;
                case 9: Tercihler.fare = Mathf.Round((1 + oran * 9) * 2) / 2; break;
            }
            Tercihler.Uygula(); AyarYenile();
            if (CetvelOran(r) != eski) ArayuzAnimasyon.AyarTopuz(r, eski, CetvelOran(r), B.R($"ayar.r{r}.cetvel").sizeDelta.x);
        }

        static void KutuSec(int satir, int k)
        {
            int r = satir + 1;
            switch (r)
            {
                case 4: Tercihler.konusma = k == 0; break;
                case 5: Tercihler.psx = Mathf.Clamp(k, 0, 2); break;
                case 7: Tercihler.sarsinti = k == 0; break;
                case 8: Tercihler.cakar = Mathf.Clamp(k, 0, 2); break;
                case 10: Tercihler.ters = k == 0; break;
                default: return;
            }
            Ses_(660);
            Tercihler.Uygula(); AyarYenile();
            ArayuzAnimasyon.AyarIsaret($"ayar.r{r}.k{k + 1}.v");
        }

        static void CetvelTik(int satir, PointerEventData e)
        {
            var c = B.R($"ayar.r{satir + 1}.cetvel");
            if (e != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(c, e.position, e.pressEventCamera, out var yerel))
                CetvelAyarla(satir + 1, (yerel.x - c.rect.xMin) / c.rect.width);
            AyarYenile();
        }

        static void AyarDegistir(int yon)
        {
            int r = ayarSec + 1;
            if (Array.IndexOf(CETVEL, r) >= 0) CetvelAyarla(r, CetvelOran(r) + yon * (r == 9 ? 0.5f / 9f : 0.05f));
            else KutuSec(ayarSec, (KutuSecili(r) + yon + KUTU[r - 1]) % KUTU[r - 1]);
            Ses_(440);
        }

        static void AyarKaydet() { Ses_(990); Tercihler.Kaydet(); Goster(ayarDonus); }

        static void AyarVazgec()
        {
            Ses_(440);
            (Tercihler.genelSes, Tercihler.muzik, Tercihler.ofis, Tercihler.konusma, Tercihler.psx, Tercihler.crt, Tercihler.sarsinti, Tercihler.cakar, Tercihler.fare, Tercihler.ters) = ayarYedek;
            Tercihler.Uygula();
            Goster(ayarDonus);
        }

        static void AyarGirdi()
        {
            if (Yukari) { ayarSec = (ayarSec + AyarSatirSayisi - 1) % AyarSatirSayisi; AyarYenile(); Ses_(440); }
            if (Asagi) { ayarSec = (ayarSec + 1) % AyarSatirSayisi; AyarYenile(); Ses_(440); }
            if (Sola) AyarDegistir(-1);
            if (Saga) AyarDegistir(1);
            if (Tamam) AyarKaydet();
            else if (Geri) AyarVazgec();
        }

        /// <summary>Test için: bir ayar satırını seçer.</summary>
        public static void AyarSatiri(int i) { ayarSec = i; AyarYenile(); }

        // ===================== Oyun sonu: geçiş + gazete =====================

        static SonBilgi son;
        static float gecisT;

        public static void SonEkrani(SonBilgi s)
        {
            son = s;
            gecisT = 0;
            fisler.Clear();
            Goster("gecis");
            bool polis = !s.kazandi && s.neden == "polis";
            Ac("gecis.kirmizi", polis); Ac("gecis.mavi", polis); Ac("gecis.baskin", polis);
            Ac("gecis.iflas", s.kazandi);
            Ac("gecis.damga", !s.kazandi && !polis);
            if (s.kazandi) Yaz("gecis.iflas.alt", $"{s.bolum.kod} — $0,00");
            if (!s.kazandi && !polis) B.I("gecis.damgaResim").sprite = B.damgalar[s.neden == "mesai" ? 1 : 2];
            GecisAnimasyon(0, Zaman.t);
        }

        /// <summary>Geçişi atlar (test ve Enter).</summary>
        public static void GecisiBitir() { if (Ekran == "gecis") GazeteGoster(); }

        static void GecisAnimasyon(float dt, float t)
        {
            gecisT += dt;
            var s = son;
            if (s == null) return;
            bool polis = !s.kazandi && s.neden == "polis";
            oyunMat.SetFloat("_Doyum", polis ? 1 : Mathf.Lerp(1, 0, gecisT / 0.25f));
            oyunMat.SetFloat("_Parlaklik", polis ? 1 : Mathf.Lerp(1, 0.7f, gecisT / 0.25f));
            // Mühür 0.25 sn'de yukarıdan iner, inince hafif sarsılır
            float k = Mathf.Clamp01((gecisT - 0.25f) / 0.2f);
            float olcek = Mathf.Lerp(1.8f, 1, k * k);
            float sars = k >= 1 ? Mathf.Max(0, 1 - (gecisT - 0.45f) * 5) * 8 : 0;
            float alfa = Mathf.Clamp01((gecisT - 0.25f) / 0.08f);
            foreach (var ad in new[] { "gecis.iflas", "gecis.damga" })
            {
                var r = B.R(ad);
                if (r == null) continue;
                r.localScale = Vector3.one * olcek;
                foreach (var g in r.GetComponentsInChildren<Graphic>()) { var cc = g.color; cc.a = alfa; g.color = cc; }
                Konum(ad, new Vector2(UnityEngine.Random.Range(-sars, sars), UnityEngine.Random.Range(-sars, sars)));
            }
            if (polis)
            {
                bool yer = Mathf.FloorToInt(gecisT / 0.15f) % 2 == 0;
                float a = 0.65f * Mathf.Max(0.25f, Tercihler.CakarCarpan);
                Renk("gecis.kirmizi", yer ? new Color(1, 0, 0, a) : new Color(0.08f, 0.27f, 1, a));
                Renk("gecis.mavi", yer ? new Color(0.08f, 0.27f, 1, a) : new Color(1, 0, 0, a));
                B.R("gecis.baskin").localScale = Vector3.one * (1 + 0.03f * Mathf.Sin(gecisT * 40) * Tercihler.CakarCarpan);
            }
            bool atla = Time.frameCount != gosterKare && (Tamam || Bas(KeyCode.Space));
            if (gecisT > 1.9f || atla) GazeteGoster();
        }

        static void GazeteGoster()
        {
            var s = son;
            Goster("son");
            var b = s.bolum;
            Yaz("son.tarih", $"26 Ekim {b.yil} Cuma — Yıl: 3 — Sayı: 417 — Fiyatı: 250.000 TL");
            Yaz("son.manset", s.manset);
            Yaz("son.spot", s.spot);
            bool polisFoto = !s.kazandi && s.neden != "mesai";
            B.C<RawImage>("son.foto").texture = B.gazeteFotolari[polisFoto ? 1 : 0];
            Yaz("son.fotoAlti", polisFoto
                ? "Mali Polis ekipleri buzlu camlı kapıyı omuzlayarak açtı. Stajyer faks makinesinin arkasında bulundu. (Foto: BG Ajans)"
                : "Şirketin eski CEO'su dün gece yarısı özel jetle \"iş seyahatine\" çıktı. (Foto: BG Ajans)");
            string metin = (s.metin ?? "").Trim();
            Yaz("son.harf", metin.Length > 0 ? metin.Substring(0, 1) : "");
            GovdeAkit(metin.Length > 1 ? metin.Substring(1) : "");
            Yaz("son.tablo.bas", $"Piyasa — {b.kod}");
            for (int i = 0; i < 7; i++)
            {
                bool v = i < s.tablo.Length;
                Yaz($"son.t{i + 1}.ad", v ? s.tablo[i].Item1 : "");
                Yaz($"son.t{i + 1}.d", v ? s.tablo[i].Item2 : "");
            }
            Yaz("son.kose.b", s.analistBaslik);
            Yaz("son.kose.p", s.analistSoz);
            for (int i = 0; i < 3; i++)
            {
                Ac($"son.ym{i + 1}.dolu", s.yildizlar[i]);
                Ac($"son.ym{i + 1}.bos", !s.yildizlar[i]);
                Yaz($"son.ym{i + 1}.y", $"<size=30>{new string('★', i + 1)}</size>\n{s.yildizEtiket[i]}");
                Renk($"son.ym{i + 1}.y", s.yildizlar[i] ? H("#6a3df0") : new Color(0, 0, 0, 0.35f));
            }
            Ac("son.baskin", !s.kazandi);
            if (!s.kazandi)
            {
                var sp = B.damgalar[s.neden == "polis" ? 0 : s.neden == "mesai" ? 1 : 2];
                var r = B.R("son.baskin");
                r.GetComponentInChildren<Image>().sprite = sp;
                r.sizeDelta = new Vector2(sp.rect.width - 128, sp.rect.height - 128);
            }
            Ac("son.polis", !s.kazandi && s.neden == "polis");
            Yaz("son.not", s.not);
            Ac("son.tekrar", s.kazandi); Ac("son.sema", s.kazandi); Ac("son.sonraki", s.kazandi && s.sonrakiVar); Ac("son.final", s.final);
            Ac("son.k.sema", !s.kazandi); Ac("son.k.tekrar", !s.kazandi);
        }

        /// <summary>Gazete gövdesi: ilk üç satır büyük baş harfin yanında, kalanı tam genişlikte.</summary>
        static void GovdeAkit(string metin)
        {
            var a = B.T("son.yazi1"); var b = B.T("son.yazi2");
            if (!taban.TryGetValue("son.yazi1", out var v)) return;
            var boy = tabanBoy["son.yazi1"];
            float harf = Gen("son.harf") + 10;
            float satir = a.fontSize * 1.4f;
            float ust = v.y + boy.y / 2; // kutunun üstü (anchoredPosition y, yukarısı +)
            a.rectTransform.sizeDelta = new Vector2(boy.x - harf, satir * 3);
            a.rectTransform.anchoredPosition = new Vector2(v.x + harf / 2, ust - satir * 1.5f);
            a.verticalOverflow = VerticalWrapMode.Truncate;
            b.rectTransform.sizeDelta = new Vector2(boy.x, boy.y);
            b.rectTransform.anchoredPosition = new Vector2(v.x, ust - satir * 3 - boy.y / 2);
            onceki.Remove(a); onceki.Remove(b);
            Akis(a, b, metin);
        }

        static void SonGirdi()
        {
            var s = son;
            if (s == null) return;
            if (Tamam) { Ses_(990); if (s.kazandi && (s.sonrakiVar || s.final)) sonrakiTik?.Invoke(); else tekrarTik?.Invoke(); }
            else if (Bas(KeyCode.R)) { Ses_(990); tekrarTik?.Invoke(); }
            else if (Geri) { Ses_(440); semaTik?.Invoke(); }
        }
    }
}
