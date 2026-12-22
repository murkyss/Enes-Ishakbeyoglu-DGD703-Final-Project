using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Sahnedeki dokulu ekran (borsa, pc0..2, terminal, tv, kapi, poster).</summary>
    [Serializable]
    public struct ScreenEntry
    {
        public string ad;
        public Renderer renderer;
    }

    /// <summary>Oyun başlarken sahnedeki nesneleri oyun mantığına bağlar.</summary>
    public partial class Game
    {
        static Vector3 V(float x, float y, float z) => UILayout.V(x, y, z);
        static float Duz(Vector3 d) => new Vector2(d.x, d.z).magnitude;

        /// <summary>
        /// Dosya kutusu bu noktada doğabilir mi: yerden düşeceği yüksekliğe kadar (yatayda her yöne dönebileceği payla) çarpışma
        /// kutusu da, çarpışmasız bir model de yok. Çarpışmasız modeller (kahve makinesi gibi) kutunun içinden geçip içinde kalmasın diye
        /// görünür sınırlarıyla sayılır; duvar ve tavan boyundakiler çarpışma kutularıyla zaten yakalanır.
        /// </summary>
        /// <param name="esyaHaric">Eşyalar (yerdeki dosyalar, damacana...) sayılmaz: noktanın kendisini denetlemek için.</param>
        public static bool DosyaYeriBos(Vector3 taban, Vector3 yari, bool esyaHaric = false)
        {
            float r = Mathf.Max(yari.x, yari.z) + 0.04f;
            var merkez = new Vector3(taban.x, 0.4f, taban.z);
            var boy = new Vector3(r, 0.37f, r);   // y: 0,03 - 0,77
            foreach (var c in Physics.OverlapBox(merkez, boy, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                if (!esyaHaric || c.GetComponentInParent<Item>() == null) return false;
            var b = new Bounds(merkez, boy * 2);
            foreach (var mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                if (!mr.enabled) continue;
                var rb = mr.bounds;
                if (rb.size.y > 2.2f || rb.max.y < 0.05f || !rb.Intersects(b)) continue;
                if (mr.GetComponentInParent<Item>() != null) continue;   // eşyaların çarpışma kutusu var
                return false;
            }
            return true;
        }

        /// <summary>Nokta doluysa aynı odada (arada duvar yok) en fazla 0,9 m ötede boş bir yer arar.</summary>
        public static bool DosyaYeriBul(Vector3 nokta, Vector3 yari, out Vector3 yer)
        {
            yer = nokta;
            if (DosyaYeriBos(nokta, yari)) return true;
            foreach (float uz in new[] { 0.35f, 0.6f, 0.9f })
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6;
                    var p = nokta + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * uz;
                    if (Physics.Linecast(nokta + Vector3.up * 0.3f, p + Vector3.up * 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    if (DosyaYeriBos(p, yari)) { yer = p; return true; }
                }
            return false;
        }

        class ItemTemplate { public Item esya; public Vector3 konum; public Quaternion donus; }
        readonly List<ItemTemplate> esyaSablonlari = new List<ItemTemplate>();
        Vector3[] klavyeTaban;
        Quaternion[] klavyeDonusTaban;
        Vector3 ahizeTaban, kolTaban, tvIsikKonum;
        Color tvIsikRenk;

        /// <summary>
        /// Oyun içi ekranların dokuları mipmap'li kopyalarla değişir: uzaktan bakınca (PSX iç çözünürlüğünde)
        /// ince çizgiler (hisse grafiği, çöküş hızı göstergesi) kaybolmasın, yumuşayarak görünsün.
        /// Varlıklara dokunmaz; kopya yalnızca oyun sırasında yaşar.
        /// </summary>
        void EkranlariNetlestir()
        {
            var kameralar = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var yeni = new System.Collections.Generic.Dictionary<RenderTexture, RenderTexture>();
            foreach (var ek in ekranlar)
            {
                if (ek.renderer == null) continue;
                var eski = ek.renderer.sharedMaterial != null ? ek.renderer.sharedMaterial.mainTexture as RenderTexture : null;
                if (eski == null || eski.useMipMap) continue;
                if (!yeni.TryGetValue(eski, out var rt))
                {
                    rt = new RenderTexture(eski.width, eski.height, 16, RenderTextureFormat.ARGB32)
                    { name = eski.name + "_mip", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear, anisoLevel = 4, wrapMode = TextureWrapMode.Clamp };
                    rt.Create();
                    foreach (var c in kameralar) if (c.targetTexture == eski) c.targetTexture = rt;
                    yeni[eski] = rt;
                }
                ek.renderer.material.mainTexture = rt;
            }
        }

        void SahneyiBagla()
        {
            EkranlariNetlestir();
            // Sahnede yerleştirilmiş eşyalar şablon olur; her oyunda kopyaları yerlerine konur
            foreach (var e in esyaKoku.GetComponentsInChildren<Item>(true))
            {
                esyaSablonlari.Add(new ItemTemplate { esya = e, konum = e.transform.position, donus = e.transform.rotation });
                e.gameObject.SetActive(false);
            }
            // Kapalı mekan gruplarındaki (ör. garajdaki modem) etkileşimler de bağlansın
            foreach (var h in FindObjectsByType<InteractableTarget>(FindObjectsInactive.Include))
            {
                h.sabit = SabitYap(h);
                h.sabit.tur = h.tur; h.sabit.no = h.no;
            }

            klavyeTaban = klavyeler.Select(k => k.localPosition).ToArray();
            klavyeDonusTaban = klavyeler.Select(k => k.localRotation).ToArray();
            ahizeTaban = ahize.localPosition;
            kolTaban = sartelKolu.transform.localPosition;
            mpb = new MaterialPropertyBlock();
            ekranMpb = new MaterialPropertyBlock();
            ortam.oyunYaziyor = true;
            tvIsikKonum = tvIsigi.transform.position; tvIsikRenk = tvIsigi.renk;
        }

        Item EsyaUret(Item kaynak, Vector3 konum, Quaternion donus)
        {
            var e = Instantiate(kaynak, konum, donus, esyaKoku);
            e.name = kaynak.name;
            e.gameObject.SetActive(true);
            Physics.IgnoreCollision(e.GetComponent<BoxCollider>(), oyuncu); // HTML'de de eşyalar oyuncuya çarpmaz
            e.agId = ++esyaSayac;
            e.agKaynak = KaynakKodu(kaynak);
            esyalar.Add(e);
            return e;
        }

        /// <summary>Online: eşyanın kaynağı (-1 dosya kutusu, -2 damacana, 0.. sahne şablonu); istemci aynı kaynaktan görüntü kurar.</summary>
        int KaynakKodu(Item kaynak)
        {
            if (kaynak == kutuPrefab) return -1;
            if (kaynak == damacanaPrefab) return -2;
            return esyaSablonlari.FindIndex(s => s.esya == kaynak);
        }

        Item KaynakBul(int kod) => kod == -1 ? kutuPrefab : kod == -2 ? damacanaPrefab : kod >= 0 && kod < esyaSablonlari.Count ? esyaSablonlari[kod].esya : null;
        int esyaSayac;

        /// <summary>Öğütücüye göre bir nokta (HTML koordinatıyla, parçacıklar için).</summary>
        Vector3 OgutucuNokta(float dx, float y, float dz)
        {
            var o = UILayout.H(ogutucu.position);
            return new Vector3(o.x + dx, y, o.z + dz);
        }

        /// <summary>Sunucu kabininin ön yüzünde bir nokta (HTML koordinatıyla).</summary>
        Vector3 RafOnu(int i, float y, float dz)
        {
            var r = UILayout.H(raflar[i].position);
            return new Vector3(r.x - 0.52f, y, r.z + dz);
        }

        /// <summary>Sunucu kabinini tekmele (küçük sabotaj).</summary>
        void SunucuTekme(int k)
        {
            if (k < 0 || k >= oyun.raflar.Length) return;
            var r = oyun.raflar[k];
            if (r.bekle > 0) return;
            r.bekle = 2.5f;
            GameAudio.Tekme();
            Sabotaj(A.etkiTekme, "SUNUCU TEKMELENDİ");
        }

        void SartelKaldir()
        {
            if (oyun.elektrik) return;
            if (oyun.kesintiKalan > 0) { Hud.Altyazi("Kesinti şebekeden. Şartel bir işe yaramaz, bekle.", "", 2); return; }
            ElektrikVer();
        }

        // ---------- Etkileşim noktaları ----------
        Interactable SabitYap(InteractableTarget h)
        {
            int k = h.no;
            switch (h.tur)
            {
                case InteractableType.Bilgisayar:
                    return new Interactable
                    {
                        ad = "Bilgisayar",
                        ipucu = () =>
                        {
                            var p = oyun.pc[k];
                            if (!oyun.elektrik) return "Bilgisayar kapalı (elektrik yok)";
                            if (oyun.Tedbirli(2)) return "SPK tedbiri: sahte haber kanalları kapalı";
                            if (p.bekle > 0) return $"Haber yayında · {Mathf.CeilToInt(p.bekle)} sn";
                            if (p.mesgul) return "Bu bilgisayarda biri yazıyor";
                            return $"{Hud.Tus("[E / Tık]")} Bilgisayara geç: sahte haber yaz";
                        },
                        e = () => PcBasla(k),
                        tik = () => PcBasla(k),
                    };
                case InteractableType.Telefon:
                    return new Interactable
                    {
                        ad = "Telefon",
                        ipucu = () => oyun.telefonCaliyor ? $"{Hud.Tus("[E]")} Telefonu aç: yatırımcıyı ikna et!"
                            : oyun.hatKalan > 0 ? "Kırmızı hat meşgul: yatırımcıyla konuşuluyor"
                            : oyun.telefonBekle > 0 ? $"Kırmızı telefon · yatırımcılar {Mathf.CeilToInt(oyun.telefonBekle)} sn sonra arayabilir" : "Kırmızı telefon (alarmda yatırımcılar arar)",
                        e = TelefonAc, tik = TelefonAc,
                    };
                case InteractableType.Sandalye:
                    return new Interactable
                    {
                        ad = "Sandalye",
                        ipucu = () => oyun.oturuyor ? null : OturmaAcik ? $"{Hud.Tus("[E]")} Otur: müfettiş gidene kadar işinin başında görün"
                            : $"{Hud.Tus("[E]")} Otur (deneme): oyunda müfettiş gelirken oturulur",
                        e = () => Otur(h.transform), tik = () => Otur(h.transform),
                    };
                case InteractableType.Terminal:
                    return new Interactable
                    {
                        ad = "Terminal",
                        ipucu = () =>
                        {
                            if (!oyun.elektrik) return "Terminal kapalı (elektrik yok)";
                            if (oyun.modemKopuk > 0) return "Terminal çevrimdışı (modem bağlantısı yok)";
                            if (oyun.terminalBekle > 0) return $"Geri alım hazırlanıyor · {Mathf.CeilToInt(oyun.terminalBekle)} sn";
                            return $"{Hud.Tus("[E]")} HİSSE GERİ ALIM: çöküşü frenle";
                        },
                        e = GeriAlim, tik = GeriAlim,
                    };
                case InteractableType.Ogutucu:
                    return new Interactable
                    {
                        ad = "Öğütücü",
                        ipucu = () =>
                        {
                            var e = oyun.elde;
                            if (oyun.sikisik) return e != null && e.tip == "anahtar" ? $"{Hud.Tus("[Tık]")} Vur! ({oyun.tamir}/{A.tamirVurus})" : "Öğütücü SIKIŞTI! İngiliz anahtarı lazım (dosya dolabının üstünde)";
                            if (!oyun.elektrik) return "Öğütücü çalışmıyor (elektrik yok)";
                            if (e != null && e.tip == "kutu") return $"{Hud.Tus("[E]")} Dosyayı öğütücüye at";
                            return "Kâğıt öğütücü (dosyaları buraya at)";
                        },
                        e = () => { if (oyun.elde != null && oyun.elde.tip == "kutu") OgutucuyeAt(oyun.elde); },
                        tik = () =>
                        {
                            if (oyun.elde != null && oyun.elde.tip == "anahtar") AnahtarVur();
                            else if (oyun.elde != null && oyun.elde.tip == "kutu") OgutucuyeAt(oyun.elde);
                        },
                    };
                case InteractableType.Sartel:
                    return new Interactable
                    {
                        ad = "Şartel",
                        ipucu = () => oyun.elektrik ? "Sigorta kutusu (şartel yukarıda)" : oyun.kesintiKalan > 0 ? "Şebekede planlı kesinti: şartel işe yaramaz" : $"{Hud.Tus("[E]")} Şarteli kaldır",
                        e = SartelKaldir,
                        tik = SartelKaldir,
                    };
                case InteractableType.Modem:
                    return new Interactable
                    {
                        ad = "Modem",
                        ipucu = () => oyun.modemKopuk > 0 ? $"Modem yeniden arıyor · {Mathf.CeilToInt(oyun.modemKopuk)} sn"
                            : oyun.modemBekle > 0 ? $"Modem (fiş yerine oturuyor · {Mathf.CeilToInt(oyun.modemBekle)} sn)"
                            : $"{Hud.Tus("[E]")} Modemin fişini çek: botlar susar, hisse kayar (terminal de gider!)",
                        e = ModemFisi, tik = ModemFisi,
                    };
                case InteractableType.Sebil:
                    return new Interactable
                    {
                        ad = "Sebil",
                        ipucu = () => esyalar.Exists(e => e.tip == "damacana") ? "Su sebili" :
                            $"Yeni damacana geliyor · {Mathf.Max(0, Mathf.CeilToInt(oyun.damacanaSayac))} sn",
                        e = () => { }, tik = () => { },
                    };
                default: // Sunucu kabini
                    Interactable s = null;
                    s = new Interactable
                    {
                        ad = "Sunucu",
                        ipucu = () =>
                        {
                            if (oyun.elde != null && oyun.elde.tip == "damacana") return $"{Hud.Tus("[E]")} Damacanayı sunucuya boşalt (ya da fırlat!)";
                            if (oyun.raflar[k].bekle > 0) return "Sunucu kabini";
                            return $"{Hud.Tus("[E]")} Kabini tekmele (küçük sabotaj)";
                        },
                        e = () =>
                        {
                            if (oyun.elde != null && oyun.elde.tip == "damacana") { DamacanaPatlat(oyun.elde, k); return; }
                            SunucuTekme(k);
                        },
                    };
                    s.tik = () => s.e();
                    return s;
            }
        }
    }
}
