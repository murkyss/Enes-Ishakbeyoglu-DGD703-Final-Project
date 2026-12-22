using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>Oyun sırasında: pager, görev notu, şüphe dosyaları, istem, altyazı, fişler ve olay efektleri.</summary>
    public static partial class Hud
    {
        static float altyaziZaman, flasT, mektupT = 99, tvKayma;
        static string tvMetin = "";
        class Slip { public string yazi; public bool kirmizi; public float t; }
        static readonly List<Slip> fisler = new List<Slip>();
        const int AZAMI_SUPHE = 5;
        static readonly float[] supheAnim = new float[AZAMI_SUPHE];
        static int oncekiSuphe;
        static float telsizSag, kesintiGen;

        static readonly Dictionary<string, string> KONUSAN_RENK = new Dictionary<string, string>
        {
            ["MÜFETTİŞ"] = "#d0141f", ["SİSTEM"] = "#d0141f", ["SEN"] = "#11935a", ["TELEFON"] = "#11935a", ["TERMİNAL"] = "#11935a",
            ["MODEM"] = "#11935a", ["TV"] = "#0a1aa6", ["BORSA"] = "#1d47c9", ["SPK"] = "#4a2c9e", ["KESİNTRON"] = "#b07800",
        };

        static void HudBagla()
        {
            // Telsiz kutusu sağa dayalı büyür; yazı sağ kenara bağlı
            var tel = B.R("hud.telsiz");
            telsizSag = tel.anchoredPosition.x + tel.sizeDelta.x / 2;
            var ty = B.R("hud.telsiz.yazi");
            ty.anchorMin = ty.anchorMax = ty.pivot = new Vector2(1, 0.5f);
            ty.anchoredPosition = new Vector2(-16, 0);
            CerceveyiYay("hud.telsiz.cerceve");
            CerceveyiYay("faks.t.cerceve");
            // "ELEKTRİK YOK" levhası alt yazısı sığmazsa yana genişler; yazılar ve çerçeve levhayla birlikte uzar
            foreach (var ad in new[] { "olay.kesinti.b", "olay.kesinti.s", "olay.kesinti.cerceve" }) YatayYay(ad);
            CerceveyiYay("olay.kesinti.cerceve");
            kesintiGen = B.R("olay.kesinti").sizeDelta.x;
            var h = B.R("hud.hedef"); h.pivot = Vector2.zero;
            var i = B.R("hud.istem"); i.pivot = new Vector2(0, 1);
            oncekiSuphe = 0;
        }

        /// <summary>Parçayı ebeveyninin genişliğine bağlar (kenar boşlukları aynı kalır), ebeveyn genişleyince o da genişler.</summary>
        static void YatayYay(string ad)
        {
            var r = B.R(ad);
            if (r == null || !(r.parent is RectTransform p)) return;
            float w = p.rect.width;
            float sol = r.offsetMin.x + r.anchorMin.x * w, sag = r.offsetMax.x + r.anchorMax.x * w - w;
            r.anchorMin = new Vector2(0, r.anchorMin.y); r.anchorMax = new Vector2(1, r.anchorMax.y);
            r.offsetMin = new Vector2(sol, r.offsetMin.y); r.offsetMax = new Vector2(sag, r.offsetMax.y);
        }

        /// <summary>Dört çizgiden oluşan çerçeveyi kutunun boyuna bağlar (kutu büyüyünce çizgiler de gelsin).</summary>
        static void CerceveyiYay(string ad)
        {
            var r = B.R(ad);
            if (r == null) return;
            float k = 0;
            foreach (RectTransform c in r)
            {
                if (c.name == "U" || c.name == "Top") { k = c.sizeDelta.y; c.anchorMin = new Vector2(0, 1); c.anchorMax = Vector2.one; c.pivot = new Vector2(0.5f, 1); c.offsetMin = new Vector2(0, -k); c.offsetMax = Vector2.zero; }
            }
            foreach (RectTransform c in r)
            {
                switch (c.name)
                {
                    case "A": case "Bottom": c.anchorMin = Vector2.zero; c.anchorMax = new Vector2(1, 0); c.offsetMin = Vector2.zero; c.offsetMax = new Vector2(0, k); break;
                    case "S": case "Left": c.anchorMin = Vector2.zero; c.anchorMax = new Vector2(0, 1); c.offsetMin = Vector2.zero; c.offsetMax = new Vector2(k, 0); break;
                    case "D": case "Right": c.anchorMin = new Vector2(1, 0); c.anchorMax = Vector2.one; c.offsetMin = new Vector2(-k, 0); c.offsetMax = Vector2.zero; break;
                }
            }
        }

        static void OlaylariSifirla()
        {
            foreach (var a in new[] { "olay.siren", "olay.devre", "olay.kesinti", "olay.modem", "olay.modem.golge", "olay.tv", "olay.mektup", "olay.dondu",
                         "olay.titre0", "olay.titre1", "hud.tedbir", "hud.telsiz", "hud.elde", "hud.istem", "hud.hedef", "hud.altyazi", "hud.fis1", "hud.fis2" })
                Ac(a, false);
            Renk("olay.polisSol", Color.clear); Renk("olay.polisSag", Color.clear); Renk("olay.flas", Color.clear);
            if (altyaziZaman > 0) Ac("hud.altyazi", true);
        }

        // ===================== Duyurular =====================

        public static void Altyazi(string metin, string kim = "", float sure = 3)
        {
            if (!NetEvents.Altyazi(metin, kim, sure)) return;   // online: herkese ya da yalnız eylemin sahibine
            if (B == null) return;
            if (kim == "TV") { tvMetin = metin; tvKayma = 0; }
            Ac("hud.altyazi", true);
            Ac("hud.altyazi.kim", kim != ""); Ac("hud.altyazi.kimArka", kim != "");
            Yaz("hud.altyazi.kim", kim);
            Yaz("hud.altyazi.soz", metin);
            KONUSAN_RENK.TryGetValue(kim.ToUpper(TR), out var renk);
            Renk("hud.altyazi.kimArka", H(renk ?? "#d0141f"));
            var soz = B.T("hud.altyazi.soz");
            float kw = kim != "" ? Gen("hud.altyazi.kim") + 28 : 0;
            // Uzun söz sol alttaki pager'ın altına girmesin: ortalı kutu pager'ın sağ kenarına kadar genişler, gerisi alt satıra iner
            float pay = 0;
            var pg = B.R("hud.pager"); var ak = B.R("hud.altyazi");
            if (pg != null && ak != null && pg.gameObject.activeInHierarchy)
            {
                var k = new Vector3[4]; pg.GetWorldCorners(k);
                pay = Mathf.Max(0, ak.InverseTransformPoint(k[2]).x - ak.rect.xMin + 16);
            }
            soz.horizontalOverflow = HorizontalWrapMode.Overflow;
            float sw = Mathf.Min(1060, soz.preferredWidth, 1200 - 2 * pay - kw - 36);
            soz.horizontalOverflow = HorizontalWrapMode.Wrap;
            soz.rectTransform.sizeDelta = new Vector2(sw, soz.rectTransform.sizeDelta.y);
            float sh = Mathf.Max(48, soz.preferredHeight + 20);
            float top = kw + sw + 36;
            float x0 = (1200 - top) / 2;
            Yerlestir("hud.altyazi.kimArka", x0, 0, kw, sh);
            Yerlestir("hud.altyazi.kim", x0 + 14, 0, kw - 28, sh);
            Yerlestir("hud.altyazi.sozArka", x0 + kw, 0, sw + 36, sh);
            Yerlestir("hud.altyazi.soz", x0 + kw + 18, 0, sw, sh);
            altyaziZaman = sure;
        }

        /// <summary>Kabın sol-üstüne göre (x, y, w, h); öğeler sol-üste bağlı, merkezden döner.</summary>
        static void Yerlestir(string ad, float x, float y, float w, float h)
        {
            var r = B.R(ad);
            if (r == null) return;
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x + w * r.pivot.x, -(y + h * (1 - r.pivot.y)));
        }

        public static void Bildir(string yazi, bool kirmizi = false)
        {
            if (!NetEvents.Bildir(yazi, kirmizi)) return;
            if (B == null) return;
            fisler.Add(new Slip { yazi = yazi, kirmizi = kirmizi, t = 0 });
            if (fisler.Count > 2) fisler.RemoveAt(0);
        }

        /// <summary>Müfettiş seni gördü: ekran kenarı kırmızı yanar.</summary>
        public static void Goruldu() { if (NetEvents.Goruldu()) flasT = 0.6f; }

        /// <summary>SPK tedbiri: resmi yazı soldan kayarak girer, 4 sn kalır.</summary>
        public static void SpkTedbiri(string ad, string aciklama, int sira, int azami)
        {
            if (!NetEvents.Spk(ad, aciklama, sira, azami)) return;
            if (B == null) return;
            Yaz("olay.mektup.h", ad);
            Yaz("olay.mektup.p", aciklama);
            Yaz("olay.mektup.damgaY", $"TEDBİR {sira}/{azami}");
            mektupT = 0;
        }

        // ===================== Her kare =====================

        /// <summary>Oyun sırasında her kare: pager, notlar, istem ve olaylar.</summary>
        public static void Guncelle(GameState o, GameSettings A, string hedefIpucu, bool hedefVar, float dt, float t)
        {
            if (B == null) return;
            sonDurum = o; sonAyar = A;
            var bolum = Game.O != null ? Game.O.Bolum : null;
            float s = o.gHiz;
            string bolge = o.Bolge(A, s);
            bool durdu = o.durdurma > 0;

            Pager(o, A, bolum, s, bolge, durdu);
            GorevNotu(o, A, bolum);
            Suphe(o, A, dt);
            Istem(o, hedefIpucu, hedefVar);
            Elde(o);
            Fisler(dt);
            Olaylar(o, A, durdu, dt, t);

            if (altyaziZaman > 0) { altyaziZaman -= dt; if (altyaziZaman <= 0) Ac("hud.altyazi", false); }
        }

        static void Pager(GameState o, GameSettings A, LevelData b, float s, string bolge, bool durdu)
        {
            Color lcd, yazi;
            if (o.alarm && !durdu) { lcd = H("#ff9a86"); yazi = H("#2a0702"); }
            else if (durdu) { lcd = H("#ffd27a"); yazi = H("#2a1a02"); }
            else if (!o.elektrik) { lcd = H("#3a4232"); yazi = new Color(0.59f, 0.67f, 0.47f, 0.5f); }
            else { lcd = H("#b7c79a"); yazi = H("#1a2410"); }
            Renk("hud.lcd", lcd);
            foreach (var a in new[] { "hud.kod", "hud.fiyat", "hud.ok", "hud.bolgeAd", "hud.hiz", "hud.mesai", "hud.durum" }) Renk(a, yazi);
            Yaz("hud.kod", b != null ? b.kod : "");
            Yaz("hud.fiyat", "$" + F2(o.gFiyat));
            Yaz("hud.ok", durdu ? "■" : s > 0.05f ? "▼" : s < -0.05f ? "▲" : "■");
            Yaz("hud.bolgeAd", durdu ? $"DURDURULDU — {Mathf.CeilToInt(o.durdurma)} SN" : o.alarm ? "!! MANİPÜLASYON !!" : !o.elektrik ? "ELEKTRİK YOK" : ScreenDisplays.BOLGE_AD[bolge]);
            Yaz("hud.hiz", (s >= 0 ? "−" : "+") + Virgul(Mathf.Abs(s)) + "/sn");
            Yaz("hud.mesai", "SAAT " + ScreenDisplays.MesaiSaati(o.gecen, A.sure));
            Yaz("hud.durum", o.uyari != "" ? o.uyari : o.alarm ? $"POLİS {Mathf.CeilToInt(o.alarmSayac)}" : $"ELK {(o.elektrik ? "■" : "□")} HAT {(o.modemKopuk > 0 ? "□" : "■")}");
            // Bölge ibresi: -1..3 $/sn arası şerit
            var serit = B.R("hud.bolgeSerit");
            float oran = (Mathf.Clamp(s, -1, 3) + 1) / 4;
            Konum("hud.ibre", new Vector2((oran - 0.47f) * serit.sizeDelta.x, 0));
            // Mini grafik: son 30 sn, merdiven çizgi
            var g = B.C<UIShape>("hud.grafik");
            var gr = B.R("hud.grafik");
            g.Temizle();
            float w = gr.sizeDelta.x, h = gr.sizeDelta.y;
            g.H = h;
            var gecmis = o.gecmis;
            int n = Mathf.Min(60, gecmis.Count);
            if (!Shop.Sahip(Shop.Product.Grafik))
            {
                for (float x = 6; x < w - 6; x += 14) g.Cizgi(x, h / 2, x + 6, h / 2, 2, yazi);   // grafik yok: Bahamalar Kataloğu'ndan
                n = 0;
            }
            if (n >= 2)
            {
                float min = float.MaxValue, max = float.MinValue;
                for (int i = gecmis.Count - n; i < gecmis.Count; i++) { min = Mathf.Min(min, gecmis[i]); max = Mathf.Max(max, gecmis[i]); }
                if (max - min < 2) { float m = (max + min) / 2; min = m - 1; max = m + 1; }
                float dx = w / (n - 1);
                float onX = 0, onY = 0;
                for (int i = 0; i < n; i++)
                {
                    float x = w - (n - 1 - i) * dx;
                    float y = 4 + (1 - (gecmis[gecmis.Count - n + i] - min) / (max - min)) * (h - 10);
                    if (i > 0) { g.Cizgi(onX, onY, x, onY, 3, yazi); g.Cizgi(x, onY - 1.5f, x, y + 1.5f, 3, yazi); }
                    onX = x; onY = y;
                }
            }
            for (float x = 0; x < w; x += 6) g.Dortgen(x, h - 1, 2, 1, yazi);
            Ac("olay.dondu", durdu);
        }

        static void GorevNotu(GameState o, GameSettings A, LevelData b)
        {
            if (b == null) return;
            int oran = Mathf.RoundToInt(100 * o.ist.sari / Mathf.Max(1, o.gecen));
            Yaz("hud.g1.ad", "★ $0'a indir"); Yaz("hud.g1.d", "$" + Mathf.CeilToInt(o.gFiyat));
            Yaz("hud.g2.ad", $"★★ Sarıda %{A.yildizSari}"); Yaz("hud.g2.d", $"%{oran}");
            bool sayili = b.gorev == MissionType.DosyaOgut || b.gorev == MissionType.SahteHaber || b.gorev == MissionType.SunucuIslat;
            Yaz("hud.g3.ad", $"★★★ {GorevKisa(b)}"); Yaz("hud.g3.d", sayili ? b.GorevIlerleme(o) : b.GorevTamam(o) ? "✓" : "✗");
            Ac("hud.g1.cizgi", false);
            Ac("hud.g2.cizgi", false);
            Ac("hud.g3.cizgi", sayili && b.GorevTamam(o));
        }

        static void Suphe(GameState o, GameSettings A, float dt)
        {
            int max = Mathf.Clamp(A.supheMax, 1, AZAMI_SUPHE);
            for (int i = 0; i < AZAMI_SUPHE; i++)
            {
                Ac("hud.dsy" + i, i < max);
                if (i >= max) continue;
                Konum("hud.dsy" + i, new Vector2((i - max + 3) * 102, 0));
                bool dolu = i < o.supheler;
                Ac($"hud.dsy{i}.dolu", dolu);
                Ac($"hud.dsy{i}.bos", !dolu);
                if (dolu && i >= oncekiSuphe) supheAnim[i] = 0.35f;
                supheAnim[i] = Mathf.Max(0, supheAnim[i] - dt);
                var r = B.R($"hud.dsy{i}.dolu");
                r.localScale = Vector3.one * (1 + supheAnim[i] * 1.2f);
            }
            oncekiSuphe = o.supheler;
            bool tedbir = o.supheler > 0 && o.supheler < A.supheMax;
            Ac("hud.tedbir", tedbir);
            if (tedbir)
            {
                Yaz("hud.tedbir.b", "SPK tedbiri: " + B1(o.Tedbir.ToLower(TR)));
                Yaz("hud.tedbir.s", o.supheler == 1 ? $"geri alım {A.brutTakasCarpan:0.#} kat yavaş" : o.supheler == 2 ? $"fiyat {Mathf.RoundToInt(A.tekFiyatAralik)} sn'de bir" : "sahte haber kapalı");
            }
            var mf = o.mufettis;
            string yazi = null, renk = "#ffff55", led = "#ffcf1a";
            if (mf.faz == "adim") yazi = "AYAK SESLERİ";
            else if (mf.faz == "bakiyor") yazi = "CAMDAN BAKIYOR";
            else if (mf.faz == "iceride")
            {
                if (mf.goruyor) { yazi = "SENİ GÖRÜYOR"; renk = "#ff5a4a"; led = "#ff2a1a"; }
                else if (mf.mod == "takip") yazi = !NetSession.Acik || mf.hedef == NetSession.BenimId ? "SENİ TAKİP EDİYOR" : $"{NetSession.AdBul(mf.hedef)} TAKİPTE";
                else if (mf.mod == "cikis") { yazi = "MÜFETTİŞ ÇIKIYOR"; renk = "#bbbbbb"; led = "#888888"; }
                else yazi = mf.fener ? "FENERLE İÇERİDE" : "MÜFETTİŞ İÇERİDE";
            }
            Ac("hud.telsiz", yazi != null);
            if (yazi != null)
            {
                Yaz("hud.telsiz.yazi", yazi);
                Renk("hud.telsiz.yazi", H(renk)); Renk("hud.telsiz.led", H(led));
                var tel = B.R("hud.telsiz");
                float w = Gen("hud.telsiz.yazi") + 62;
                tel.sizeDelta = new Vector2(w, tel.sizeDelta.y);
                tel.anchoredPosition = new Vector2(telsizSag - w / 2, tel.anchoredPosition.y);
            }
        }

        static readonly Regex ILERLEME = new Regex(@"\s*\((\d+)/(\d+)\)");

        static void Istem(GameState o, string ipucu, bool hedefVar)
        {
            var h = o.hedef;
            Collider kutu = h?.kutu;
            var kam = Game.O != null ? Game.O.anaKamera : null;
            bool goster = hedefVar && kutu != null && kam != null;
            Rect alan = default;
            if (goster)
            {
                var bb = kutu.bounds;
                Vector2 mn = new Vector2(float.MaxValue, float.MaxValue), mx = new Vector2(float.MinValue, float.MinValue);
                for (int i = 0; i < 8; i++)
                {
                    var p = bb.center + Vector3.Scale(bb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var v = kam.WorldToViewportPoint(p);
                    if (v.z < 0) { goster = false; break; }
                    mn = Vector2.Min(mn, v); mx = Vector2.Max(mx, v);
                }
                var ek = B.ekranKoku.rect;
                alan = Rect.MinMaxRect(mn.x * ek.width - 8, mn.y * ek.height - 8, mx.x * ek.width + 8, mx.y * ek.height + 8);
                if (alan.width < 70) alan = new Rect(alan.center.x - 35, alan.y, 70, alan.height);
                if (alan.height < 70) alan = new Rect(alan.x, alan.center.y - 35, alan.width, 70);
                alan = Rect.MinMaxRect(Mathf.Max(20, alan.xMin), Mathf.Max(20, alan.yMin), Mathf.Min(ek.width - 20, alan.xMax), Mathf.Min(ek.height - 20, alan.yMax));
                if (alan.width > ek.width * 0.7f || alan.height > ek.height * 0.8f) goster = false;
            }
            Ac("hud.hedef", goster);
            if (goster)
            {
                var hr = B.R("hud.hedef");
                hr.anchoredPosition = alan.min; hr.sizeDelta = alan.size;
            }

            ipucu ??= "";
            bool istem = goster && ipucu != "";
            Ac("hud.istem", istem);
            if (!istem) return;
            string tus = "", eylem = ipucu;
            int a = ipucu.IndexOf('\u0001'), z = ipucu.IndexOf('\u0002');
            if (a >= 0 && z > a)
            {
                tus = ipucu.Substring(a + 1, z - a - 1).Trim('[', ']', ' ');
                eylem = (ipucu.Substring(0, a) + ipucu.Substring(z + 1)).Trim();
            }
            string ilerleme = "";
            var m = ILERLEME.Match(eylem);
            if (m.Success)
            {
                int x = int.Parse(m.Groups[1].Value), y = int.Parse(m.Groups[2].Value);
                ilerleme = "   " + new string('■', Mathf.Min(x, 12)) + new string('□', Mathf.Clamp(y - x, 0, 12)) + $"  {x}/{y}";
                eylem = ILERLEME.Replace(eylem, "");
            }
            int iki = eylem.IndexOf(':');
            string nesne = h.esya != null ? h.esya.t.ad : h.sabit != null ? h.sabit.ad : "";
            if (iki > 0 && iki < eylem.Length - 1 && tus != "") { nesne = eylem.Substring(iki + 1).Trim(); eylem = eylem.Substring(0, iki); }
            Ac("hud.istem.tus", tus != "");
            Yaz("hud.istem.tus.yazi", tus);
            // Tuş başlığı yazının boyuna göre genişler (sol kenarı sabit)
            var tr = B.R("hud.istem.tus");
            float th = tabanBoy["hud.istem.tus"].y, s = th / 172f;
            float tw0 = tabanBoy["hud.istem.tus"].x - 128 * s, tw = 0;
            if (tus != "")
            {
                tw = Mathf.Max(44 * s, B.T("hud.istem.tus.yazi").preferredWidth + 22);
                float sol = taban["hud.istem.tus"].x - tabanBoy["hud.istem.tus"].x / 2;
                tr.sizeDelta = new Vector2(tw + 128 * s, th);
                tr.anchoredPosition = new Vector2(sol + (tw + 128 * s) / 2, tr.anchoredPosition.y);
                var ty = B.R("hud.istem.tus.yazi");
                ty.sizeDelta = new Vector2(tw, ty.sizeDelta.y);
                ty.anchoredPosition = new Vector2(64 * s + tw / 2, ty.anchoredPosition.y);
            }
            Yaz("hud.istem.eylem", eylem);
            Konum("hud.istem.eylem", new Vector2(tus != "" ? tw - tw0 : -(tw0 + 12), 0));
            Yaz("hud.istem.nesne", nesne + ilerleme);
            Konum("hud.istem.nesne", Vector2.zero);
            var ir = B.R("hud.istem");
            float gen = (tus != "" ? tw + 14 : 0) + Mathf.Max(Gen("hud.istem.eylem"), Gen("hud.istem.nesne"));
            var ekr = B.ekranKoku.rect;
            float xs = alan.xMax + 18;
            if (xs + gen > ekr.width - 20) xs = Mathf.Max(20, alan.xMin - 18 - gen);
            ir.anchoredPosition = new Vector2(xs, Mathf.Clamp(alan.yMax - 4, 100, ekr.height - 20));
        }

        static void Elde(GameState o)
        {
            var e = o.elde;
            Ac("hud.elde", e != null);
            if (e == null) return;
            Yaz("hud.elde.ad", e.t.ad);
            Yaz("hud.elde.e1", e.tip == "anahtar" ? "vur" : "fırlat");
            Ac("hud.kacak", e.t.kacak);
        }

        static void Fisler(float dt)
        {
            for (int i = fisler.Count - 1; i >= 0; i--) { fisler[i].t += dt; if (fisler[i].t > 3.6f) fisler.RemoveAt(i); }
            for (int k = 0; k < 2; k++)
            {
                // fis2 = en yeni, fis1 = bir önceki
                int idx = fisler.Count - 1 - k;
                string ad = k == 0 ? "hud.fis2" : "hud.fis1";
                bool var_ = idx >= 0;
                Ac(ad, var_);
                if (!var_) continue;
                var f = fisler[idx];
                Yaz(ad + ".yazi", f.yazi);
                float alfa = Mathf.Clamp01((3.6f - f.t) / 0.5f) * (k == 0 ? 1 : 0.55f) * Mathf.Clamp01(f.t / 0.12f + (k == 0 ? 0 : 1));
                Renk(ad + ".yazi", f.kirmizi ? new Color(0.77f, 0.08f, 0.11f, alfa) : new Color(0.1f, 0.1f, 0.1f, alfa));
                Renk(ad + ".kagit", new Color(1, 1, 1, alfa));
                float w = Gen(ad + ".yazi") + 30;
                var r = B.R(ad);
                r.sizeDelta = new Vector2(w, r.sizeDelta.y);
                // pager'dan basılır gibi yukarı kayarak çıkar
                float cik = (1 - Mathf.Clamp01(f.t / 0.15f)) * 30;
                r.anchoredPosition = taban[ad] + new Vector2((w - tabanBoy[ad].x) / 2 + (k == 1 ? -6 : 0), -cik);
                var kg = B.R(ad + ".kagit");
                kg.sizeDelta = new Vector2(w + 128, kg.sizeDelta.y);
                kg.anchoredPosition = new Vector2(w / 2, kg.anchoredPosition.y);
                var y = B.R(ad + ".yazi");
                y.anchoredPosition = new Vector2(14 + y.sizeDelta.x / 2, y.anchoredPosition.y);
            }
        }

        static void Olaylar(GameState o, GameSettings A, bool durdu, float dt, float t)
        {
            float cakar = UserSettings.CakarCarpan;
            bool alarm = o.alarm && !durdu;
            // Polis alarmı: kırmızı bant, geri sayım, kenarlardan çakar
            // (öncesinde üstte küçük "sınır aşıldı" şeridi: Hud.Manipulation.cs → SinirUyari)
            bool sonSaniye = alarm;
            polisBandi = sonSaniye;
            Ac("olay.siren", sonSaniye);
            if (sonSaniye) Yaz("olay.siren.say", Mathf.CeilToInt(o.alarmSayac).ToString());
            bool faz = Mathf.FloorToInt(t * 2) % 2 == 0;
            float sol = sonSaniye ? (faz ? 1 : 0.2f) * Mathf.Max(cakar, 0.15f) : 0, sag = sonSaniye ? (faz ? 0.2f : 1) * Mathf.Max(cakar, 0.15f) : 0;
            Renk("olay.polisSol", new Color(1, 1, 1, sol));
            Renk("olay.polisSag", new Color(1, 1, 1, sag));
            var lamba = B.R("olay.lamba");
            if (lamba != null) lamba.localScale = Vector3.one * (sonSaniye ? 1 + 0.08f * Mathf.Sin(t * 18) * Mathf.Max(cakar, 0.3f) : 1);

            // Devre kesici: tehlike bandı, soluk görüntü
            Ac("olay.devre", durdu);
            if (durdu) Yaz("olay.devre.say", Mathf.CeilToInt(o.durdurma).ToString());
            oyunMat.SetFloat("_Doyum", Mathf.MoveTowards(oyunMat.GetFloat("_Doyum"), durdu ? 0.25f : 1, dt * 4));

            // Elektrik kesintisi
            bool karanlik = !o.elektrik && !alarm && !durdu;
            Ac("olay.kesinti", karanlik);
            if (karanlik)
            {
                var mf = o.mufettis;
                Yaz("olay.kesinti.s", o.kesintiKalan > 0
                    ? $"planlı kesinti — {Mathf.CeilToInt(o.kesintiKalan)} sn" + (mf.faz == "iceride" && mf.fener ? " — müfettiş fenerle içeride" : "")
                    : "şartel attı — sunucu odasındaki sigorta kutusu");
                var ks = B.T("olay.kesinti.s");
                B.R("olay.kesinti").sizeDelta = new Vector2(Mathf.Max(kesintiGen, ks.preferredWidth + 48), B.R("olay.kesinti").sizeDelta.y);
            }
            // Floresan titremesi çizgileri (olay.titre0/1) kapalı: karanlıkta ekranın ortasında çizgi gibi duruyorlardı

            // Modem kopması
            bool modem = o.modemKopuk > 0;
            Ac("olay.modem", modem); Ac("olay.modem.golge", modem);
            if (modem)
            {
                float oran = 1 - Mathf.Clamp01(o.modemKopuk / Mathf.Max(0.1f, A.modemSure));
                int dolu = Mathf.RoundToInt(oran * 10);
                Yaz("olay.modem.yazi", "<color=#55ffff>ATDT 0212 444 00 00</color>\nNO CARRIER — taşıyıcı yok\nBotlar sustu, hisse kendi kayıyor.\n" +
                    $"<color=#ffff55>Yeniden aranıyor... {new string('▓', dolu)}{new string('░', 10 - dolu)} {Mathf.CeilToInt(o.modemKopuk)}</color>");
            }

            // TV: son dakika bandı
            bool tv = o.tvAcik > 0 && !alarm && !durdu && tvMetin != "";
            Ac("olay.tv", tv);
            if (tv)
            {
                Yaz("olay.tv.yazi", tvMetin);
                tvKayma += dt * 140;
                var y = B.R("olay.tv.yazi");
                var bant = B.R("olay.tv.bant");
                float bw = bant.rect.width, yw = Gen("olay.tv.yazi");
                float x = yw <= bw ? 0 : -Mathf.Repeat(tvKayma, yw + 120) + (tvKayma < 1 ? 0 : 0);
                y.anchoredPosition = new Vector2(24 + x, 0);
                Yaz("olay.tv.saat", ScreenDisplays.MesaiSaati(o.gecen, A.sure));
            }

            // Müfettiş gördü: kenar kırmızı yanar
            flasT = Mathf.Max(0, flasT - dt);
            Renk("olay.flas", new Color(1, 1, 1, Mathf.Clamp01(flasT / 0.6f) * Mathf.Max(cakar, 0.4f)));

            // SPK yazısı: soldan girer, 4 sn kalır, çıkar
            mektupT += dt;
            bool mektup = mektupT < 4.4f;
            Ac("olay.mektup", mektup);
            if (mektup)
            {
                float gir = 1 - Mathf.Clamp01(mektupT / 0.3f), cik = Mathf.Clamp01((mektupT - 4.1f) / 0.3f);
                Konum("olay.mektup", new Vector2(-(gir + cik) * 900, 0));
            }
        }
    }
}
