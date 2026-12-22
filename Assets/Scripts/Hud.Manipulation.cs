using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Bilgisayardaki sahte haber penceresi (üç minigame) ve kırmızı hattaki arama kartı (Game.Manipulation.cs).
    /// Arayüz prefab'ında yer almazlar: oyun ekranının üstüne koddan kurulur, yazı tipleri prefab'daki parçalardan alınır
    /// (modem penceresinin DOS yazısı, altyazının ve elektrik levhasının yazısı).
    /// </summary>
    public static partial class Hud
    {
        static UIBindings mpB;
        static RectTransform mpPc, mpTel;
        static UIShape mpPcSekil, mpTelSekil;
        static Text mpPcBaslik, mpPcUst, mpPcBuyuk, mpPcGovde, mpPcAlt;
        static Text mpTelBaslik, mpTelKim, mpTelSoz, mpTelAlt;
        static readonly Text[] mpTelSec = new Text[3], mpTelTus = new Text[3];

        const float PC_X = 470, PC_Y = 230, PC_W = 980, PC_H = 450;
        const float TEL_X = 540, TEL_Y = 180, TEL_W = 840, TEL_H = 548;

        static Font PrefabFontu(string parca)
        {
            var t = B.Var(parca) ? B.T(parca) : null;
            return t != null && t.font != null ? t.font : UI.Font;
        }

        static Text MpYazi(RectTransform ebeveyn, Font f, int boy, Color renk, TextAnchor hiza, float x, float y, float w, float h, bool sar = false)
        {
            var t = UI.Yazi(ebeveyn, "", boy, renk, hiza);
            t.font = f;
            if (sar) t.horizontalOverflow = HorizontalWrapMode.Wrap;
            UI.SolUst(t.rectTransform, x, y, w, h);
            return t;
        }

        static void ManipulasyonKur()
        {
            if (mpB == B && mpPc != null) return;
            mpB = B;
            var kok = B.R("oyun");
            SaatKur(kok);   // Hud.Clock.cs: mesai saati panosu (en altta kalsın)
            var dos = PrefabFontu("olay.modem.yazi");
            var dosKalin = PrefabFontu("olay.modem.baslik");
            var levha = PrefabFontu("olay.kesinti.b");
            var soz = PrefabFontu("hud.altyazi.soz");

            // ---- Bilgisayar penceresi: modem penceresiyle aynı DOS görünümü ----
            mpPc = UI.Kutu(kok, "mini.pc");
            UI.SolUst(mpPc, PC_X, PC_Y, PC_W, PC_H);
            var golge = UI.Panel(mpPc, new Color(0, 0, 0, 0.6f), "Golge").rectTransform;
            UI.SolUst(golge, 16, 16, PC_W, PC_H);
            mpPcSekil = UI.Sekil(mpPc, PC_H);
            mpPcBaslik = MpYazi(mpPc, dosKalin, 30, Color.white, TextAnchor.MiddleLeft, 24, 6, PC_W - 48, 48);
            mpPcUst = MpYazi(mpPc, dos, 26, UI.Hex("#55ffff"), TextAnchor.UpperLeft, 30, 74, PC_W - 60, 36);
            mpPcBuyuk = MpYazi(mpPc, dosKalin, 58, Color.white, TextAnchor.MiddleCenter, 20, 112, PC_W - 40, 92);
            mpPcGovde = MpYazi(mpPc, dos, 28, UI.Hex("#eeeeee"), TextAnchor.UpperLeft, 30, 210, PC_W - 60, 160);
            mpPcGovde.lineSpacing = 1.15f;
            mpPcAlt = MpYazi(mpPc, dos, 22, UI.Hex("#ffff55"), TextAnchor.MiddleLeft, 30, PC_H - 44, PC_W - 60, 32);
            mpPc.gameObject.SetActive(false);

            // ---- Arama kartı: kâğıt, kırmızı başlık ----
            mpTel = UI.Kutu(kok, "mini.tel");
            UI.SolUst(mpTel, TEL_X, TEL_Y, TEL_W, TEL_H);
            var tg = UI.Panel(mpTel, new Color(0, 0, 0, 0.55f), "Golge").rectTransform;
            UI.SolUst(tg, 14, 14, TEL_W, TEL_H);
            mpTelSekil = UI.Sekil(mpTel, TEL_H);
            mpTelBaslik = MpYazi(mpTel, levha, 40, Color.white, TextAnchor.MiddleLeft, 30, 6, TEL_W - 60, 60);
            mpTelKim = MpYazi(mpTel, levha, 52, UI.Hex("#121212"), TextAnchor.UpperLeft, 34, 88, TEL_W - 68, 62);
            mpTelSoz = MpYazi(mpTel, soz, 30, UI.Hex("#3a3a3a"), TextAnchor.UpperLeft, 34, 154, TEL_W - 68, 90, true);
            mpTelSoz.fontStyle = FontStyle.Italic;
            for (int i = 0; i < 3; i++)
            {
                mpTelSec[i] = MpYazi(mpTel, soz, 26, UI.Hex("#121212"), TextAnchor.MiddleLeft, 108, 252 + i * 74, TEL_W - 146, 66, true);
                mpTelTus[i] = MpYazi(mpTel, dosKalin, 32, UI.Hex("#121212"), TextAnchor.MiddleCenter, 34, 261 + i * 74, 52, 48);
                mpTelTus[i].text = (i + 1).ToString();
            }
            mpTelAlt = MpYazi(mpTel, dos, 20, UI.Hex("#7a1010"), TextAnchor.MiddleLeft, 34, TEL_H - 40, TEL_W - 68, 30);
            mpTel.gameObject.SetActive(false);

            // ---- Kırmızı bölge uyarı şeridi: ekranın üstünde, küçük ----
            suKok = UI.Kutu(kok, "uyari.sinir");
            UI.SolUst(suKok, SU_X, SU_Y, SU_W, SU_H);
            suSekil = UI.Sekil(suKok, SU_H);
            suYazi = MpYazi(suKok, soz, 23, Color.white, TextAnchor.MiddleCenter, 60, 4, SU_W - 76, SU_H - 14);
            suYazi.supportRichText = true;
            suKok.gameObject.SetActive(false);
        }

        /// <summary>Her kare (oyun ekranında): açık minigame'i ya da arama kartını çizer.</summary>
        public static void Manipulasyon(Game g, GameState o, float t)
        {
            if (B == null || !B.Var("oyun")) return;
            ManipulasyonKur();
            bool pc = g.MiniAcik, tel = g.CagriAcik;
            if (mpPc.gameObject.activeSelf != pc) mpPc.gameObject.SetActive(pc);
            if (mpTel.gameObject.activeSelf != tel) mpTel.gameObject.SetActive(tel);
            if (pc) PcPencere(g, t);
            if (tel) TelKart(g, t);
            SinirUyari(o, t);
            SaatCiz(o, t);
        }

        // ---------- Kırmızı bölge: önce küçük "sınır aşıldı" uyarısı; sarıya dönülmezse doğrudan klasik Mali Polis bandı ----------
        static RectTransform suKok;
        static UIShape suSekil;
        static Text suYazi;
        static bool polisBandi;
        const float SU_W = 860, SU_H = 62, SU_X = (1920 - SU_W) / 2, SU_Y = 26;

        /// <summary>Test için: üstteki küçük uyarı şeridi / klasik polis bandı görünüyor mu.</summary>
        public static bool SinirSeridiAcik => suKok != null && suKok.gameObject.activeSelf;
        public static bool PolisBandiAcik => polisBandi;

        static void SinirUyari(GameState o, float t)
        {
            var A = sonAyar;
            bool durdu = o.durdurma > 0;
            // Sınır aşıldı: kırmızıdasın ama polis henüz yok (sarıya dönersen bir şey olmaz); alarm başlayınca klasik bant (Hud.Game.cs)
            bool acik = A != null && !o.alarm && !durdu && o.sinirT > 0 && o.Bolge(A, o.gHiz) == "kirmizi";
            if (suKok.gameObject.activeSelf != acik) suKok.gameObject.SetActive(acik);
            if (!acik) return;
            // TV'nin "son dakika" bandı açıksa onun altına iner
            float y = TvBandiAcik ? 192 : SU_Y;
            if (!Mathf.Approximately(suKok.anchoredPosition.y, -y)) UI.SolUst(suKok, SU_X, y, SU_W, SU_H);
            var s = suSekil;
            s.Temizle();
            var vurgu = UI.Hex("#ffb020");
            bool yanik = Mathf.FloorToInt(t * 2.5f) % 2 == 0;
            s.Dortgen(0, 0, SU_W, SU_H, new Color(0.1f, 0.07f, 0.02f, 0.86f));
            s.Dortgen(0, 0, 8, SU_H, vurgu);
            s.Dortgen(24, SU_H / 2 - 13, 20, 20, yanik ? vurgu : new Color(vurgu.r * 0.35f, vurgu.g * 0.35f, vurgu.b * 0.35f, 1));
            // Alttaki ince çubuk: Mali Polis alarmına kalan süre
            float oran = 1 - Mathf.Clamp01(o.sinirT / Mathf.Max(0.01f, A.sinirUyari));
            s.Dortgen(8, SU_H - 6, (SU_W - 8) * oran, 6, vurgu);
            Yaz2(suYazi, Rk("<b>SINIR AŞILDI</b>", "#ffc957") + "  ·  düşüş çok hızlı, sarıya dön");
        }

        static string Rk(string metin, string renk) => $"<color={renk}>{metin}</color>";

        static void PcPencere(Game g, float t)
        {
            var m = g.mini;
            var s = mpPcSekil;
            s.Temizle();
            s.Dortgen(0, 0, PC_W, PC_H, UI.Hex("#0a1aa6"));
            var cyan = UI.Hex("#55ffff");
            MpCerceve(s, 0, 0, PC_W, PC_H, 2, cyan);
            MpCerceve(s, 5, 5, PC_W - 10, PC_H - 10, 2, cyan);
            s.Dortgen(7, 7, PC_W - 14, 50, UI.Hex(m.tur == MiniGameType.Moderator ? "#ff5555" : "#aa00aa"));
            // Süre çubuğu
            float sure = m.SureOran;
            s.Dortgen(30, PC_H - 74, PC_W - 60, 14, UI.Hex("#050c5c"));
            s.Dortgen(30, PC_H - 74, (PC_W - 60) * sure, 14, sure < 0.3f && Mathf.FloorToInt(t * 6) % 2 == 0 ? UI.Hex("#ff5555") : cyan);
            string ag = g.Bolum != null ? g.Bolum.ag : "İFLAS-NET 98";

            switch (m)
            {
                case Typewriter d: DaktiloCiz(d, ag, t); break;
                case Timing z: ZamanlamaCiz(z, ag, s); break;
                case Moderator md: ModeratorCiz(md, ag, s, t); break;
            }
        }

        static void MpCerceve(UIShape s, float x, float y, float w, float h, float k, Color c)
        {
            s.Dortgen(x, y, w, k, c); s.Dortgen(x, y + h - k, w, k, c);
            s.Dortgen(x, y, k, h, c); s.Dortgen(x + w - k, y, k, h, c);
        }

        static void DaktiloCiz(Typewriter d, string ag, float t)
        {
            Yaz2(mpPcBaslik, $"■ {ag} · SON DAKİKA GÖNDERİSİ");
            Yaz2(mpPcUst, "Manşeti yaz, gönder. Yanlış tuş manşete aynen basılır!");
            var sb = new StringBuilder();
            int sira = d.Siradaki;
            bool yan = Mathf.FloorToInt(t * 4) % 2 == 0;
            for (int i = 0; i < d.gorunen.Length; i++)
            {
                string c = d.gorunen[i].ToString();
                if (i == sira) sb.Append(Rk(c == " " ? "_" : c, yan ? "#ffff55" : "#aa9900"));
                else if (d.hatali.Contains(i)) sb.Append(Rk(c, "#ff5555"));
                else if (sira < 0 || i < sira) sb.Append(Rk(c, "#ffffff"));
                else sb.Append(Rk(c, "#4a5fd8"));
            }
            Yaz2(mpPcBuyuk, sb.ToString());
            string sonraki = "";
            if (sira >= 0)
            {
                char h = d.metin[sira], sade = MiniGame.Sade(h);
                sonraki = sade != h && char.IsLetter(h) ? $"{h} (ya da {sade})" : h.ToString();
            }
            string hata = new string('■', d.hata) + new string('□', Mathf.Max(0, d.hataSiniri + 1 - d.hata));
            Yaz2(mpPcGovde, $"SIRADAKİ TUŞ:  {Rk("[ " + sonraki + " ]", "#ffff55")}\n" +
                            $"YAZIM HATASI:  {Rk(hata, d.hata > 0 ? "#ff5555" : "#55ffff")}   {Rk($"{d.sira}/{d.harfler.Count} harf", "#aaaaaa")}");
            Yaz2(mpPcAlt, "Klavyeyle yaz  ·  Esc: kalk");
        }

        static void ZamanlamaCiz(Timing z, string ag, UIShape s)
        {
            Yaz2(mpPcBaslik, $"■ {ag} · HABERİ GAZETELERE GEÇ");
            Yaz2(mpPcUst, "İmleç yeşildeyken gönder. Ortası = büyük manşet!");
            Yaz2(mpPcBuyuk, "");
            var sb = new StringBuilder();
            for (int i = 0; i < Hud_GAZETE.Length; i++)
            {
                string ad = Hud_GAZETE[i].PadRight(16);
                float p = z.puan[i];
                string durum = p >= 0 ? (p > 0 ? Rk($"[+] MANŞET %{Mathf.RoundToInt(p * 100)}", "#55ff55") : Rk("[-] ÇÖPE GİTTİ", "#ff5555"))
                    : i == z.tur_ ? Rk(">> ŞİMDİ", "#ffff55") : Rk(".. sırada", "#8899ff");
                sb.Append(ad).Append(durum).Append('\n');
            }
            Yaz2(mpPcGovde, sb.ToString());
            // İz: koyu şerit, yeşil bölge, beyaz imleç (gönderince donar)
            float x0 = 30, w = PC_W - 60, y = 128, h = 64;
            s.Dortgen(x0, y, w, h, UI.Hex("#050c5c"));
            s.Dortgen(x0 + w * (z.bolge - z.genislik / 2), y, w * z.genislik, h, UI.Hex("#11935a"));
            s.Dortgen(x0 + w * z.bolge - 2, y, 4, h, UI.Hex("#55ff55"));
            s.Dortgen(x0 + w * z.imlec - 5, y - 8, 10, h + 16, z.bekle > 0 ? UI.Hex("#ffff55") : Color.white);
            Yaz2(mpPcAlt, "[Boşluk / E / Tık] GÖNDER  ·  Esc: kalk");
        }

        static readonly string[] Hud_GAZETE = BorsaciPanigi.Timing.GAZETELER;

        static void ModeratorCiz(Moderator md, string ag, UIShape s, float t)
        {
            Yaz2(mpPcBaslik, $"■ {ag} · FORUM: MODERATÖR SİLİYOR!");
            Yaz2(mpPcUst, "Silineni rakamıyla hemen yeniden yapıştır!");
            var sb = new StringBuilder();
            int n = md.basliklar.Length;
            for (int i = 0; i < n; i++)
            {
                string b = md.basliklar[i];
                if (b.Length > 24) b = b.Substring(0, 24);
                sb.Append($"[{i + 1}] ").Append(b.PadRight(26));
                sb.Append(md.canli[i] ? Rk("YAYINDA", "#55ff55") : Rk($"SİLİNDİ: {i + 1}'e bas!", Mathf.FloorToInt(t * 5) % 2 == 0 ? "#ff5555" : "#ffaaaa"));
                sb.Append('\n');
                // Satır zemini: silinen kırmızı, yeniden yapıştırılan bir an yeşil parlar
                float y = 210 + i * 32.2f;
                var zemin = !md.canli[i] ? UI.Hex("#7a0000", 0.8f) : Color.Lerp(new Color(0, 0, 0, 0), UI.Hex("#11935a"), md.isik[i]);
                if (zemin.a > 0.01f) s.Dortgen(24, y, PC_W - 48, 32, zemin);
            }
            Yaz2(mpPcGovde, sb.ToString());
            // Yayında kalanların oranı: büyük gösterge
            int oran = Mathf.RoundToInt(md.Oran * 100);
            Yaz2(mpPcBuyuk, Rk($"YAYINDA %{oran}", oran >= 75 ? "#55ff55" : oran >= 50 ? "#ffff55" : "#ff5555"));
            Yaz2(mpPcAlt, $"[1-{n}] yeniden yapıştır  ·  Esc: kalk");
        }

        static void TelKart(Game g, float t)
        {
            var a = InvestorHotline.ARAYANLAR[g.cagriArayan];
            var s = mpTelSekil;
            s.Temizle();
            s.Dortgen(0, 0, TEL_W, TEL_H, UI.Hex("#f3f1e7"));
            s.Dortgen(0, 0, TEL_W, 72, UI.Hex("#d4202c"));
            MpCerceve(s, 0, 0, TEL_W, TEL_H, 3, UI.Hex("#121212"));
            // Cevap tuşları: kâğıda basılı klavye tuşları; imlecin üstünde durduğu cevap sarı vurgulanır
            int uzerinde = CagriSecenegi(TestFare ?? (Vector2)Input.mousePosition);
            for (int i = 0; i < 3; i++)
            {
                float y = 261 + i * 74;
                if (i == uzerinde) s.Dortgen(28, y - 7, TEL_W - 56, 62, UI.Hex("#f1e26a"));
                s.Dortgen(34, y, 52, 48, UI.Hex("#121212"));
                s.Dortgen(37, y + 3, 46, 42, UI.Hex("#ffd400"));
                s.Dortgen(34, y + 62, TEL_W - 68, 1, UI.Hex("#c9cbc4"));
            }
            // Süre: Mali Polis'in sabrı
            float oran = Mathf.Clamp01(g.cagriKalan / InvestorHotline.SURE);
            s.Dortgen(34, TEL_H - 60, TEL_W - 68, 12, UI.Hex("#e2ded0"));
            s.Dortgen(34, TEL_H - 60, (TEL_W - 68) * oran, 12, oran < 0.35f && Mathf.FloorToInt(t * 6) % 2 == 0 ? UI.Hex("#121212") : UI.Hex("#d4202c"));

            Yaz2(mpTelBaslik, "KIRMIZI HAT · YATIRIMCI ARIYOR");
            Yaz2(mpTelKim, a.kim);
            Yaz2(mpTelSoz, "“" + InvestorHotline.Soz(g.cagriArayan, g.Bolum != null ? g.Bolum.kod : "") + "”");
            for (int i = 0; i < 3; i++)
                Yaz2(mpTelSec[i], InvestorHotline.CevapMetni(g.cagriSira[i], g.cagriCesit));
            Yaz2(mpTelAlt, $"Fare ya da 1-2-3 · borsa ve polis bekliyor · hat {Mathf.CeilToInt(Mathf.Max(0, g.cagriKalan))} sn");
        }

        // ---------- Fareyle seçim ----------
        /// <summary>Test için: imleç burada sayılır (ekran görüntüsünde üstüne gelinen cevap görünsün).</summary>
        public static Vector2? TestFare;

        static Camera TuvalKamerasi()
        {
            var c = mpTel != null ? mpTel.GetComponentInParent<Canvas>() : null;
            if (c != null) c = c.rootCanvas;
            return c == null || c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera;
        }

        /// <summary>Ekrandaki nokta arama kartının hangi cevabının üstünde (0-2; yoksa -1).</summary>
        public static int CagriSecenegi(Vector2 ekran)
        {
            if (mpTel == null || !mpTel.gameObject.activeInHierarchy) return -1;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mpTel, ekran, TuvalKamerasi(), out var p)) return -1;
            float x = p.x, y = -p.y;   // kartın sol-üstünden
            if (x < 30 || x > TEL_W - 30) return -1;
            for (int i = 0; i < 3; i++)
                if (y >= 254 + i * 74 && y < 254 + i * 74 + 66) return i;
            return -1;
        }

        /// <summary>i. cevabın ortasının ekrandaki yeri (test için).</summary>
        public static Vector2 CagriSecenekNoktasi(int i)
        {
            var dunya = mpTel.TransformPoint(new Vector3(TEL_W / 2, -(254 + i * 74 + 33), 0));
            return RectTransformUtility.WorldToScreenPoint(TuvalKamerasi(), dunya);
        }

        /// <summary>Kod kutusundaki yazı: değişmediyse dokunma (her kare yeniden yerleşim olmasın).</summary>
        static void Yaz2(Text t, string metin)
        {
            if (t != null && t.text != metin) t.text = metin;
        }
    }
}
