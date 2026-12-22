using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>Görüntü + oyuncu: düşük çözünürlüklü render, ışıkların ayarı, hareketli parçalar, parçacıklar.</summary>
    public partial class Game
    {
        RenderTexture rt;
        int RW, RH;
        float yaw, pitch, bob;           // derece (pitch: yukarı pozitif)
        Vector3 oyuncuHiz;
        Vector3 kamGoz, kamIleri = Vector3.forward, kamSag = Vector3.right;
        MaterialPropertyBlock mpb, ekranMpb;

        static readonly int ID_Color = Shader.PropertyToID("_Color"), ID_Emi = Shader.PropertyToID("_Emi");

        class FxParticle { public Vector3 p, v, olcek; public Color c; public float omur, boy, g, emi; }
        readonly List<FxParticle> parcaciklar = new List<FxParticle>();

        /// <summary>İç çözünürlük: yükseklik sabit, genişlik ekran oranına göre (PSX hissi).</summary>
        void RtKontrol()
        {
            int rh = Mathf.Max(60, Mathf.RoundToInt(A.renderY * UserSettings.PsxCarpan));
            int rw = Mathf.Max(1, Mathf.RoundToInt(rh * (float)Screen.width / Mathf.Max(1, Screen.height)));
            if (rt != null && rt.width == rw && rt.height == rh) return;
            if (rt != null) { anaKamera.targetTexture = null; tutKamera.targetTexture = null; rt.Release(); Destroy(rt); }
            rt = new RenderTexture(rw, rh, 24, RenderTextureFormat.ARGB32) { name = "OyunGoruntusu", filterMode = FilterMode.Point, antiAliasing = 1 };
            rt.Create();
            anaKamera.targetTexture = rt;
            tutKamera.targetTexture = rt;
            Hud.OyunGoruntusu(rt);
            RW = rw; RH = rh;
        }

        void OyuncuyuYerlestir(Vector3 p)
        {
            Kalk();
            oyuncu.enabled = false;
            oyuncu.transform.position = new Vector3(p.x, 0.02f, p.z);
            oyuncu.enabled = true;
        }

        /// <summary>HTML koordinatıyla (test için).</summary>
        void OyuncuyuYerlestir(float x, float z) => OyuncuyuYerlestir(V(x, 0, z));

        void OyuncuGuncelle(float dt, float t)
        {
            var yr = Quaternion.Euler(0, yaw, 0);
            Vector3 ileri = yr * Vector3.forward, sag = yr * Vector3.right;
            if (dt > 0)
            {
                Vector3 mv = Vector3.zero;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) mv += ileri;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) mv -= ileri;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) mv += sag;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) mv -= sag;
                if (yerelMenu || Mesgul) mv = Vector3.zero;   // online: kendi menün açıkken yürünmez (oyun sürer); bilgisayarda ya da telefonda da
                if (oyun.oturuyor)
                {
                    if (mv.sqrMagnitude > 0) KalkmayaCalis();   // müfettiş gidene kadar kalkılmaz
                    mv = Vector3.zero;
                }
                float azami = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 5.2f : 3.2f;
                Vector3 hedef = mv.sqrMagnitude > 0 ? mv.normalized * azami : Vector3.zero;
                oyuncuHiz += (hedef - oyuncuHiz) * Mathf.Min(1, dt * 12);
                if (oyuncu.enabled) oyuncu.Move(oyuncuHiz * dt + Vector3.down * 2f * dt);
            }
            float hizBoy = new Vector2(oyuncuHiz.x, oyuncuHiz.z).magnitude;
            bob += hizBoy * dt * 2.4f;

            // kamera (sarsıntı + yürüme sallantısı)
            float sl = UserSettings.sarsinti ? oyun.sallanti : 0;
            float salX = (Random.value - 0.5f) * sl * 0.12f, salY = (Random.value - 0.5f) * sl * 0.12f;
            float p = pitch * Mathf.Deg2Rad + salY * 0.5f, y = yaw * Mathf.Deg2Rad + salX * 0.3f;
            kamIleri = new Vector3(Mathf.Sin(y) * Mathf.Cos(p), Mathf.Sin(p), Mathf.Cos(y) * Mathf.Cos(p));
            kamSag = sag;
            var op = GozYeri(oyuncu.transform.position, dt);
            kamGoz = new Vector3(op.x + salX, gozY + Mathf.Sin(bob * 2) * 0.035f * Mathf.Min(1, hizBoy / 3) + salY, op.z);
            var rot = Quaternion.LookRotation(kamIleri);
            SinemaUygula(ref rot, salX, salY);
            anaKamera.transform.SetPositionAndRotation(kamGoz, rot);
            tutKamera.transform.SetPositionAndRotation(kamGoz, rot);
        }

        // ---------- Parçacıklar (HTML koordinatıyla verilir) ----------
        /// <summary>olcek: küpün boyuna göre en/boy/derinlik (null = küp; ör. kâğıt şeridi için ince ve uzun).</summary>
        void Parcacik(Vector3 hp, Vector3 hv, Color c, float omur, float boy, float yercekimi = 9.8f, float emi = 0, Vector3? olcek = null)
        {
            if (parcaciklar.Count > 400) return;
            parcaciklar.Add(new FxParticle { p = UILayout.V(hp), v = UILayout.V(hv), c = c, omur = omur, boy = boy, g = yercekimi, emi = emi, olcek = olcek ?? Vector3.one });
        }

        void ParcaciklariGuncelle(float dt)
        {
            for (int i = parcaciklar.Count - 1; i >= 0; i--)
            {
                var p = parcaciklar[i];
                p.omur -= dt;
                if (p.omur <= 0) { parcaciklar.RemoveAt(i); continue; }
                p.v.y -= p.g * dt;
                p.p += p.v * dt;
                float yari = p.boy * p.olcek.y / 2;
                if (p.p.y < yari) { p.p.y = yari; p.v = new Vector3(p.v.x * 0.5f, 0, p.v.z * 0.5f); }
            }
        }

        void Boya(Renderer r, Color renk, float emi)
        {
            mpb.SetColor(ID_Color, renk);
            mpb.SetFloat(ID_Emi, emi);
            r.SetPropertyBlock(mpb);
        }

        void IsiklariAyarla(float t)
        {
            bool guc = oyun.elektrik;
            float titre = oyun.isikTitreme > 0 ? (Random.value < 0.5f ? 0.15f : 1) : 1;
            for (int i = 0; i < tavanIsiklari.Length; i++)
            {
                // 3. lamba ara sıra titrer (ofis hissi)
                float fl = i == 2 && Mathf.Sin(t * 13) * Mathf.Sin(t * 3.1f) > 0.92f ? 0.3f : 1;
                tavanIsiklari[i].carpan = (guc ? 1 : 0) * fl * titre;
            }
            // Alarm: lambanın çevresinde dönen kırmızı ışık
            alarmIsigi.carpan = oyun.alarm ? 1 : 0;
            if (oyun.alarm)
            {
                float a = t * 6;
                var m = alarmLambasi.transform.position;
                alarmIsigi.transform.position = new Vector3(m.x + Mathf.Cos(a) * 3, 2.2f, m.z - Mathf.Sin(a) * 3);
            }
            flasIsigi.carpan = oyun.flas * 1.5f;
            tvIsigi.carpan = oyun.tvAcik > 0 && guc ? 1 : 0;
            // Müfettişin feneri: TV ışığının yerini alır (shader 8 ışıkla sınırlı, elektrik yokken TV zaten sönük)
            var mf = oyun.mufettis;
            if (mf.faz == "iceride" && mf.fener && devriyeMufettis != null)
            {
                // Işık elindeki fenerden çıkar (yürürken onunla sallanır)
                var fn = mufettisFeneri != null ? mufettisFeneri.transform : null;
                tvIsigi.transform.position = fn != null ? fn.position + fn.forward * 1.6f : devriyeMufettis.position + devriyeMufettis.forward * 1.6f + Vector3.up * 1.0f;
                tvIsigi.renk = new Color(1f, 0.92f, 0.7f);
                tvIsigi.carpan = 1.4f;
            }
            else { tvIsigi.transform.position = tvIsikKonum; tvIsigi.renk = tvIsikRenk; }

            Color amb = guc ? ortam.ortamIsigi : new Color(0.022f, 0.022f, 0.03f);
            if (oyun.alarm) amb.r += 0.12f + 0.08f * Mathf.Sin(t * 12);
            ortam.calismaOrtam = amb;
            ortam.calismaSis = guc ? ortam.sis : Color.black;
            ortam.kameraKonum = kamGoz;
            ortam.kameraYon = kamIleri;
            ortam.fener = oyun.fener;
            ortam.calismaCozunurluk = new Vector2(RW, RH);
        }

        void Ciz(float t)
        {
            RtKontrol();
            IsiklariAyarla(t);
            KuralCiz(t);
            bool guc = oyun.elektrik;

            // tavan lambaları
            foreach (var l in tavanLambalari)
                Boya(l, guc ? new Color(1, 0.97f, 0.85f) : new Color(0.25f, 0.25f, 0.24f), guc ? 1 : 0);
            // alarm lambası döner
            alarmLambasi.transform.rotation = Quaternion.Euler(0, t * 6 * Mathf.Rad2Deg, 0);
            Boya(alarmLambasi, oyun.alarm ? new Color(1, 0.15f, 0.1f) : new Color(0.4f, 0.08f, 0.06f), oyun.alarm ? 1 : 0);
            // klavyeler yumruklanınca zıplar
            for (int i = 0; i < klavyeler.Length; i++)
            {
                float z = oyun.pc[i].zipla;
                klavyeler[i].localPosition = klavyeTaban[i] + Vector3.up * z * 0.06f;
                klavyeler[i].localRotation = klavyeDonusTaban[i] * Quaternion.Euler(0, -z * 0.2f * Mathf.Rad2Deg, z * 0.15f * Mathf.Rad2Deg);
            }
            // telefon ahizesi çalarken titrer
            float zt = oyun.telefonCaliyor && GameTime.t % 3 < 1.4f ? Mathf.Sin(t * 60) * 0.012f : 0;
            ahize.localPosition = ahizeTaban + Vector3.right * zt + (oyun.hatKalan > 0 ? Vector3.up * 0.09f : Vector3.zero);   // hat açıkken ahize kalkık
            // öğütücü ışığı
            Boya(ogutucuLedi, !guc ? new Color(0.1f, 0.1f, 0.1f)
                : oyun.sikisik ? (Mathf.FloorToInt(t * 4) % 2 == 1 ? new Color(1, 0.1f, 0.05f) : new Color(0.3f, 0.05f, 0.05f))
                : new Color(0.2f, 1, 0.3f), 1);
            // sunucu LED'leri (kabin başına 8 sıra x 2 sütun)
            for (int i = 0; i < raflar.Length; i++)
            {
                var r = oyun.raflar[i];
                for (int k = 0; k < 8; k++)
                {
                    float hash = Mathf.Sin(k * 12.9f + i * 78.2f + Mathf.Floor(t * (3 + k % 3)) * 3.7f);
                    Color c;
                    if (!guc) c = k == 0 && Mathf.FloorToInt(t * 2) % 2 == 1 ? new Color(1, 0.1f, 0.05f) : new Color(0.08f, 0.08f, 0.08f);
                    else if (r.kivilcim > 0) c = Random.value < 0.5f ? new Color(1, 0.2f, 0.1f) : new Color(0.2f, 0.05f, 0.05f);
                    else c = hash > 0.3f ? new Color(0.2f, 1, 0.3f) : hash > -0.2f ? new Color(1, 0.7f, 0.1f) : new Color(0.05f, 0.2f, 0.08f);
                    int n = i * 16 + k * 2;
                    if (n + 1 >= sunucuLedleri.Length) continue;
                    Boya(sunucuLedleri[n], c, 1);
                    Boya(sunucuLedleri[n + 1], hash > 0 ? c : new Color(0.05f, 0.08f, 0.05f), 1);
                }
            }
            // şartel kolu: elektrik varken yukarıda
            sartelKolu.transform.localPosition = kolTaban + Vector3.up * (guc ? 0 : -0.2f);
            Boya(sartelKolu, guc ? new Color(0.2f, 0.2f, 0.2f) : new Color(0.9f, 0.2f, 0.1f), guc ? 0 : 0.5f);

            // parçacıklar (anlık; sahneye kaydedilmez)
            foreach (var p in parcaciklar)
            {
                mpb.SetColor(ID_Color, p.c);
                mpb.SetFloat(ID_Emi, p.emi);
                Graphics.DrawMesh(kupMesh, Matrix4x4.TRS(p.p, Quaternion.Euler(0, p.p.x * 7 * Mathf.Rad2Deg, p.p.z * 5 * Mathf.Rad2Deg), p.olcek * p.boy),
                    psxMateryal, 0, null, 0, mpb);
            }

            // ekranların ışıması (elektrik yoksa monitörler söner, borsa ekranı UPS'te)
            foreach (var ek in ekranlar)
            {
                if (ek.renderer == null) continue;
                float acik = ek.ad == "poster" ? 0 : ek.ad == "kapi" ? (guc ? 0.55f : 0.25f) : ek.ad == "borsa" ? 1 : guc ? 1 : 0;
                ekranMpb.SetFloat(ID_Emi, acik);
                ek.renderer.SetPropertyBlock(ekranMpb);
            }

            // eldeki eşya: kameranın önünde
            var e = oyun.elde;
            if (e != null)
            {
                float sal = oyun.anahtarSalla;
                Vector3 f = kamIleri, r = kamSag, ust = Vector3.Cross(f, r);
                Vector3 p = kamGoz + f * (0.62f - sal * 0.15f) + r * 0.26f + ust * (-0.26f + sal * 0.08f);
                if (e.tip == "kutu" || e.tip == "damacana") p = kamGoz + f * 0.65f + ust * -0.3f;
                bool anahtar = e.tip == "anahtar";
                var don = Quaternion.Euler(0, yaw + (anahtar ? 1.2f * Mathf.Rad2Deg : 0), 0) * Quaternion.Euler(0, 0, anahtar ? (-0.3f - sal * 1.2f) * Mathf.Rad2Deg : 0);
                e.transform.SetPositionAndRotation(p, don);
            }
        }
    }
}
