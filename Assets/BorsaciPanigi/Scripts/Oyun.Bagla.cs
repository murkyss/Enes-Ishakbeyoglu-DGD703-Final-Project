using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Sahnedeki dokulu ekran (borsa, pc0..2, terminal, tv, kapi, poster).</summary>
    [Serializable]
    public struct EkranKaydi
    {
        public string ad;
        public Renderer renderer;
    }

    /// <summary>Oyun başlarken sahnedeki nesneleri oyun mantığına bağlar.</summary>
    public partial class Oyun
    {
        static Vector3 V(float x, float y, float z) => Yerlesim.V(x, y, z);
        static float Duz(Vector3 d) => new Vector2(d.x, d.z).magnitude;

        class EsyaSablonu { public Esya esya; public Vector3 konum; public Quaternion donus; }
        readonly List<EsyaSablonu> esyaSablonlari = new List<EsyaSablonu>();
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
            foreach (var e in esyaKoku.GetComponentsInChildren<Esya>(true))
            {
                esyaSablonlari.Add(new EsyaSablonu { esya = e, konum = e.transform.position, donus = e.transform.rotation });
                e.gameObject.SetActive(false);
            }
            // Kapalı mekan gruplarındaki (ör. garajdaki modem) etkileşimler de bağlansın
            foreach (var h in FindObjectsByType<SabitHedef>(FindObjectsInactive.Include)) h.sabit = SabitYap(h);

            klavyeTaban = klavyeler.Select(k => k.localPosition).ToArray();
            klavyeDonusTaban = klavyeler.Select(k => k.localRotation).ToArray();
            ahizeTaban = ahize.localPosition;
            kolTaban = sartelKolu.transform.localPosition;
            mpb = new MaterialPropertyBlock();
            ekranMpb = new MaterialPropertyBlock();
            ortam.oyunYaziyor = true;
            tvIsikKonum = tvIsigi.transform.position; tvIsikRenk = tvIsigi.renk;
        }

        Esya EsyaUret(Esya kaynak, Vector3 konum, Quaternion donus)
        {
            var e = Instantiate(kaynak, konum, donus, esyaKoku);
            e.name = kaynak.name;
            e.gameObject.SetActive(true);
            Physics.IgnoreCollision(e.GetComponent<BoxCollider>(), oyuncu); // HTML'de de eşyalar oyuncuya çarpmaz
            esyalar.Add(e);
            return e;
        }

        /// <summary>Öğütücüye göre bir nokta (HTML koordinatıyla, parçacıklar için).</summary>
        Vector3 OgutucuNokta(float dx, float y, float dz)
        {
            var o = Yerlesim.H(ogutucu.position);
            return new Vector3(o.x + dx, y, o.z + dz);
        }

        /// <summary>Sunucu kabininin ön yüzünde bir nokta (HTML koordinatıyla).</summary>
        Vector3 RafOnu(int i, float y, float dz)
        {
            var r = Yerlesim.H(raflar[i].position);
            return new Vector3(r.x - 0.52f, y, r.z + dz);
        }

        void SartelKaldir()
        {
            if (oyun.elektrik) return;
            if (oyun.kesintiKalan > 0) { Hud.Altyazi("Kesinti şebekeden. Şartel bir işe yaramaz, bekle.", "", 2); return; }
            ElektrikVer();
        }

        // ---------- Etkileşim noktaları ----------
        Sabit SabitYap(SabitHedef h)
        {
            int k = h.no;
            switch (h.tur)
            {
                case SabitTur.Bilgisayar:
                    return new Sabit
                    {
                        ad = "Bilgisayar",
                        ipucu = () =>
                        {
                            var p = oyun.pc[k];
                            if (!oyun.elektrik) return "Bilgisayar kapalı (elektrik yok)";
                            if (oyun.Tedbirli(2)) return "SPK tedbiri: sahte haber kanalları kapalı";
                            if (p.bekle > 0) return $"Haber yayında · {Mathf.CeilToInt(p.bekle)} sn";
                            return $"{Hud.Tus("[E / Tık]")} Klavyeyi yumrukla: sahte haber ({p.yumruk}/{A.yumrukGereken})";
                        },
                        e = () => Yumrukla(k),
                        tik = () => Yumrukla(k),
                    };
                case SabitTur.Telefon:
                    return new Sabit
                    {
                        ad = "Telefon",
                        ipucu = () => oyun.telefonCaliyor ? $"{Hud.Tus("[E]")} Telefonu aç ve yalan söyle!"
                            : oyun.telefonBekle > 0 ? $"Kırmızı telefon · yatırımcılar {Mathf.CeilToInt(oyun.telefonBekle)} sn sonra arayabilir" : "Kırmızı telefon (alarmda yatırımcılar arar)",
                        e = TelefonAc, tik = TelefonAc,
                    };
                case SabitTur.Sandalye:
                    return new Sabit
                    {
                        ad = "Sandalye",
                        ipucu = () => OturmaVar && !oyun.oturuyor ? $"{Hud.Tus("[E]")} Masaya otur: müfettiş gelince işinin başında görün" : null,
                        e = () => Otur(h.transform), tik = () => Otur(h.transform),
                    };
                case SabitTur.Terminal:
                    return new Sabit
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
                case SabitTur.Ogutucu:
                    return new Sabit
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
                case SabitTur.Sartel:
                    return new Sabit
                    {
                        ad = "Şartel",
                        ipucu = () => oyun.elektrik ? "Sigorta kutusu (şartel yukarıda)" : oyun.kesintiKalan > 0 ? "Şebekede planlı kesinti: şartel işe yaramaz" : $"{Hud.Tus("[E]")} Şarteli kaldır",
                        e = SartelKaldir,
                        tik = SartelKaldir,
                    };
                case SabitTur.Modem:
                    return new Sabit
                    {
                        ad = "Modem",
                        ipucu = () => oyun.modemKopuk > 0 ? $"Modem yeniden arıyor · {Mathf.CeilToInt(oyun.modemKopuk)} sn"
                            : oyun.modemBekle > 0 ? $"Modem (fiş yerine oturuyor · {Mathf.CeilToInt(oyun.modemBekle)} sn)"
                            : $"{Hud.Tus("[E]")} Modemin fişini çek: botlar susar, hisse kayar (terminal de gider!)",
                        e = ModemFisi, tik = ModemFisi,
                    };
                case SabitTur.Sebil:
                    return new Sabit
                    {
                        ad = "Sebil",
                        ipucu = () => esyalar.Exists(e => e.tip == "damacana") ? "Su sebili" :
                            $"Yeni damacana geliyor · {Mathf.Max(0, Mathf.CeilToInt(oyun.damacanaSayac))} sn",
                        e = () => { }, tik = () => { },
                    };
                default: // Sunucu kabini
                    Sabit s = null;
                    s = new Sabit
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
                            var r = oyun.raflar[k];
                            if (r.bekle > 0) return;
                            r.bekle = 2.5f;
                            Ses.Tekme();
                            Sabotaj(A.etkiTekme, "SUNUCU TEKMELENDİ");
                        },
                    };
                    s.tik = () => s.e();
                    return s;
            }
        }
    }
}
