using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Menü koreografisi: ekran girişleri, ekranlar arası geçişler ve seçim animasyonları.
    /// Sayılar önizlemedeki koreografi.js ile aynı (docs/Design/animasyon). Konum tasarım pikseli (y aşağı), açı derece (saat yönü).
    /// Hud.cs bu sınıfı çağırır; tek başına bir şey değiştirmez, kapatmak için Etkin = false yeter.
    /// </summary>
    public static class UIAnimations
    {
        /// <summary>Animasyonları aç/kapat (kapalıyken arayüz eskisi gibi anında değişir).</summary>
        public static bool Etkin = true;

        static UIBindings B;
        static UIAnimator A;

        public static void Bagla(UIBindings b)
        {
            B = b;
            A = b.GetComponent<UIAnimator>();
            if (A == null) A = b.gameObject.AddComponent<UIAnimator>();
            // DOS penceresi açılırken içindeki yazılar da birlikte büyüsün: yazıları pencereye bağla
            var dos = R("dur.dos");
            if (dos != null)
            {
                var adlar = new List<string> { "dur.bar1", "dur.bar2", "dur.bar3", "dur.h1", "dur.h2", "dur.alt" };
                for (int i = 1; i <= 5; i++) { adlar.Add($"dur.m{i}.ad"); adlar.Add($"dur.m{i}.h"); }
                for (int i = 1; i <= 9; i++) { adlar.Add($"dur.s{i}.ad"); adlar.Add($"dur.s{i}.d"); }
                foreach (var a in adlar) { var r = R(a); if (r != null) r.SetParent(dos, true); }
                // tıklama alanları yazıların üstünde kalsın
                for (int i = 1; i <= 5; i++) R($"dur.m{i}.alan")?.SetAsLastSibling();
            }
        }

        static RectTransform R(string ad) => B != null && B.Var(ad) ? B.R(ad) : null;

        /// <summary>Kaydı olmayan ama ekranın altında adıyla duran nesne (ör. arka plan).</summary>
        static RectTransform Cocuk(string ekran, string ad) => R(ekran + "/" + ad) ?? R(ekran)?.Find(ad) as RectTransform;

        static bool Acik(string ad) { var r = R(ad); return r != null && r.gameObject.activeInHierarchy; }

        static void SesCal(System.Action f) { if (Game.O != null && !Game.O.testModu) NetEvents.Yerelde(f); }   // arayüz sesi: online'da yayılmaz

        // ===================== Ekranlar arası =====================

        static string KokAdi(string ekran) => ekran;

        /// <summary>Hud.Goster her ekran değişiminde çağırır. Eski ekranı çıkış animasyonu bitene kadar görünür tutar.</summary>
        static int bekleyenKare = -1, bekleyenNo;
        static string bekleyenEski;

        public static void EkranDegisti(string eski, string yeni)
        {
            if (!Etkin || A == null) return;
            // Aynı karede birden çok değişim (ör. duraklat → şema → ana): yalnızca ilkinden sonuncusuna tek geçiş
            if (Time.frameCount == bekleyenKare) eski = bekleyenEski;
            else { bekleyenKare = Time.frameCount; bekleyenEski = eski; }
            int no = ++bekleyenNo;
            if (eski == yeni) return;
            var yk = R(yeni);
            var ek = string.IsNullOrEmpty(eski) ? null : R(eski);
            A.Sifirla(yk);
            // Hud yazıları ve satırları bu karede doldurur: koreografi karenin sonunda başlar
            A.Sonra(0, () => { if (no == bekleyenNo) Gecis(eski, yeni, ek, yk); });
        }

        static void EskiyiTut(string eski, RectTransform ek, float sn)
        {
            if (ek == null) return;
            ek.gameObject.SetActive(true);
            A.Tiklanmaz(ek);
            A.Sonra(sn, () => { if (Hud.Ekran != eski && ek != null) { ek.gameObject.SetActive(false); A.Sifirla(ek); } });
        }

        static void Gecis(string eski, string yeni, RectTransform ek, RectTransform yk)
        {
            if (yeni == "jenerik")
            {
                // dosya masaya aşağıdan kayıp hafif dönerek oturur
                A.Gir(yk, new H { saydam = 0, sure = 0.35f });
                A.Gir(R("jen.kagit"), new H { konum = new Vector2(80, -1150), aci = -6, yay = SpringSettings.KAGIT, gecikme = 0.1f });
                A.Gir(R("jen.ipucu"), new H { saydam = 0, sure = 0.4f, gecikme = 0.8f });
                if (ek != null) { A.Cik(ek, new H { saydam = 0, sure = 0.3f }); EskiyiTut(eski, ek, 0.35f); }
            }
            else if (eski == "jenerik")
            {
                A.Cik(ek, new H { saydam = 0, sure = 0.35f }); EskiyiTut(eski, ek, 0.4f);
                A.Gir(yk, new H { saydam = 0, sure = 0.35f });
                if (yeni == "ana") AnaGiris(false); else if (yeni == "sema") SemaGiris(false);
            }
            else if (yeni == "hikaye")
            {
                A.Gir(yk, new H { saydam = 0, sure = 0.35f });
                HikayeGiris();
                if (ek != null) { A.Cik(ek, new H { saydam = 0, sure = 0.3f }); EskiyiTut(eski, ek, 0.35f); }
            }
            else if (eski == "hikaye")
            {
                A.Cik(ek, new H { saydam = 0, sure = 0.35f }); EskiyiTut(eski, ek, 0.4f);
                A.Gir(yk, new H { saydam = 0, sure = 0.35f });
                if (yeni == "faks") FaksGiris(); else if (yeni == "ana") AnaGiris(false); else if (yeni == "sema") SemaGiris(false);
            }
            else if (eski == "ana" && yeni == "sema")
            {
                float boy = B.ekranKoku.rect.height;   // tuval yüksekliği (16:9'da 1080, 4:3'te 1440)
                A.Cik(ek, new H { konum = new Vector2(0, -boy), yay = SpringSettings.YUMUSAK }); EskiyiTut(eski, ek, 1);
                A.Gir(yk, new H { konum = new Vector2(0, boy), yay = SpringSettings.YUMUSAK });
                SemaGiris(false);
            }
            else if (eski == "sema" && yeni == "ana")
            {
                float boy = B.ekranKoku.rect.height;
                A.Cik(ek, new H { konum = new Vector2(0, boy), yay = SpringSettings.YUMUSAK }); EskiyiTut(eski, ek, 1);
                A.Gir(yk, new H { konum = new Vector2(0, -boy), yay = SpringSettings.YUMUSAK });
                AnaGiris(true);
            }
            else if (yeni == "faks")
            {
                A.Gir(yk, new H { saydam = 0, sure = 0.25f });
                FaksGiris();
                if (ek != null) { A.Cik(ek, new H { saydam = 0, sure = 0.3f }); EskiyiTut(eski, ek, 0.35f); }
            }
            else if (eski == "faks" && yeni == "sema")
            {
                FaksCikis(); A.Cik(ek, new H { saydam = 0, sure = 0.3f, gecikme = 0.25f }); EskiyiTut(eski, ek, 0.6f);
                A.Gir(yk, new H { saydam = 0, sure = 0.3f });
                SemaGiris(true);
            }
            else if (eski == "faks" && yeni == "oyun")
            {
                FaksCikis(); A.Cik(ek, new H { saydam = 0, sure = 0.3f, gecikme = 0.2f }); EskiyiTut(eski, ek, 0.55f);
                HudGiris();
            }
            else if (eski == "ayar")
            {
                AyarCikis(); A.Cik(ek, new H { saydam = 0, sure = 0.25f, gecikme = 0.12f }); EskiyiTut(eski, ek, 0.4f);
                if (yeni == "ana") AnaGiris(true); else if (yeni == "duraklat") DurGiris();
            }
            else if (yeni == "duraklat")
            {
                A.Gir(yk, new H { saydam = 0, sure = 0.2f });
                DurGiris();
            }
            else if (eski == "duraklat" && yeni == "oyun")
            {
                DurCikis(); A.Cik(ek, new H { saydam = 0, sure = 0.2f, gecikme = 0.12f }); EskiyiTut(eski, ek, 0.35f);
            }
            else if (yeni == "ayar")
            {
                A.Gir(yk, new H { saydam = 0, sure = 0.15f });
                AyarGiris();
            }
            else if (eski == "gecis" && yeni == "son")
            {
                GazeteGiris();
            }
            else if (yeni == "gecis")
            {
                // kazanma/kaybetme geçişini Hud kendisi oynatır
            }
            else
            {
                A.Gir(yk, new H { saydam = 0, sure = 0.3f });
                if (yeni == "sema") SemaGiris(true);
                else if (yeni == "ana") AnaGiris(string.IsNullOrEmpty(eski) ? false : true);
                else if (yeni == "oyun") HudGiris();
                if (ek != null) { A.Cik(ek, new H { saydam = 0, sure = 0.3f }); EskiyiTut(eski, ek, 0.35f); }
            }
        }

        // ===================== Ana menü =====================

        static int anaSecili;

        static IEnumerable<string> AnaSatir(int i)
        {
            yield return $"ana.s{i}.ad"; yield return $"ana.s{i}.alt"; yield return $"ana.s{i}.no";
            yield return $"ana.s{i}.ok"; yield return $"ana.s{i}.fosfor"; yield return $"ana.s{i}.cizgi";
        }

        static void AnaGiris(bool hafif)
        {
            if (!hafif)
            {
                A.Gir(Cocuk("ana", "ana.arka"), new H { olcek = H.O(1.08f), sure = 1.6f, egri = Easing.CIKIS });
                A.Gir(R("ana.klasor"), new H { konum = new Vector2(-320, 140), aci = -9, yay = SpringSettings.KAGIT, gecikme = 0.05f, saydam = 0, saydamSure = 0.2f });
                A.Gir(R("ana.pager"), new H { konum = new Vector2(160, -420), aci = 28, yay = SpringSettings.ZIPLAK, gecikme = 0.4f });
                // Pager titrer: yeni faks
                A.Sonra(1.3f, () => { A.Salla(R("ana.pager"), 0.5f, 24, 2.5f, true); SesCal(() => BorsaciPanigi.GameAudio.Bip(1400)); });
                A.Gir(R("ana.kupur"), new H { konum = new Vector2(60, 560), aci = 16, yay = SpringSettings.KAGIT, gecikme = 0.55f });
                A.Gir(R("ana.bant"), new H { konum = new Vector2(0, 60), sure = 0.5f, gecikme = 0.8f });
                A.Gir(R("ana.surum"), new H { saydam = 0, sure = 0.6f, gecikme = 1.0f });
            }
            for (int i = 1; i <= 5; i++)
                foreach (var a in AnaSatir(i))
                    A.Gir(R(a), new H { konum = new Vector2(-40, 0), saydam = 0, saydamSure = 0.25f, yay = SpringSettings.SERT, gecikme = (hafif ? 0.1f : 0.32f) + i * 0.06f });
            A.Sonra(hafif ? 0.2f : 0.5f, () => AnaSecim(anaSecili));
        }

        /// <summary>Seçilen satır: fosforlu kalem soldan çizilir, ok kayar, başlık hafifçe itilir.</summary>
        public static void AnaSecim(int i)
        {
            anaSecili = i;
            if (!Etkin || A == null) return;
            A.Sil(R($"ana.s{i + 1}.fosfor"));
            A.Gir(R($"ana.s{i + 1}.ad"), new H { konum = new Vector2(-10, 0), yay = SpringSettings.SERT });
            A.Gir(R($"ana.s{i + 1}.ok"), new H { konum = new Vector2(-16, 0), saydam = 0, saydamSure = 0.12f, yay = SpringSettings.SERT });
        }

        // ===================== Holding şeması =====================

        const int AZAMI_KART = 6;

        static void SemaGiris(bool hafif)
        {
            float g = hafif ? 0 : 0.12f;
            A.Gir(R("sema.etiket"), new H { konum = new Vector2(0, -160), aci = -6, yay = SpringSettings.KAGIT, gecikme = g });
            A.Gir(R("sema.ozet"), new H { aci = 14, olcek = H.O(0.8f), saydam = 0, saydamSure = 0.15f, yay = SpringSettings.YAPRAK, gecikme = g + 0.35f });
            int n = 0;
            for (int k = 0; k < AZAMI_KART; k++)
            {
                if (!Acik($"sema.k{k}")) continue;
                float d = g + 0.1f + k * 0.09f;
                A.Gir(R($"sema.k{k}"), new H { konum = new Vector2(0, -90), olcek = H.O(1.25f), saydam = 0, saydamSure = 0.12f, yay = SpringSettings.KAGIT, gecikme = d });
                foreach (var p in new[] { "n.raptiye", "n.raptiyeS", "s.raptiye", "s.raptiyeS" })
                    A.Gir(R($"sema.k{k}.{p}"), new H { olcek = H.O(0), yay = SpringSettings.ZIPLAK, gecikme = d + 0.18f });
                n++;
            }
            // Kırmızı ip raptiyeler oturunca gerilir
            Hud.IpCiz(0);
            A.Her(0.55f, p => Hud.IpCiz(Easing.GIRISCIKIS(p)), g + 0.1f + n * 0.09f + 0.15f);
            A.Gir(R("sema.dosya"), new H { konum = new Vector2(720, 0), aci = 5, yay = SpringSettings.KAGIT, gecikme = g + 0.05f });
            RiskKareleri(g + 0.55f);
            A.Gir(R("sema.kisayol"), new H { saydam = 0, konum = new Vector2(0, 30), sure = 0.4f, gecikme = g + 0.7f });
            A.Gir(R("sema.bant"), new H { konum = new Vector2(0, 60), sure = 0.5f, gecikme = g + 0.6f });
        }

        static void RiskKareleri(float gecikme)
        {
            int j = 0;
            for (int r = 1; r <= 3; r++)
                for (int i = 0; i < 5; i++)
                    if (Acik($"sema.d.r{r}.i{i}")) A.Gir(R($"sema.d.r{r}.i{i}"), new H { olcek = H.O(0), yay = SpringSettings.ZIPLAK, gecikme = gecikme + j++ * 0.035f });
        }

        /// <summary>Yeni seçilen kart: yaylanarak büyür, çember çizilir, "sırada" bandı yapışır, dosya sayfası kayar.</summary>
        public static void SemaSecim(int k)
        {
            if (!Etkin || A == null) return;
            A.Gir(R($"sema.k{k}"), new H { olcek = H.O(0.94f), yay = SpringSettings.DAMGA });
            A.Gir(R($"sema.k{k}.s.cember"), new H { olcek = H.O(1.25f), saydam = 0, saydamSure = 0.15f, yay = SpringSettings.SERT });
            A.Gir(R($"sema.k{k}.s.sirada"), new H { olcek = H.O(1.5f), aci = -14, saydam = 0, saydamSure = 0.08f, yay = SpringSettings.DAMGA });
            A.Gir(R("sema.dosya"), new H { konum = new Vector2(36, 0), aci = 1.2f, saydam = 0.4f, saydamSure = 0.2f, yay = SpringSettings.SERT });
            RiskKareleri(0.08f);
        }

        /// <summary>Kilitli şirket: kart "hayır" der gibi sallanır.</summary>
        public static void SemaKilit(int k)
        {
            if (!Etkin || A == null) return;
            A.Salla(R($"sema.k{k}"));
        }

        // ===================== Faks =====================

        static void FaksGiris()
        {
            A.Gir(R("faks.makine"), new H { konum = new Vector2(0, -140), yay = SpringSettings.YUMUSAK });
            // kâğıdın inişini Hud.FaksAnimasyon yapıyor (16 adım, 1.1 sn)
            string[] sol = { "faks.sira", "faks.sirket", "faks.solNot" };
            for (int j = 0; j < sol.Length; j++) A.Gir(R(sol[j]), new H { konum = new Vector2(-60, 0), saydam = 0, saydamSure = 0.2f, yay = SpringSettings.SERT, gecikme = 0.2f + j * 0.07f });
            string[] ust = { "faks.u1", "faks.u2", "faks.u3" };
            for (int j = 0; j < ust.Length; j++) A.Gir(R(ust[j]), new H { saydam = 0, sure = 0.25f, gecikme = 0.95f + j * 0.04f });
            A.Gir(R("faks.konu"), new H { saydam = 0, konum = new Vector2(0, 8), sure = 0.35f, gecikme = 1.0f });
            A.Gir(R("faks.metin"), new H { saydam = 0, konum = new Vector2(0, 8), sure = 0.35f, gecikme = 1.08f });
            foreach (var a in new[] { "faks.imza", "faks.imzaNot" })
                A.Gir(R(a), new H { saydam = 0, saydamSure = 0.1f, olcek = H.O(1.3f), aci = -8, yay = SpringSettings.DAMGA, gecikme = 1.25f });
            // Kural tablosu satır satır basılır, her satırda yazıcı tıkırdar
            var satirlar = new List<string[]> { new[] { "faks.t.bas", "faks.t.basSol", "faks.t.basSag" } };
            for (int i = 0; i < 5; i++) if (Acik($"faks.t.s{i}")) satirlar.Add(new[] { $"faks.t.s{i}" });
            satirlar.Add(new[] { "faks.t.yildizSatir" });
            for (int j = 0; j < satirlar.Count; j++)
            {
                float d = 1.35f + j * 0.12f;
                foreach (var a in satirlar[j]) A.Gir(R(a), new H { konum = new Vector2(-24, 0), saydam = 0, saydamSure = 0.15f, yay = SpringSettings.SERT, gecikme = d });
                if (j > 0) A.Sonra(d, () => SesCal(() => BorsaciPanigi.GameAudio.Bip(440)));
            }
            if (Acik("faks.t.s0.damga"))
            {
                float d = 1.35f + 0.12f + 0.35f;
                A.Gir(R("faks.t.s0.damga"), new H { olcek = H.O(2.6f), aci = -22, saydam = 0, saydamSure = 0.06f, yay = SpringSettings.DAMGA, gecikme = d });
                A.Sonra(d + 0.1f, () => { A.Salla(R("faks.kagit"), 0.25f, 18, 5); SesCal(() => BorsaciPanigi.GameAudio.Tok(9)); });
            }
            A.Gir(R("faks.foto"), new H { konum = new Vector2(260, -380), aci = 38, yay = SpringSettings.KAGIT, gecikme = 0.55f });
            string[] dug = { "faks.basla", "faks.geri", "faks.ipucu" };
            for (int j = 0; j < dug.Length; j++) A.Gir(R(dug[j]), new H { konum = new Vector2(80, 0), saydam = 0, saydamSure = 0.2f, yay = SpringSettings.SERT, gecikme = 1.7f + j * 0.07f });
        }

        static void FaksCikis()
        {
            A.Cik(R("faks.kagit"), new H { konum = new Vector2(0, -1250), sure = 0.42f, egri = Easing.GIRIS });
            A.Cik(R("faks.foto"), new H { konum = new Vector2(420, -700), aci = 40, sure = 0.38f, egri = Easing.GIRIS });
            foreach (var a in new[] { "faks.basla", "faks.geri", "faks.ipucu", "faks.sira", "faks.sirket", "faks.solNot", "faks.makine" })
                A.Cik(R(a), new H { saydam = 0, sure = 0.25f });
        }

        // ===================== Oyun içi =====================

        static void HudGiris()
        {
            A.Gir(R("hud.pager"), new H { konum = new Vector2(0, 330), yay = SpringSettings.KAGIT, gecikme = 0.12f });
            A.Gir(R("hud.gorev"), new H { konum = new Vector2(-360, 0), aci = -10, yay = SpringSettings.KAGIT, gecikme = 0.22f });
            foreach (var a in new[] { "hud.suphe", "hud.supheBas", "hud.tedbir", "hud.telsiz" })
                A.Gir(R(a), new H { konum = new Vector2(320, 0), yay = SpringSettings.KAGIT, gecikme = 0.3f });
            A.Gir(R("hud.elde"), new H { konum = new Vector2(420, 0), yay = SpringSettings.KAGIT, gecikme = 0.38f });
        }

        // ===================== Duraklat =====================

        static void DurGiris()
        {
            A.Gir(R("dur.cay"), new H { konum = new Vector2(-420, 380), aci = -24, yay = SpringSettings.KAGIT, gecikme = 0.05f });
            A.Konum(R("dur.buhar"), new Vector2(0, 8), new Vector2(0, -12), new H { dongu = 2.4f });
            A.Gir(R("dur.buhar"), new H { saydam = 0, sure = 0.8f, gecikme = 0.5f });
            A.Gir(R("dur.baslik"), new H { konum = new Vector2(-80, 0), saydam = 0, saydamSure = 0.2f, yay = SpringSettings.SERT, gecikme = 0.12f });
            // DOS penceresi eski monitör gibi açılır: önce ince parlak çizgi, sonra boy
            foreach (var a in new[] { "dur.dos", "dur.golge" })
                A.Gir(R(a), new H { olcek = new Vector2(1.04f, 0.012f), sure = 0.26f, egri = Easing.CIKIS, gecikme = 0.1f, saydam = 0, saydamSure = 0.06f });
            for (int i = 1; i <= 5; i++)
                foreach (var a in new[] { $"dur.m{i}.ad", $"dur.m{i}.h" })
                    A.Gir(R(a), new H { konum = new Vector2(-14, 0), saydam = 0, sure = 0.25f, gecikme = 0.34f + i * 0.045f });
            for (int i = 1; i <= 9; i++)
                foreach (var a in new[] { $"dur.s{i}.ad", $"dur.s{i}.d" })
                    A.Gir(R(a), new H { saydam = 0, sure = 0.2f, gecikme = 0.42f + i * 0.03f });
            A.Gir(R("dur.kontrol"), new H { konum = new Vector2(0, 40), saydam = 0, saydamSure = 0.2f, yay = SpringSettings.SERT, gecikme = 0.5f });
        }

        /// <summary>Seçim çubuğu önceki satırdan yaylanarak gelir.</summary>
        public static void DurSecim(int yeni, int onceki) => CubukKaydir($"dur.m{yeni + 1}.vurgu", $"dur.m{onceki + 1}.vurgu");

        static void CubukKaydir(string yeniAd, string oncekiAd)
        {
            if (!Etkin || A == null) return;
            var y = R(yeniAd); var o = R(oncekiAd);
            if (y == null || o == null) return;
            // tasarım pikseli: y aşağı; Unity'de y yukarı
            A.Gir(y, new H { konum = new Vector2(0, -(o.anchoredPosition.y - y.anchoredPosition.y)), yay = SpringSettings.SERT });
        }

        static void DurCikis()
        {
            foreach (var a in new[] { "dur.dos", "dur.golge" })
                A.Cik(R(a), new H { olcek = new Vector2(1.04f, 0.01f), sure = 0.16f, egri = Easing.GIRIS });
        }

        // ===================== Ayarlar =====================

        static void AyarGiris()
        {
            A.Gir(R("ayar.form"), new H { konum = new Vector2(40, -1150), aci = 9, yay = SpringSettings.KAGIT });
            string[] d = { "ayar.kaydet", "ayar.vazgec" };
            for (int j = 0; j < d.Length; j++) A.Gir(R(d[j]), new H { olcek = H.O(0.8f), saydam = 0, saydamSure = 0.15f, yay = SpringSettings.SERT, gecikme = 0.45f + j * 0.06f });
            A.Gir(R("ayar.yan"), new H { saydam = 0, konum = new Vector2(40, 0), sure = 0.4f, gecikme = 0.35f });
        }

        static void AyarCikis() => A.Cik(R("ayar.form"), new H { konum = new Vector2(0, 1150), aci = -6, sure = 0.32f, egri = Easing.GIRIS });

        public static void AyarSatir(int yeni, int onceki) => CubukKaydir($"ayar.r{yeni + 1}.vurgu", $"ayar.r{onceki + 1}.vurgu");

        /// <summary>Cetvel düğmesi yeni değerine yaylanarak gider.</summary>
        public static void AyarTopuz(int satir, float eskiOran, float yeniOran, float cetvelGenisligi)
        {
            if (!Etkin || A == null) return;
            A.Gir(R($"ayar.r{satir}.top"), new H { konum = new Vector2((eskiOran - yeniOran) * cetvelGenisligi, 0), yay = SpringSettings.ZIPLAK });
        }

        /// <summary>Onay işareti mühür gibi basılır.</summary>
        public static void AyarIsaret(string ad)
        {
            if (!Etkin || A == null) return;
            A.Gir(R(ad), new H { olcek = H.O(2), aci = -20, saydam = 0, saydamSure = 0.08f, yay = SpringSettings.DAMGA });
        }

        // ===================== Hikaye: masaya düşen belgeler =====================

        static void HikayeGiris()
        {
            A.Gir(Cocuk("hikaye", "hik.arka"), new H { olcek = H.O(1.1f), sure = 2.2f, egri = Easing.CIKIS });
            A.Gir(R("hik.kart"), new H { konum = new Vector2(-40, -200), aci = -10, yay = SpringSettings.KAGIT, gecikme = 0.15f });
            A.Gir(R("hik.gec"), new H { saydam = 0, sure = 0.5f, gecikme = 0.8f });
            for (int i = 0; i < 6; i++) A.Gir(R("hik.i" + i), new H { olcek = H.O(0), yay = SpringSettings.ZIPLAK, gecikme = 0.4f + i * 0.05f });
        }

        /// <summary>Belge masaya gelir: türüne göre fırlatılır, iner, döner ya da titrer.</summary>
        public static void HikayeBelge(DocumentType tur, RectTransform r, bool ilk)
        {
            if (!Etkin || A == null || r == null) return;
            A.Sifirla(r);
            float g = ilk ? 0.35f : 0.05f;
            switch (tur)
            {
                case DocumentType.Teletekst:
                    A.Gir(r, new H { konum = new Vector2(0, 760), aci = 4, yay = SpringSettings.KAGIT, gecikme = g });
                    // tüplü ekran açılır: önce ince parlak çizgi, sonra görüntü
                    A.Gir(R("hik.tv.icerik"), new H { olcek = new Vector2(1, 0.01f), saydam = 0, saydamSure = 0.05f, sure = 0.3f, egri = Easing.CIKIS, gecikme = g + 0.45f });
                    A.Sonra(g + 0.45f, () => SesCal(() => BorsaciPanigi.GameAudio.Bip(660)));
                    break;
                case DocumentType.Gazete:
                    A.Gir(r, new H { aci = 540, olcek = H.O(0.06f), sure = 0.8f, egri = Easing.CIKIS, gecikme = g });
                    A.Sonra(g + 0.8f, () => { A.Salla(r, 0.25f, 14, 5); SesCal(() => BorsaciPanigi.GameAudio.Tok(9)); });
                    break;
                case DocumentType.Faks:
                    A.Gir(r, new H { konum = new Vector2(0, -1200), sure = 1.0f, egri = p => Mathf.Floor(p * 16) / 16, gecikme = g });
                    break;
                case DocumentType.Polaroid:
                    A.Gir(r, new H { konum = new Vector2(900, 520), aci = 40, yay = SpringSettings.KAGIT, gecikme = g });
                    A.Sonra(g + 0.35f, () => SesCal(() => BorsaciPanigi.GameAudio.Tok(5)));
                    break;
                case DocumentType.Rapor:
                    A.Gir(r, new H { konum = new Vector2(-1150, 60), aci = -12, yay = SpringSettings.KAGIT, gecikme = g });
                    A.Gir(R("hik.gizli"), new H { olcek = H.O(2.6f), aci = -20, saydam = 0, saydamSure = 0.06f, yay = SpringSettings.DAMGA, gecikme = g + 0.75f });
                    A.Sonra(g + 0.85f, () => { A.Salla(r, 0.25f, 18, 6); SesCal(() => BorsaciPanigi.GameAudio.Tok(9)); });
                    break;
                case DocumentType.Pager:
                    A.Gir(r, new H { konum = new Vector2(0, -820), aci = 25, yay = SpringSettings.ZIPLAK, gecikme = g });
                    for (int i = 0; i < 2; i++)
                    {
                        float t = g + 0.55f + i * 0.45f;
                        A.Sonra(t, () => { A.Salla(r, 0.35f, 26, 3, true); SesCal(() => BorsaciPanigi.GameAudio.Bip(1400)); });
                    }
                    break;
            }
        }

        /// <summary>Okunan belge kenardaki yığına kayar: odak yerinden (fark) yığın yerine.</summary>
        public static void HikayeYigin(RectTransform r, Vector2 fark, float aciFark, float olcekOran)
        {
            if (!Etkin || A == null || r == null) return;
            A.Sifirla(r);
            A.Gir(r, new H { konum = fark, aci = aciFark, olcek = H.O(olcekOran), yay = SpringSettings.YUMUSAK });
        }

        // ===================== İlk bölüm eğitimi =====================

        /// <summary>Yeni adım: not iğneden sallanarak yenilenir, ok yanıp söner gibi sallanır.</summary>
        public static void EgitimAdim(bool okVar)
        {
            if (!Etkin || A == null) return;
            var not = R("egt.not");
            A.Gir(not, new H { konum = new Vector2(-560, 0), aci = -14, yay = SpringSettings.KAGIT });
            if (okVar)
            {
                var ok = R("egt.ok");
                A.Gir(ok, new H { olcek = H.O(0), saydam = 0, saydamSure = 0.1f, yay = SpringSettings.ZIPLAK, gecikme = 0.35f });
                A.Konum(ok, new Vector2(0, 0), new Vector2(-10, 10), new H { dongu = 0.9f, kanal = "nabiz" });
            }
        }

        public static void EgitimTamam(int adim)
        {
            if (!Etkin || A == null) return;
            A.Gir(R("egt.tamam"), new H { olcek = H.O(2.6f), aci = -22, saydam = 0, saydamSure = 0.06f, yay = SpringSettings.DAMGA });
            A.Gir(R($"egt.k{adim}.v"), new H { olcek = H.O(2), aci = -20, saydam = 0, saydamSure = 0.08f, yay = SpringSettings.DAMGA, gecikme = 0.1f });
            A.Sonra(0.08f, () => A.Salla(R("egt.not"), 0.25f, 16, 5));
        }

        public static void EgitimKapat(System.Action bitince)
        {
            if (!Etkin || A == null) { bitince(); return; }
            A.Cik(R("egt.not"), new H { konum = new Vector2(-700, 60), aci = -20, sure = 0.4f, egri = Easing.GIRIS });
            A.Cik(R("egt.ok"), new H { saydam = 0, sure = 0.2f });
            A.Sonra(0.45f, () => { A.Sifirla(R("egt")); bitince(); });
        }

        // ===================== Oyun sonu gazetesi =====================

        static readonly Regex SAYI = new Regex(@"\d+");

        static void GazeteGiris()
        {
            // Klasik sinema gazetesi: dönerek gelir
            A.Gir(R("son.gazete"), new H { aci = 720, olcek = H.O(0.04f), sure = 0.95f, egri = Easing.CIKIS });
            for (int i = 0; i < 3; i++)
            {
                float d = 1.0f + i * 0.2f;
                A.Gir(R($"son.ym{i + 1}"), new H { olcek = H.O(2.4f), aci = -25, saydam = 0, saydamSure = 0.06f, yay = SpringSettings.DAMGA, gecikme = d });
                A.Sonra(d + 0.08f, () => { A.Salla(R("son.gazete"), 0.2f, 20, 4); SesCal(() => BorsaciPanigi.GameAudio.Tok(9)); });
            }
            if (Acik("son.baskin"))
            {
                A.Gir(R("son.baskin"), new H { olcek = H.O(3), aci = -18, saydam = 0, saydamSure = 0.06f, yay = SpringSettings.DAMGA, gecikme = 1.65f });
                A.Sonra(1.75f, () => { A.Salla(R("son.gazete"), 0.3f, 16, 7); SesCal(() => BorsaciPanigi.GameAudio.Tok(9)); });
            }
            // Piyasa tablosundaki sayılar sayarak dolar
            for (int i = 1; i <= 7; i++)
            {
                var t = B.Var($"son.t{i}.d") ? B.T($"son.t{i}.d") : null;
                if (t == null) continue;
                string asil = null;
                A.Her(0.7f, p =>
                {
                    asil ??= t.text;
                    float q = Easing.CIKIS(p);
                    t.text = p >= 1 ? asil : SAYI.Replace(asil, m => Mathf.RoundToInt(int.Parse(m.Value) * q).ToString().PadLeft(m.Value.Length > 1 && asil.Contains(":") ? 2 : 1, '0'));
                }, 1.0f + i * 0.05f);
            }
            string[] dug = { "son.tekrar", "son.sema", "son.sonraki", "son.k.sema", "son.k.tekrar" };
            int j = 0;
            foreach (var a in dug)
                if (Acik(a)) A.Gir(R(a), new H { konum = new Vector2(0, 120), saydam = 0, saydamSure = 0.2f, yay = SpringSettings.SERT, gecikme = 1.3f + j++ * 0.07f });
            A.Gir(R("son.not"), new H { saydam = 0, sure = 0.4f, gecikme = 1.5f });
        }
    }
}
