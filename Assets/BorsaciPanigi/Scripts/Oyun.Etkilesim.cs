using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>8. Etkileşim: bakılan şeyi bul, E / tık / Q (HTML'deki bölüm 8).</summary>
    public partial class Oyun
    {
        const int TUT_KATMANI = 8;
        // Işın: oyuncu (2), arayüz (5) ve eldeki eşya (8) hariç her şey
        static readonly int ISIN_MASKESI = ~((1 << 2) | (1 << 5) | (1 << TUT_KATMANI));

        // Manşetler, haber satırları ve telefon yalanları şirkete özel: BolumVerisi
        static T Sec<T>(T[] dizi) => dizi == null || dizi.Length == 0 ? default : dizi[Random.Range(0, dizi.Length)];

        // ---------- Eşya ----------
        void EsyaSil(Esya e)
        {
            if (e == null || e.sil) return;
            e.sil = true;
            if (oyun.elde == e) oyun.elde = null;
            esyalar.Remove(e);
            Destroy(e.gameObject);
        }

        static void KatmanAta(GameObject go, int katman)
        {
            go.layer = katman;
            foreach (Transform c in go.transform) KatmanAta(c.gameObject, katman);
        }

        // ---------- Hedef ----------
        Hedef HedefBul()
        {
            if (Physics.Raycast(new Ray(kamGoz, kamIleri), out var hit, 2.6f, ISIN_MASKESI, QueryTriggerInteraction.Collide))
            {
                var e = hit.collider.GetComponentInParent<Esya>();
                if (e != null && !e.sil && e != oyun.elde) return new Hedef { esya = e, kutu = hit.collider };
                var s = hit.collider.GetComponent<SabitHedef>();
                if (s != null && s.tur == SabitTur.Sandalye && !SandalyeGorunur) return null;   // oturma yalnızca müfettiş gelirken
                if (s != null) return new Hedef { sabit = s.sabit, kutu = hit.collider };
            }
            return null;
        }

        string HedefIpucu()
        {
            var h = oyun.hedef;
            if (h == null) return "";
            if (h.esya != null) return oyun.elde != null ? "" : $"{Hud.Tus("[E]")} Al: {h.esya.t.ad}";
            return h.sabit.ipucu() ?? "";
        }

        void EtkilesimE()
        {
            var h = oyun.hedef;
            var e = oyun.elde;
            var sabit = h?.sabit;
            if (e != null)
            {
                // Elindeki eşyanın işe yaradığı yerler; yoksa E eşyayı bırakır
                if (sabit != null && ((sabit.ad == "Öğütücü" && e.tip == "kutu") || (sabit.ad == "Sunucu" && e.tip == "damacana"))) { sabit.e(); return; }
                if (sabit != null && sabit.ad == "Telefon" && oyun.telefonCaliyor) { sabit.e(); return; }
                if (sabit != null && sabit.ad == "Şartel" && !oyun.elektrik) { sabit.e(); return; }
                Birak();
                return;
            }
            if (sabit != null) { sabit.e(); return; }
            if (h?.esya != null) Al(h.esya);
        }

        void EtkilesimTik()
        {
            var h = oyun.hedef;
            var e = oyun.elde;
            if (e != null && e.tip == "anahtar") { AnahtarVur(); return; }
            if (e != null)
            {
                if (h?.sabit != null && h.sabit.ad == "Sunucu" && e.tip == "damacana") { h.sabit.e(); return; }
                if (h?.sabit != null && h.sabit.ad == "Öğütücü" && e.tip == "kutu") { OgutucuyeAt(e); return; }
                Firlat();
                return;
            }
            if (h?.sabit != null) { h.sabit.tik(); return; }
            if (h?.esya != null) Al(h.esya);
        }

        void Al(Esya e)
        {
            oyun.elde = e;
            e.rb.isKinematic = true;
            e.rb.interpolation = RigidbodyInterpolation.None;
            e.kutu.enabled = false;
            KatmanAta(e.gameObject, TUT_KATMANI);
            Ses.Hisirti();
        }

        void Serbest(Esya e, Vector3 konum)
        {
            KatmanAta(e.gameObject, 0);
            var don = Quaternion.Euler(0, yaw, 0);
            e.transform.SetPositionAndRotation(konum, don);
            e.kutu.enabled = true;
            e.rb.isKinematic = false;
            e.rb.interpolation = RigidbodyInterpolation.Interpolate;
            // Fizik gövdesini de taşı; yoksa interpolasyon eşyayı eski konumuna geri çeker
            e.rb.position = konum;
            e.rb.rotation = don;
            e.rb.linearVelocity = Vector3.zero;
            e.rb.angularVelocity = Vector3.zero;
        }

        void Birak()
        {
            var e = oyun.elde;
            if (e == null) return;
            oyun.elde = null;
            Serbest(e, GuvenliKonum(e, kamGoz + kamIleri * 0.6f));
        }

        void Firlat()
        {
            var e = oyun.elde;
            if (e == null) return;
            oyun.elde = null;
            Serbest(e, GuvenliKonum(e, kamGoz + kamIleri * 0.45f + Vector3.down * 0.15f));
            e.rb.linearVelocity = kamIleri * A.firlatma + Vector3.up * 1.6f;
            e.rb.angularVelocity = kamSag * Random.Range(-8f, 8f);
            if (e.t.kacak) oyun.sonSabotaj = oyun.gecen; // bidon ya da dosya fırlatmak da suçüstü sayılır
            Ses.Vin();
        }

        /// <summary>Eşya duvarın içine bırakılmasın.</summary>
        Vector3 GuvenliKonum(Esya e, Vector3 p)
        {
            if (Physics.CheckBox(p, e.t.yari, Quaternion.Euler(0, yaw, 0), ISIN_MASKESI, QueryTriggerInteraction.Ignore))
                return new Vector3(kamGoz.x, kamGoz.y - 0.3f, kamGoz.z);
            return p;
        }

        // ---------- Sabotaj ve frenler ----------
        void Yumrukla(int i)
        {
            var p = oyun.pc[i];
            if (!oyun.elektrik) { Hud.Altyazi("Elektrik yok. Önce şartel.", "", 1.5f); return; }
            if (oyun.Tedbirli(2)) { Hud.Altyazi("SPK tedbiri: sahte haber kanalları kapalı.", "SPK", 1.5f); return; }
            if (p.bekle > 0) return;
            p.yumruk++; p.zipla = 1;
            oyun.sallanti = Mathf.Max(oyun.sallanti, 0.1f);
            Ses.Yumruk();
            oyun.sonSabotaj = oyun.gecen;
            if (MufettisGoruyor() && !oyun.mufettis.yakaladi) SabotajGoruldu("Klavyeye niye vuruyorsun sen?!");
            if (p.yumruk >= A.yumrukGereken)
            {
                p.yumruk = 0; p.bekle = A.haberBekleme; p.manset = Sec(Bolum.pcMansetleri);
                oyun.ist.haber++;
                Sabotaj(A.etkiHaber, "SAHTE HABER YAYILDI");
                Ses.Bip(660); Zamanla(() => Ses.Bip(990), 0.12f);
                Hud.Altyazi(Sec(Bolum.haberSatirlari), "", 3);
            }
        }

        void TelefonAc()
        {
            if (!oyun.telefonCaliyor)
            {
                Hud.Altyazi(oyun.telefonBekle > 0 ? $"Hat sessiz. Yatırımcılar {Mathf.CeilToInt(oyun.telefonBekle)} sn sonra yine arayabilir." : "Telefon çalmıyor. Yatırımcılar alarm anında arar.", "", 2);
                return;
            }
            oyun.telefonCaliyor = false;
            oyun.alarmdaAcildi = true;
            oyun.telefonBekle = A.telefonBekleme * Market.TelefonCarpan;   // kırmızı hat: 30 sn
            if (oyun.m > 0) oyun.m *= A.telefonCarpan;
            oyun.ist.telefon++;
            Ses.Ahize();
            string soz = Sec(Bolum.telefonYalanlari);
            Hud.Altyazi(soz, "SEN", 3.5f);
            Konusma.Konus(soz, 1.3f);
            Hud.Bildir("✔ YATIRIMCI SAKİNLEŞTİ");
        }

        void GeriAlim()
        {
            if (!oyun.elektrik) { Hud.Altyazi("Terminal kapalı. Önce elektrik.", "", 1.5f); return; }
            if (oyun.modemKopuk > 0) { Hud.Altyazi("Modem bağlı değil! Geri alım emri gitmiyor.", "TERMİNAL", 1.5f); return; }
            if (oyun.terminalBekle > 0) return;
            oyun.m = Mathf.Max(-0.6f, oyun.m - A.geriAlim);
            oyun.terminalBekle = A.geriAlimBekleme * (oyun.Tedbirli(0) ? A.brutTakasCarpan : 1); // brüt takas tedbiri
            Ses.Bip(440); Zamanla(() => Ses.Bip(330), 0.14f);
            Hud.Altyazi("Botlar hisse geri alıyor... ateş biraz düştü.", "TERMİNAL", 2.5f);
            Hud.Bildir("■ GERİ ALIM");
        }

        public void OgutucuyeAt(Esya e)
        {
            if (e == null || e.sil) return;
            if (!oyun.elektrik || oyun.sikisik)
            {
                if (e == oyun.elde) Hud.Altyazi(oyun.sikisik ? "Öğütücü sıkışık!" : "Öğütücü çalışmıyor, elektrik yok!", "", 1.5f);
                return; // kutu öğütücünün üstünde bekler; düzelince kendiliğinden öğütülür
            }
            EsyaSil(e);
            oyun.ist.dosya++;
            Ses.Ogut(); Zamanla(Ses.Serit, 0.35f);
            oyun.sallanti = Mathf.Max(oyun.sallanti, 0.08f);
            var belge = Bolum.belgeRengi;
            // Konfeti: kısa ömürlü kâğıt kırıntıları yukarı fışkırır
            for (int i = 0; i < 14; i++)
                Parcacik(OgutucuNokta(Random.Range(-0.2f, 0.2f), 0.95f, 0),
                    new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.5f, 2.2f), Random.Range(-0.8f, 0.8f)),
                    belge, Random.Range(0.8f, 1.6f), Random.Range(0.02f, 0.04f), 6);
            // Şeritler: yavaşça süzülüp öğütücünün çevresine yığılır, bir süre yerde kalır
            for (int i = 0; i < 16; i++)
            {
                float ton = Random.Range(0.85f, 1f);
                Parcacik(OgutucuNokta(Random.Range(-0.18f, 0.18f), 1.0f, Random.Range(-0.1f, 0.1f)),
                    new Vector3(Random.Range(-0.9f, 0.9f), Random.Range(0.2f, 1.2f), Random.Range(-0.9f, 0.9f)),
                    new Color(belge.r * ton, belge.g * ton, belge.b * ton), Random.Range(14f, 24f), 0.05f, 2.2f, 0,
                    new Vector3(0.4f, 0.06f, Random.Range(1.6f, 2.6f)));
            }
            Sabotaj(A.etkiDosya, "DOSYA İMHA EDİLDİ");
            oyun.atimlar.Add(oyun.gecen);
            if (oyun.atimlar.Count >= A.sikismaAdet)
            {
                oyun.sikisik = true; oyun.tamir = 0; oyun.atimlar.Clear();
                Zamanla(() => { Ses.Sikisma(); Hud.Altyazi("Öğütücü sıkıştı! Dosya dolabının üstündeki İngiliz anahtarıyla vur.", "", 4); }, 0.5f);
            }
        }

        void AnahtarVur()
        {
            oyun.anahtarSalla = 1;
            var h = oyun.hedef;
            if (!(h?.sabit != null && h.sabit.ad == "Öğütücü" && oyun.sikisik)) { Ses.Vin(); return; }
            oyun.tamir++;
            oyun.sallanti = Mathf.Max(oyun.sallanti, 0.15f);
            Ses.Dan();
            for (int i = 0; i < 10; i++)
                Parcacik(OgutucuNokta(0, 0.95f, 0.25f), new Vector3(Random.Range(-2f, 2f), Random.Range(0.5f, 2.5f), Random.Range(0f, 2f)),
                    new Color(1, 0.8f, 0.3f), 0.3f, 0.02f, 9.8f, 1);
            if (oyun.tamir >= A.tamirVurus)
            {
                oyun.sikisik = false;
                Ses.Ogut();
                Hud.Altyazi("Öğütücü tamir edildi! Ama yavaş besle.", "", 2.5f);
                UyandirHepsini();
            }
        }

        public void DamacanaPatlat(Esya e, int rafNo)
        {
            if (e == null || e.sil) return;
            EsyaSil(e);
            oyun.ist.damacana++;
            oyun.damacanaSayac = A.damacanaGelis;
            oyun.raflar[rafNo].kivilcim = 3;
            Ses.Sicrama();
            for (int i = 0; i < 40; i++)
                Parcacik(RafOnu(rafNo, Random.Range(0.8f, 1.8f), Random.Range(-0.3f, 0.3f)) + new Vector3(-0.03f, 0, 0),
                    new Vector3(Random.Range(-2.5f, -0.3f), Random.Range(-0.5f, 2f), Random.Range(-1.5f, 1.5f)),
                    new Color(0.45f, 0.65f, 0.95f), Random.Range(0.6f, 1.2f), Random.Range(0.025f, 0.05f), 9.8f);
            oyun.flas = 1;
            Sabotaj(A.etkiDamacana, "SUNUCULAR ISLANDI");
            if (Random.value < A.kesintiOlasilik) Zamanla(ElektrikKes, 0.7f);
        }
    }
}
