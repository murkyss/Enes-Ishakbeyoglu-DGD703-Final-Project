using System.Linq;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// Eski ofis (1. ve 2. bölüm): Cuma 17:57 planında kullanılan ortak eşyalar aynı modellerle değişir:
    /// masa, koltuk, CRT monitör/kasa/klavye, kırmızı telefon, kâğıt yığını, geri alım terminalinin monitörü,
    /// kâğıt öğütücü (ekibin modeli), faks (Cosmos), dosya dolabı, sebil + damacana, kupalar, gizli dosya kutusu,
    /// çöp kovası, saksı ve müfettiş. Her model eski kutunun yerine ve ölçüsüne oturur; çarpışmalar, etkileşim alanları,
    /// ekranlar ve klavye/ahize dönüşleri yerinde kalır. Masa ve koltuk yönleri Cuma 17:57 haritasındakiyle aynı (oturan masaya bakar). Paketler yoksa o adım atlanır, kutular kalır.
    /// Koordinatlar sahnedeki kutulardan okunur (Unity koordinatı).
    /// </summary>
    public static partial class SahneInsaci
    {
        static readonly (string masa, string koltuk)[] eskiOfisMasalari =
        {
            ("desks/desk1", "chairs/office_chair_black"), ("desks/desk2", "chairs/office_chair_blue"),
            ("desks/desk2_alt2", "chairs/office_chair_grey"), ("desks/desk1_alt", "chairs/office_chair_orange"),
        };

        static Bounds KutuSiniri(Transform t) => t.GetComponent<Renderer>().bounds;

        static void EskiOfisiGuncelle(Transform K, Oyun oyun)
        {
            if (!PsxOfisVar) { Debug.Log("[SahneInsaci] PSX ofis paketi yok; eski ofis kutularla kaldı."); return; }
            var ofis = K.Find("Ofis");
            var masalar = ofis.Find("Masalar");
            var sunucu = K.Find("SunucuOdasi");
            var esyalar = K.Find("Esyalar");

            // ---- Masalar, koltuklar, bilgisayarlar ----
            for (int i = 0; i < eskiOfisMasalari.Length; i++)
                if (masalar.Find("Masa_" + (i + 1)) is Transform masa) PsxMasa(masa, eskiOfisMasalari[i]);

            // ---- Kırmızı telefon: model "Ahize" grubunun altında, çalarken bütün telefon titrer (Cuma 17:57 planındaki gibi) ----
            var tel = Bul(masalar, "KirmiziTelefon");
            if (tel != null && tel.Find("Govde") is Transform govde)
            {
                var b = KutuSiniri(govde);
                var eski = oyun.ahize;
                var ahize = Grup("Ahize", tel, new Vector3(b.center.x, b.min.y, b.center.z));
                if (PsxEsya("extras/desk_phone_with_cable", ahize, b.center.x, b.min.y, b.center.z, new Vector3(0.32f, 0.1f, 0.33f), YuzGuney) != null)
                {
                    if (eski != null) Object.DestroyImmediate(eski.gameObject);
                    Sil(tel, "Govde", "Tuslar");
                    oyun.ahize = ahize;
                }
                else Object.DestroyImmediate(ahize.gameObject);
            }
            foreach (var y in K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "KagitYigini").ToList())
            {
                var b = KutuSiniri(y);
                if (PsxEsya("stationary/paper_stack_large", y.parent, b.center.x, b.min.y, b.center.z, new Vector3(b.size.x, 0.08f, b.size.z), 0) != null)
                    Object.DestroyImmediate(y.gameObject);
            }

            // ---- Geri alım terminali: dolap kalır, monitör CRT ----
            var terminal = ofis.Find("Terminal");
            if (terminal != null && terminal.Find("Monitor") is Transform tm)
            {
                var b = KutuSiniri(tm);
                if (PsxEsya("computers/computer_monitor", terminal, b.center.x, b.min.y, b.center.z, new Vector3(0.52f, 0.46f, 0.36f), YuzGuney) != null)
                    Object.DestroyImmediate(tm.gameObject);
            }

            // ---- Kâğıt öğütücü: ekibin modeli (ağzı, ledi ve çarpışması yerinde) ----
            var ogutucu = oyun.ogutucu;
            if (ogutucu != null && ogutucu.Find("Govde") is Transform og)
            {
                var b = KutuSiniri(og);
                if (Model("KagitOgutucu", ogutucu, new Vector3(b.center.x, 0, b.center.z), new Vector3(0.62f, 0.92f, 0.5f), 180) != null)
                    Sil(ogutucu, "Govde", "Kafa", "Yarik", "UyariBandi");
            }

            // ---- Faks: Cosmos modeli dolabın üstünde, kuzey duvarına yaslı (ön yüzü odaya) ----
            var faks = ofis.Find("Faks");
            if (faks != null && faks.Find("Makine") is Transform makine)
            {
                var b = KutuSiniri(makine);
                if (Model("Cosmos/SM_Faks", faks, new Vector3(b.center.x, b.min.y, b.center.z), new Vector3(0.55f, 0.25f, 0.48f), 90, "Cosmos/T_Faks_B") != null)
                    Sil(faks, "Makine", "Kagit");
            }

            // ---- Dosya dolabı: çekmeceleri batıya bakar ----
            var dolap = ofis.Find("DosyaDolabi");
            if (dolap != null && dolap.Find("Govde") is Transform dg)
            {
                var b = KutuSiniri(dg);
                if (PsxEsya("file_cabinets/file_cabinet_smaller", dolap, b.center.x, 0, b.center.z, b.size, YuzBati, true) != null)
                    Sil(dolap, "Govde", "Cekmece");
            }

            // ---- Sebil + damacana (sunucu odası, güney duvarında; muslukları odaya bakar) ----
            var sebil = sunucu != null ? sunucu.Find("Sebil") : null;
            if (sebil != null)
            {
                const float boy = 1.15f;   // sebilin üstü (damacana buraya oturur), Cuma 17:57 planındakiyle aynı
                var p = sebil.position;
                if (PsxEsya("extras/water_cooler", sebil, p.x, 0, p.z, new Vector3(0.45f, boy, 0.5f), YuzKuzey) != null)
                {
                    Sil(sebil, "Musluk_Soguk", "Musluk_Sicak");
                    if (sebil.Find("Govde") is Transform g)
                    {
                        GorunumSil(g);
                        g.localScale = new Vector3(g.localScale.x, boy, g.localScale.z);
                        g.position = new Vector3(g.position.x, boy / 2, g.position.z);
                    }
                    if (sebil.Find("SebilUstu") is Transform u) u.position = new Vector3(u.position.x, boy, u.position.z);
                    var sise = PsxEsyaPrefab("Damacana_PSX", "damacana", "extras/water_cooler_bottle", 0);
                    DamacanaAgziAsagi(sise);   // prefab sahneye konmadan önce çevrilir
                    EsyaDegistir(esyalar, e => e.tip == "damacana", sise, boy - 1.0f);
                    oyun.damacanaPrefab = sise;
                }
            }

            // ---- Taşınan eşyalar: kupalar ve gizli dosya kutusu ----
            foreach (var (ad, dosya) in new[] { ("Kupa_Beyaz", "extras/mug"), ("Kupa_Kirmizi", "extras/mug_alt"), ("Kupa_Mavi", "extras/mug_alt2"), ("Kupa_Sari", "extras/mug_alt3") })
                EsyaDegistir(esyalar, e => e.tip == "kupa" && e.name.StartsWith(ad), PsxEsyaPrefab(ad + "_PSX", "kupa", dosya, 0));
            var kutu = ModelPrefab("GizliDosya_Atlas", "kutu", "DosyaKutusu", 0);
            if (kutu != null && kutu.GetComponentInChildren<MeshRenderer>() != null)
            {
                EsyaDegistir(esyalar, e => e.tip == "kutu", kutu);
                oyun.kutuPrefab = kutu;
            }

            // ---- Polygonal Mind paketi: çöp kovası, saksı, müfettiş ----
            if (PaketVar)
            {
                if (ofis.Find("CopKovasi") is Transform cop)
                {
                    var b = KutuSiniri(cop);
                    if (PaketEsya("mesh_bin_01", ofis, b.center.x, 0, b.center.z, new Vector3(0.34f, 0.45f, 0.34f), 0, true) != null)
                        Sil(ofis, "CopKovasi");
                }
                var bitki = ofis.Find("Bitki");
                if (bitki != null && bitki.Find("Saksi") is Transform saksi)
                {
                    var b = KutuSiniri(saksi);
                    if (PaketEsya("mesh_plant_b_01", bitki, b.center.x, 0, b.center.z, new Vector3(0.6f, 1.6f, 0.6f), 0, true) != null)
                        foreach (var t in bitki.Cast<Transform>().Where(t => t.name == "Saksi" || t.name.StartsWith("Yaprak")).ToList()) Object.DestroyImmediate(t.gameObject);
                }
                MufettisGorunumu(oyun);
            }

            EkranlariYerlestir(oyun);
            TelefonuKirmiziYap(oyun);
            TelefonOfseti(oyun);
            OgutucuLediniOturt(oyun);
            DamacanaAgziAsagi(oyun.damacanaPrefab);
            KoseIsimasiniKapat();
            MufettisYuruyusu(oyun);
            OturmaYerleriKur(K);
            DosyaNoktalariniDuzelt(oyun);
        }
    }
}
