using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>Bölümler arası hikaye: belgeler masaya düşer, yazıları basılır, okunan kenardaki yığına itilir.</summary>
    public static partial class Hud
    {
        static StoryScene hikaye;
        static Action hikayeBitti;
        static int hikKare = -1;
        static float hikT, hikYazi, hikYaziToplam, hikBekle;
        static string hikMetinAd, hikMetin;
        static readonly List<RectTransform> yigin = new List<RectTransform>();
        static readonly Dictionary<Graphic, Color> asilRenk = new Dictionary<Graphic, Color>();
        const int HIK_AZAMI = 6;

        public static bool HikayeOynuyor => Ekran == "hikaye";

        static string BelgeAdi(DocumentType b) => b switch
        {
            DocumentType.Teletekst => "hik.tv",
            DocumentType.Gazete => "hik.gazete",
            DocumentType.Faks => "hik.faks",
            DocumentType.Polaroid => "hik.polaroid",
            DocumentType.Rapor => "hik.rapor",
            _ => "hik.pager",
        };

        /// <summary>Belge ortaya gelince: tasarım pikseli merkez, açı, ölçek.</summary>
        static Vector3 OdakYeri(DocumentType b) => b switch
        {
            DocumentType.Teletekst => new Vector3(960, 560, -1.5f),
            DocumentType.Gazete => new Vector3(960, 560, 2.5f),
            DocumentType.Faks => new Vector3(960, 520, -2),
            DocumentType.Polaroid => new Vector3(960, 540, 4),
            DocumentType.Rapor => new Vector3(960, 545, 1),
            _ => new Vector3(960, 540, -6),
        };

        static float OdakOlcek(DocumentType b) => b switch { DocumentType.Polaroid => 1.45f, DocumentType.Pager => 2.5f, DocumentType.Faks => 1.3f, DocumentType.Gazete => 1.25f, DocumentType.Teletekst => 1.15f, _ => 1.15f };

        /// <summary>Okunan belgelerin yığındaki yerleri (merkez x, y, açı).</summary>
        static readonly Vector3[] YIGIN =
        {
            new Vector3(300, 770, -12), new Vector3(1630, 790, 10), new Vector3(290, 330, 8),
            new Vector3(1640, 320, -9), new Vector3(960, 900, 3), new Vector3(960, 170, -4),
        };
        const float YIGIN_OLCEK = 0.42f;

        static void Yerles(RectTransform r, Vector3 yer, float olcek)
        {
            r.anchoredPosition = new Vector2(yer.x, -yer.y);
            r.localEulerAngles = new Vector3(0, 0, -yer.z);
            r.localScale = Vector3.one * olcek;
        }

        /// <summary>Hikaye sahnesini oynatır; bitince ya da Esc ile geçilince bitince çağrılır.</summary>
        public static void Hikaye(StoryScene s, Action bitince)
        {
            if (B == null || s == null || s.kareler.Length == 0) { bitince?.Invoke(); return; }
            hikaye = s; hikayeBitti = bitince; hikKare = -1;
            yigin.Clear();
            foreach (var b in (DocumentType[])Enum.GetValues(typeof(DocumentType))) { var r = B.R(BelgeAdi(b)); if (r != null) { Karart(r, false); r.gameObject.SetActive(false); } }
            Yaz("hik.kart.ust", s.kartUst); Yaz("hik.kart.ad", s.kartAd);
            for (int i = 0; i < HIK_AZAMI; i++) { Ac("hik.i" + i, i < s.kareler.Length); Renk("hik.i" + i, H("#333333")); }
            Goster("hikaye");
            HikayeSonraki();
        }

        /// <summary>Test için: belirli bir adıma atlar.</summary>
        public static void HikayeKareye(int k) { while (HikayeOynuyor && hikKare < k) HikayeSonraki(); YaziyiBitir(); }

        static void HikayeSonraki()
        {
            if (hikaye == null) return;
            if (hikKare >= 0 && hikKare < hikaye.kareler.Length)
            {
                var eski = B.R(BelgeAdi(hikaye.kareler[hikKare].tur));
                YiginaIt(eski, hikaye.kareler[hikKare].tur);
            }
            hikKare++;
            if (hikKare >= hikaye.kareler.Length) { HikayeBitir(); return; }
            for (int i = 0; i < HIK_AZAMI; i++) Renk("hik.i" + i, i <= hikKare ? H("#ffb22e") : H("#333333"));
            BelgeGoster(hikaye.kareler[hikKare]);
        }

        static void YiginaIt(RectTransform r, DocumentType tur)
        {
            if (r == null) return;
            int i = Mathf.Min(yigin.Count, YIGIN.Length - 1);
            var odak = OdakYeri(tur); float odakO = OdakOlcek(tur);
            var hedef = YIGIN[i];
            float hedefO = YIGIN_OLCEK * (tur == DocumentType.Pager ? 2.2f : tur == DocumentType.Polaroid ? 1.6f : 1);
            Yerles(r, hedef, hedefO);
            Karart(r, true);
            yigin.Add(r);
            if (Game.O != null && !Game.O.testModu && tur != DocumentType.Pager && tur != DocumentType.Teletekst) GameAudio.Kagit(0.5f);
            UIAnimations.HikayeYigin(r, new Vector2(odak.x - hedef.x, odak.y - hedef.y), odak.z - hedef.z, odakO / hedefO);
        }

        /// <summary>Yığındaki belgeler kararır (masanın gölgesinde kalır).</summary>
        static void Karart(RectTransform r, bool karanlik)
        {
            foreach (var g in r.GetComponentsInChildren<Graphic>(true))
            {
                if (!asilRenk.TryGetValue(g, out var c)) asilRenk[g] = c = g.color;
                g.color = karanlik ? new Color(c.r * 0.55f, c.g * 0.55f, c.b * 0.5f, c.a) : c;
            }
        }

        static void BelgeGoster(StoryFrame k)
        {
            string ad = BelgeAdi(k.tur);
            var r = B.R(ad);
            Karart(r, false);
            r.gameObject.SetActive(true);
            // Yığının üstünde, etiket ve düğme ipuçlarının altında
            r.SetSiblingIndex(B.R("hik.kart").GetSiblingIndex() - 1);
            Yerles(r, OdakYeri(k.tur), OdakOlcek(k.tur));
            Texture Gorsel(string g)
            {
                int i = Array.IndexOf(BorsaciPanigi.Story.GORSELLER, g);
                return i >= 0 && B.hikayeGorselleri != null && i < B.hikayeGorselleri.Length ? B.hikayeGorselleri[i] : null;
            }
            hikMetinAd = null;
            float gecikme = 0.6f;
            // Belge masaya gelirken: kâğıt kayar, televizyon açılır (faksın ve çağrı cihazının kendi sesi var)
            if (Game.O != null && !Game.O.testModu)
            {
                if (k.tur == DocumentType.Teletekst) GameAudio.TvAc();
                else if (k.tur != DocumentType.Faks && k.tur != DocumentType.Pager) GameAudio.Kagit();
            }
            switch (k.tur)
            {
                case DocumentType.Teletekst:
                    Yaz("hik.tv.bas", "P101 BORSA TV TELETEKST"); Yaz("hik.tv.saat", k.ust); Yaz("hik.tv.baslik", k.baslik); Yaz("hik.tv.kayan", k.alt);
                    // bant ekrana sığmazsa sondaki kalemler düşer
                    var kt = B.T("hik.tv.kayan"); string bant = k.alt ?? "";
                    while (kt.preferredWidth > kt.rectTransform.sizeDelta.x && bant.Contains("   ")) { bant = bant.Substring(0, bant.LastIndexOf("   ")); Yaz("hik.tv.kayan", bant); }
                    hikMetinAd = "hik.tv.metin"; gecikme = 0.75f;
                    break;
                case DocumentType.Gazete:
                    Yaz("hik.gazete.tarih", k.ust); Yaz("hik.gazete.manset", k.baslik); Yaz("hik.gazete.spot", k.metin);
                    B.C<RawImage>("hik.gazete.foto").texture = Gorsel(k.gorsel);
                    break;
                case DocumentType.Faks:
                    Yaz("hik.faks.ust", k.ust); Yaz("hik.faks.imza", k.alt);
                    hikMetinAd = "hik.faks.metin"; gecikme = 1.0f;
                    if (Game.O != null && !Game.O.testModu) GameAudio.Faks();
                    break;
                case DocumentType.Polaroid:
                    B.C<RawImage>("hik.polaroid.foto").texture = Gorsel(k.gorsel);
                    hikMetinAd = "hik.polaroid.yazi"; gecikme = 0.7f;
                    break;
                case DocumentType.Rapor:
                    Yaz("hik.rapor.konu", k.baslik);
                    B.C<RawImage>("hik.rapor.foto").texture = Gorsel(k.gorsel);
                    hikMetinAd = "hik.rapor.metin"; gecikme = 0.8f;
                    break;
                case DocumentType.Pager:
                    Yaz("hik.pager.ust", "1 YENİ MESAJ"); Yaz("hik.pager.saat", k.ust);
                    hikMetinAd = "hik.pager.yazi"; gecikme = 0.9f;
                    break;
            }
            hikMetin = k.tur == DocumentType.Gazete ? null : k.metin;
            // Faks: imza metnin bittiği yerin altına gelir
            if (k.tur == DocumentType.Faks && taban.TryGetValue("hik.faks.imza", out var iv) && taban.TryGetValue("hik.faks.metin", out var mv))
            {
                var mt = B.T("hik.faks.metin"); mt.text = k.metin;
                float ust = mv.y + tabanBoy["hik.faks.metin"].y / 2;
                float alt = ust - mt.preferredHeight - 14;
                Konum("hik.faks.imza", new Vector2(0, Mathf.Min(0, alt - tabanBoy["hik.faks.imza"].y / 2 - iv.y)));
            }
            if (hikMetinAd != null) Yaz(hikMetinAd, "");
            hikYaziToplam = hikMetin?.Length ?? 0;
            hikYazi = -gecikme * 40;
            hikT = 0;
            hikBekle = 2.6f + Mathf.Clamp((hikMetin ?? k.metin ?? "").Length / 30f, 1, 4);
            UIAnimations.HikayeBelge(k.tur, r, hikKare == 0);
        }

        static void YaziyiBitir()
        {
            if (hikMetinAd != null && hikMetin != null) { hikYazi = hikYaziToplam; Yaz(hikMetinAd, hikMetin); }
        }

        static bool YaziBitti => hikMetin == null || hikYazi >= hikYaziToplam;

        static void HikayeGuncelle(float dt, bool girdi)
        {
            if (hikaye == null) return;
            hikT += dt;
            if (!YaziBitti)
            {
                int once = Mathf.FloorToInt(hikYazi);
                hikYazi += dt * 40;
                int simdi = Mathf.Clamp(Mathf.FloorToInt(hikYazi), 0, hikMetin.Length);
                if (simdi > 0 && simdi != once) Yaz(hikMetinAd, hikMetin.Substring(0, simdi));
                if (simdi / 4 != Mathf.Max(0, once) / 4 && Game.O != null && !Game.O.testModu && hikaye.kareler[hikKare].tur != DocumentType.Polaroid) GameAudio.Tok(1.5f);
                if (simdi >= hikMetin.Length) hikT = 0;
            }
            else if (hikT > hikBekle) { HikayeSonraki(); return; }
            if (!girdi) return;
            if (Geri) { HikayeBitir(); return; }
            if (Tamam || Bas(KeyCode.Space)) HikayeIleri();
        }

        static void HikayeIleri()
        {
            if (!YaziBitti) YaziyiBitir();
            else HikayeSonraki();
        }

        static void HikayeBitir()
        {
            var s = hikaye; var f = hikayeBitti;
            hikaye = null; hikayeBitti = null;
            if (s != null) BorsaciPanigi.Story.Isaretle(s);
            f?.Invoke();
        }
    }
}
