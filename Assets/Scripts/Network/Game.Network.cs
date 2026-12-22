using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BorsaciPanigi
{
    /// <summary>
    /// Online vardiya (yol haritası 2. adım): kurucu bölümü seçip başlatır, herkes aynı bölümde açılır (faks, hikaye ve
    /// eğitim atlanır), oyuncular birbirini görür. Herkes konumunu kurucuya yollar, kurucu saniyede 15 kez herkese dağıtır.
    /// Online'da Esc oyunu durdurmaz, yalnızca kendi menünü açar. Borsa simülasyonu henüz her oyuncuda ayrı döner;
    /// kurucudan gelen "durum aynası" 3. adımda.
    /// </summary>
    public partial class Game
    {
        const string MSJ_VARDIYA = "bp.vardiya", MSJ_LOBIYE = "bp.lobiye", MSJ_KONUM = "bp.konum", MSJ_KONUMLAR = "bp.konumlar";
        const float KONUM_ARALIK = 1f / 15f;

        /// <summary>Online bir vardiyadayız (lobide ya da tek oyunculuda değil).</summary>
        [NonSerialized] public bool agVardiya;
        /// <summary>Online'da açılan kendi menün (duraklatma, ayarlar): oyun sürer, yalnız senin girdin kapanır.</summary>
        bool yerelMenu;
        /// <summary>Online vardiya için sahne değişti: yeni sahne açılınca doğrudan oyuna girilir.</summary>
        static bool bekleyenOnline;
        float agGonderT;

        class NetAvatar
        {
            public ulong id;
            public GameObject kok, ayakta, oturan;
            /// <summary>Ayaktaki modelin yürüyüşü: eşya tutarken kolları ona uzatır.</summary>
            public InspectorWalk yuruyus;
            public Vector3 p;
            public float yaw;
            public bool gorunur, ilk = true;
        }
        readonly Dictionary<ulong, NetAvatar> avatarlar = new Dictionary<ulong, NetAvatar>();
        GUIStyle etiketStil, etiketGolge;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AgMesajlari()
        {
            NetSession.Dinle(MSJ_VARDIYA, (g, r) =>
            {
                r.ReadValueSafe(out int sira);
                r.ReadValueSafe(out int no);
                r.ReadValueSafe(out int kisi);
                NetSession.vardiyaNo = no;
                NetSession.vardiyaKisi = kisi;
                if (O != null) O.AgVardiyayaGir(sira);
            });
            NetSession.Dinle(MSJ_LOBIYE, (g, r) => { if (O != null) O.AgLobiyeDon("Kurucu vardiyayı bitirdi."); });
            NetSession.Dinle(MSJ_KONUM, KonumGeldi);
            NetSession.Dinle(MSJ_KONUMLAR, KonumlarGeldi);
        }

        // ===================== Vardiya akışı =====================

        /// <summary>Kurucu: herkesi bu bölümde vardiyaya sokar.</summary>
        public static void AgVardiyaBaslat(int sira)
        {
            if (!NetSession.Kurucu || O == null) return;
            sira = Mathf.Clamp(sira, 0, O.bolumler.Length - 1);
            NetSession.VardiyaDurumu(true, sira);
            using var w = new FastBufferWriter(16, Allocator.Temp);
            w.WriteValueSafe(sira);
            w.WriteValueSafe(NetSession.vardiyaNo);
            w.WriteValueSafe(NetSession.vardiyaKisi);
            NetSession.HerkeseYolla(MSJ_VARDIYA, w, kendineDe: true);
        }

        /// <summary>Kurucu: vardiyayı bitirir, herkes lobiye döner.</summary>
        public static void AgVardiyaBitir()
        {
            if (!NetSession.Kurucu) return;
            NetSession.VardiyaDurumu(false, -1);
            using var w = new FastBufferWriter(4, Allocator.Temp);
            NetSession.HerkeseYolla(MSJ_LOBIYE, w, kendineDe: true);
        }

        /// <summary>Bu oyuncu vardiyaya girer (kurucunun mesajıyla ya da lobide "Vardiyaya katıl" ile).</summary>
        public void AgVardiyayaGir(int sira)
        {
            if (sira < 0 || sira >= bolumler.Length) return;
            yerelMenu = false;
            string sahne = bolumler[sira].sahne;
            if (!string.IsNullOrEmpty(sahne) && sahne != SahneAdi && Application.CanStreamedLevelBeLoaded(sahne))
            {
                bekleyenBolum = sira;
                bekleyenOnline = true;
                SceneManager.LoadScene(sahne);
                return;
            }
            BolumSec(sira);
            agVardiya = true;
            OyunuBaslat();
        }

        /// <summary>Vardiyadan lobiye (kurucu bitirdi, bağlantı koptu ya da oyuncu kendisi çıktı).</summary>
        public void AgLobiyeDon(string neden)
        {
            bool vardiyadaydi = agVardiya;
            agVardiya = false; yerelMenu = false;
            if (vardiyadaydi)
            {
                GameAudio.Siren(false); GameAudio.Zil(false); GameAudio.Ugultu(false);
                oturum++;   // bekleyen zamanlayıcılar iptal
                egitimAdim = -1; Hud.EgitimGizle();
                OyunuSifirla();
                Time.timeScale = 0;
                Birak_Kilit();
            }
            AvatarlariTemizle();
            if (!string.IsNullOrEmpty(neden)) NetSession.Durum(neden);
            if (NetSession.Acik)
            {
                NetLobby.Hazirla();
                Hud.Goster("online");
            }
            else if (vardiyadaydi) { NetLobby.Hazirla(); Hud.Goster("online"); }
        }

        /// <summary>Menüden çıkış: kurucu vardiyayı herkes için bitirir, katılımcı yalnız kendisi lobiye döner.</summary>
        void AgMenudenLobiye()
        {
            if (NetSession.Kurucu) AgVardiyaBitir();
            else AgLobiyeDon("Vardiyadan çıktın. Kurucu bitirene kadar \"Vardiyaya katıl\" ile dönebilirsin.");
        }

        /// <summary>Baştan al / tekrar: kurucu aynı bölümü herkes için yeniden başlatır; katılımcı kurucuyu bekler.</summary>
        void AgTekrar()
        {
            if (NetSession.Kurucu) AgVardiyaBaslat(bolumSira);
            else GameAudio.Bip(330);
        }

        /// <summary>
        /// Sonraki şirket: kurucu herkesi sıradaki bölüme götürür (online'da katalog yok; son şirketse lobiye).
        /// Katılımcı kurucunun kararını bekler (Esc ile lobiye dönebilir).
        /// </summary>
        void AgSonraki()
        {
            if (!NetSession.Kurucu) { GameAudio.Bip(330); return; }
            if (bolumSira + 1 < bolumler.Length) AgVardiyaBaslat(bolumSira + 1);
            else AgMenudenLobiye();
        }

        /// <summary>
        /// Online'da herkes başlangıç noktasında üst üste doğmasın: lobideki sıraya göre yana, sonra arkaya ve öne kayar.
        /// Aday yer doluysa (masa, duvar) ya da başlangıçla arasında engel varsa sıradaki denenir; hiçbiri olmazsa başlangıç.
        /// </summary>
        Vector3 AgDogmaKaymasi(Transform b)
        {
            if (!agVardiya) return Vector3.zero;
            int sira = NetSession.oyuncular.FindIndex(o => o.id == NetSession.BenimId);
            if (sira <= 0) return Vector3.zero;
            var sag = b.right; sag.y = 0; sag.Normalize();
            var ileri = b.forward; ileri.y = 0; ileri.Normalize();
            float d = 0.9f * ((sira + 1) / 2);
            float yon = sira % 2 == 1 ? 1 : -1;
            foreach (var k in new[] { sag * yon * d, -sag * yon * d, -ileri * d, ileri * d, sag * yon * d * 0.5f - ileri * d })
            {
                var p = b.position + k;
                if (Physics.CheckCapsule(p + Vector3.up * 0.45f, p + Vector3.up * 1.5f, 0.32f, ISIN_MASKESI, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(b.position + Vector3.up, p + Vector3.up, ISIN_MASKESI, QueryTriggerInteraction.Ignore)) continue;
                return k;
            }
            return Vector3.zero;
        }

        // ===================== Her kare =====================

        void AgGuncelle()
        {
            if (agVardiya && !NetSession.Acik) { AgLobiyeDon(string.IsNullOrEmpty(NetSession.durum) ? "Bağlantı koptu." : NetSession.durum); return; }
            if (!agVardiya) { if (avatarlar.Count > 0) AvatarlariTemizle(); return; }
            float t = Time.realtimeSinceStartup;
            if (t >= agGonderT)
            {
                agGonderT = t + KONUM_ARALIK;
                KonumYolla();
                if (NetSession.Kurucu) { KonumlariDagit(); AynaYolla(); EsyalariYolla(); }
            }
            float adt = Time.unscaledDeltaTime;
            AvatarlariGuncelle(adt);
            // Eşyalar (Game.NetworkItems.cs): kurucu sahipsiz kalanı bırakır, istemci görüntüleri kaydırır; elde tutulanlar avatara
            if (oyun.durum == "oyun")
            {
                if (NetSession.Kurucu) SahipsizleriBirak();
                else EsyaGoruntuleriniKaydir(adt);
            }
            TutulanlariYerlestir();
        }

        void KonumYolla()
        {
            if (oyun.durum != "oyun") return;
            using var w = new FastBufferWriter(64, Allocator.Temp);
            w.WriteValueSafe(NetSession.vardiyaNo);
            w.WriteValueSafe(oyuncu.transform.position);
            w.WriteValueSafe(yaw);
            w.WriteValueSafe(pitch);
            w.WriteValueSafe(oyun.oturuyor);
            NetSession.KurucuyaYolla(MSJ_KONUM, w, NetworkDelivery.UnreliableSequenced);
        }

        /// <summary>Kurucu: bir oyuncunun konumu geldi.</summary>
        static void KonumGeldi(ulong gonderen, FastBufferReader r)
        {
            if (!NetSession.Kurucu) return;
            var k = KonumOku(r);
            if (k.vardiya != NetSession.vardiyaNo) return;
            NetSession.konumlar[gonderen] = k;
        }

        static NetPose KonumOku(FastBufferReader r)
        {
            var k = new NetPose();
            r.ReadValueSafe(out k.vardiya);
            r.ReadValueSafe(out k.p);
            r.ReadValueSafe(out k.yaw);
            r.ReadValueSafe(out k.pitch);
            r.ReadValueSafe(out k.otur);
            k.zaman = Time.realtimeSinceStartup;
            return k;
        }

        /// <summary>Kurucu: herkesin konumunu istemcilere dağıtır.</summary>
        static void KonumlariDagit()
        {
            using var w = new FastBufferWriter(512, Allocator.Temp, 4096);
            var liste = NetSession.konumlar.Where(kv => kv.Value.vardiya == NetSession.vardiyaNo).ToList();
            w.WriteValueSafe(liste.Count);
            foreach (var kv in liste)
            {
                var k = kv.Value;
                w.WriteValueSafe(kv.Key);
                w.WriteValueSafe(k.vardiya); w.WriteValueSafe(k.p); w.WriteValueSafe(k.yaw); w.WriteValueSafe(k.pitch); w.WriteValueSafe(k.otur);
            }
            NetSession.HerkeseYolla(MSJ_KONUMLAR, w, NetworkDelivery.UnreliableSequenced);
        }

        /// <summary>İstemci: kurucudan herkesin konumu geldi.</summary>
        static void KonumlarGeldi(ulong gonderen, FastBufferReader r)
        {
            if (NetSession.Kurucu) return;
            r.ReadValueSafe(out int n);
            for (int i = 0; i < n; i++)
            {
                r.ReadValueSafe(out ulong id);
                NetSession.konumlar[id] = KonumOku(r);
            }
        }

        // ===================== Avatarlar =====================

        void AvatarlariGuncelle(float dt)
        {
            float simdi = Time.realtimeSinceStartup;
            bool oynuyor = oyun.durum == "oyun" || oyun.durum == "son";
            foreach (var kv in NetSession.konumlar)
            {
                if (kv.Key == NetSession.BenimId) continue;
                var k = kv.Value;
                bool gorunur = oynuyor && k.vardiya == NetSession.vardiyaNo && simdi - k.zaman < 2f;
                if (!avatarlar.TryGetValue(kv.Key, out var a))
                {
                    if (!gorunur) continue;
                    a = AvatarKur(kv.Key);
                    avatarlar[kv.Key] = a;
                }
                a.gorunur = gorunur;
                if (a.kok.activeSelf != gorunur) a.kok.SetActive(gorunur);
                if (!gorunur) { a.ilk = true; continue; }
                var hedef = new Vector3(k.p.x, Mathf.Max(0, k.p.y - 0.02f), k.p.z);
                if (a.ilk || (hedef - a.p).sqrMagnitude > 9) { a.p = hedef; a.yaw = k.yaw; a.ilk = false; }
                else
                {
                    float y = 1 - Mathf.Exp(-dt * 14);
                    a.p = Vector3.Lerp(a.p, hedef, y);
                    a.yaw = Mathf.LerpAngle(a.yaw, k.yaw, y);
                }
                a.kok.transform.SetPositionAndRotation(a.p, Quaternion.Euler(0, a.yaw, 0));
                if (a.oturan != null)
                {
                    if (a.oturan.activeSelf != k.otur) a.oturan.SetActive(k.otur);
                    if (a.ayakta.activeSelf == k.otur) a.ayakta.SetActive(!k.otur);
                }
            }
            // Listeden düşenler (ofisten çıktı)
            foreach (var id in avatarlar.Keys.Where(id => !NetSession.konumlar.ContainsKey(id)).ToList())
            {
                if (avatarlar[id].kok != null) Destroy(avatarlar[id].kok);
                avatarlar.Remove(id);
            }
        }

        /// <summary>Oyuncunun avatarı: lobideki sırasına göre bir stajyer modeli (Resources/NetPlayers, editörde kurulur).</summary>
        NetAvatar AvatarKur(ulong id)
        {
            int sira = Mathf.Max(0, NetSession.oyuncular.FindIndex(o => o.id == id)) % 4;
            var kok = new GameObject($"NetAvatar_{id}");
            var a = new NetAvatar { id = id, kok = kok };
            var ayakta = Resources.Load<GameObject>($"NetPlayers/NetPlayer_{sira}");
            var oturan = Resources.Load<GameObject>($"NetPlayers/NetPlayer_{sira}_Seated");
            if (ayakta != null)
            {
                a.ayakta = Instantiate(ayakta, kok.transform, false);
                if (oturan != null) { a.oturan = Instantiate(oturan, kok.transform, false); a.oturan.SetActive(false); }
            }
            else a.ayakta = KutuAvatar(kok.transform, sira);   // modeller kurulmamışsa basit bir kutu adam
            a.yuruyus = a.ayakta.GetComponentInChildren<InspectorWalk>(true);
            return a;
        }

        GameObject KutuAvatar(Transform ebeveyn, int sira)
        {
            var go = new GameObject("BoxAvatar");
            go.transform.SetParent(ebeveyn, false);
            Color[] renk = { new Color(0.85f, 0.75f, 0.2f), new Color(0.3f, 0.6f, 0.9f), new Color(0.85f, 0.35f, 0.3f), new Color(0.4f, 0.8f, 0.4f) };
            void Kutu(Vector3 o, Vector3 s, Color c)
            {
                var p = new GameObject("Part");
                p.transform.SetParent(go.transform, false);
                p.transform.localPosition = o; p.transform.localScale = s;
                p.AddComponent<MeshFilter>().sharedMesh = kupMesh;
                var r = p.AddComponent<MeshRenderer>();
                r.sharedMaterial = psxMateryal;
                var m = new MaterialPropertyBlock(); m.SetColor(ID_Color, c); r.SetPropertyBlock(m);
            }
            Kutu(new Vector3(0, 0.45f, 0), new Vector3(0.35f, 0.9f, 0.25f), new Color(0.2f, 0.2f, 0.25f));
            Kutu(new Vector3(0, 1.2f, 0), new Vector3(0.5f, 0.6f, 0.3f), renk[sira % 4]);
            Kutu(new Vector3(0, 1.65f, 0), new Vector3(0.25f, 0.28f, 0.25f), new Color(0.85f, 0.68f, 0.52f));
            Kutu(new Vector3(0, 1.65f, 0.13f), new Vector3(0.15f, 0.05f, 0.02f), Color.black);
            return go;
        }

        void AvatarlariTemizle()
        {
            foreach (var a in avatarlar.Values) if (a.kok != null) Destroy(a.kok);
            avatarlar.Clear();
        }

        /// <summary>Avatarların üstünde adları (duvarın arkasındakiler gösterilmez).</summary>
        void OnGUI()
        {
            if (!agVardiya || avatarlar.Count == 0 || Hud.Ekran != "oyun" || anaKamera == null) return;
            if (etiketStil == null)
            {
                etiketStil = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.85f, 0.3f) } };
                etiketGolge = new GUIStyle(etiketStil) { normal = { textColor = new Color(0, 0, 0, 0.8f) } };
            }
            int boy = Mathf.RoundToInt(15 * Screen.height / 720f);
            etiketStil.fontSize = etiketGolge.fontSize = boy;
            foreach (var a in avatarlar.Values)
            {
                if (!a.gorunur) continue;
                bool otur = a.oturan != null && a.oturan.activeSelf;
                var bas = a.p + Vector3.up * (otur ? 1.45f : 2.0f);
                var vp = anaKamera.WorldToViewportPoint(bas);
                if (vp.z <= 0.1f || vp.z > 25 || vp.x < 0 || vp.x > 1 || vp.y < 0 || vp.y > 1) continue;
                if (Physics.Linecast(kamGoz, bas, ISIN_MASKESI, QueryTriggerInteraction.Ignore)) continue;
                var r = new Rect(vp.x * Screen.width - 150, (1 - vp.y) * Screen.height - boy, 300, boy * 1.6f);
                string ad = NetSession.AdBul(a.id);
                GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), ad, etiketGolge);
                GUI.Label(r, ad, etiketStil);
            }
        }

        // ===================== Test yardımcıları (AgTest) =====================

        public float TestGecen => oyun.gecen;
        public string TestDurum => oyun.durum;
        public bool TestYerelMenu => yerelMenu;

        /// <summary>Başlangıç noktasının önüne geçip geriye (başlangıca) dön.</summary>
        public void TestBaslangicOnuneGec(float ileri)
        {
            var b = baslangicNoktasi;
            var f = b.forward; f.y = 0; f.Normalize();
            OyuncuyuYerlestir(b.position + f * ileri);
            yaw = b.eulerAngles.y + 180;
            OyuncuGuncelle(0, Time.unscaledTime);
        }

        public GameState TestOyun => oyun;
        public void TestSabotaj(float miktar, string yazi) => Sabotaj(miktar, yazi);
        public void TestElektrikKes() => ElektrikKes(true);
        public void TestFiyat(float f) => oyun.fiyat = f;
        public Vector3 TestKonumum => oyuncu.transform.position;
        public Vector3 TestBaslangic => baslangicNoktasi.position;
        public void TestDuraklat() => Duraklat();
        public void TestDevam() => Devam();

        /// <summary>Avatar kameranın önünde, ekranın orta bölümünde ve en az 1,2 m ötede.</summary>
        public bool TestAvatarOnde(ulong id)
        {
            if (!TestAvatar(id, out var p)) return false;
            var vp = anaKamera.WorldToViewportPoint(p + Vector3.up);
            return vp.z > 1.2f && vp.x > 0.25f && vp.x < 0.75f;
        }

        public int TestAvatarSayisi => avatarlar.Values.Count(a => a.gorunur);

        public bool TestAvatar(ulong id, out Vector3 p)
        {
            p = default;
            if (!avatarlar.TryGetValue(id, out var a) || !a.gorunur) return false;
            p = a.p;
            return true;
        }
    }
}
