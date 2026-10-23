using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace BorsaciPanigi
{
    /// <summary>12. Çizim + 13. oyuncu: düşük çözünürlüklü render, global ışıklar, dinamik nesneler, parçacıklar.</summary>
    public partial class Oyun
    {
        Material matOpak, matCam;
        Camera anaKamera, tutKamera;
        RenderTexture rt;
        int RW, RH;
        CharacterController oyuncuCC;
        Transform oyuncuT;
        float yaw, pitch, bob;           // derece (pitch: yukarı pozitif)
        Vector3 oyuncuHiz;
        Vector3 kamGoz, kamIleri = Vector3.forward, kamSag = Vector3.right;
        MaterialPropertyBlock mpb, ekranMpb;
        Mesh kupMesh;

        static readonly int ID_Color = Shader.PropertyToID("_Color"), ID_Emi = Shader.PropertyToID("_Emi");
        static readonly int ID_LP = Shader.PropertyToID("_LP"), ID_LC = Shader.PropertyToID("_LC"), ID_Amb = Shader.PropertyToID("_Amb");
        static readonly int ID_CamPos = Shader.PropertyToID("_CamPos"), ID_FlDir = Shader.PropertyToID("_FlDir"), ID_Fl = Shader.PropertyToID("_Fl");
        static readonly int ID_Fog = Shader.PropertyToID("_Fog"), ID_Res = Shader.PropertyToID("_Res");
        readonly Vector4[] lp = new Vector4[8], lc = new Vector4[8];

        class ParcacikV { public Vector3 p, v; public Color c; public float omur, boy, g, emi; }
        readonly List<ParcacikV> parcaciklar = new List<ParcacikV>();

        void MateryalleriKur()
        {
            var sh = Resources.Load<Shader>("BorsaciPSX");
            if (sh == null) sh = Shader.Find("BorsaciPanigi/PSX");
            matOpak = new Material(sh) { name = "PSX_Opak" };
            matCam = new Material(sh) { name = "PSX_Cam", renderQueue = 3000 };
            matCam.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            matCam.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            matCam.SetFloat("_ZWrite", 0);
            matCam.SetFloat("_Alpha", 0.16f);
            matCam.SetFloat("_Emi", 0.3f);
            matCam.SetColor("_Color", new Color(0.75f, 0.9f, 0.95f));
            mpb = new MaterialPropertyBlock();
            ekranMpb = new MaterialPropertyBlock();
            kupMesh = Geo.Kup();
        }

        Camera Kamera(string ad, int derinlik, int maske, CameraClearFlags temizle, float yakin)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Camera>();
            c.depth = derinlik; c.cullingMask = maske; c.clearFlags = temizle;
            c.backgroundColor = new Color(0.01f, 0.01f, 0.015f);
            c.fieldOfView = 72; c.nearClipPlane = yakin; c.farClipPlane = 40;
            c.allowHDR = false; c.allowMSAA = false;
            return c;
        }

        void KameralariKur()
        {
            foreach (var l in FindObjectsByType<AudioListener>()) l.enabled = false;

            var og = new GameObject("Oyuncu") { layer = 2 };
            og.transform.SetParent(transform, false);
            oyuncuCC = og.AddComponent<CharacterController>();
            oyuncuCC.radius = 0.28f; oyuncuCC.height = 1.7f; oyuncuCC.center = new Vector3(0, 0.86f, 0);
            oyuncuCC.stepOffset = 0.05f; oyuncuCC.skinWidth = 0.02f; oyuncuCC.slopeLimit = 45;
            oyuncuT = og.transform;

            anaKamera = Kamera("AnaKamera", 0, ~((1 << 5) | (1 << TUT_KATMANI)), CameraClearFlags.SolidColor, 0.05f);
            anaKamera.gameObject.AddComponent<AudioListener>();
            // Eldeki eşya ayrı kamerada, derinlik temizlenerek çizilir (duvara gömülmesin)
            tutKamera = Kamera("TutKamera", 1, 1 << TUT_KATMANI, CameraClearFlags.Depth, 0.01f);
            // Ekrana boş bir kamera; oyun görüntüsü arayüzdeki RawImage ile pikselli büyütülür
            var ek = Kamera("EkranKamerasi", 10, 0, CameraClearFlags.SolidColor, 0.3f);
            ek.backgroundColor = Color.black;
            RtKontrol();
        }

        void OyuncuyuYerlestir(float x, float z)
        {
            oyuncuCC.enabled = false;
            oyuncuT.position = V(x, 0.02f, z);
            oyuncuCC.enabled = true;
        }

        /// <summary>İç çözünürlük: yükseklik sabit, genişlik ekran oranına göre (PSX hissi).</summary>
        void RtKontrol()
        {
            int rh = Mathf.Max(60, A.renderY);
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
                float azami = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 5.2f : 3.2f;
                Vector3 hedef = mv.sqrMagnitude > 0 ? mv.normalized * azami : Vector3.zero;
                oyuncuHiz += (hedef - oyuncuHiz) * Mathf.Min(1, dt * 12);
                oyuncuCC.Move(oyuncuHiz * dt + Vector3.down * 2f * dt);
            }
            float hizBoy = new Vector2(oyuncuHiz.x, oyuncuHiz.z).magnitude;
            bob += hizBoy * dt * 2.4f;

            // kamera (sarsıntı + yürüme sallantısı)
            float sl = oyun.sallanti;
            float salX = (Random.value - 0.5f) * sl * 0.12f, salY = (Random.value - 0.5f) * sl * 0.12f;
            float p = pitch * Mathf.Deg2Rad + salY * 0.5f, y = yaw * Mathf.Deg2Rad + salX * 0.3f;
            kamIleri = new Vector3(Mathf.Sin(y) * Mathf.Cos(p), Mathf.Sin(p), Mathf.Cos(y) * Mathf.Cos(p));
            kamSag = sag;
            var op = oyuncuT.position;
            kamGoz = new Vector3(op.x + salX, 1.6f + Mathf.Sin(bob * 2) * 0.035f * Mathf.Min(1, hizBoy / 3) + salY, op.z);
            var rot = Quaternion.LookRotation(kamIleri);
            anaKamera.transform.SetPositionAndRotation(kamGoz, rot);
            tutKamera.transform.SetPositionAndRotation(kamGoz, rot);
        }

        // ---------- Parçacıklar (HTML koordinatıyla verilir) ----------
        void Parcacik(Vector3 hp, Vector3 hv, Color c, float omur, float boy, float yercekimi = 9.8f, float emi = 0)
        {
            if (parcaciklar.Count > 400) return;
            parcaciklar.Add(new ParcacikV { p = V(hp), v = V(hv), c = c, omur = omur, boy = boy, g = yercekimi, emi = emi });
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
                if (p.p.y < p.boy / 2) { p.p.y = p.boy / 2; p.v = new Vector3(p.v.x * 0.5f, 0, p.v.z * 0.5f); }
            }
        }

        void KupCiz(Vector3 konum, Quaternion don, Vector3 olcek, Color renk, float emi = 0)
        {
            mpb.SetColor(ID_Color, renk);
            mpb.SetFloat(ID_Emi, emi);
            Graphics.DrawMesh(kupMesh, Matrix4x4.TRS(konum, don, olcek), matOpak, 0, null, 0, mpb);
        }

        void IsiklariHazirla(float t)
        {
            bool guc = oyun.elektrik;
            float titre = oyun.isikTitreme > 0 ? (Random.value < 0.5f ? 0.15f : 1) : 1;
            for (int i = 0; i < 5; i++)
            {
                var p = tavanIsiklari[i].p;
                // 3. lamba ara sıra titrer (ofis hissi)
                float fl = i == 2 && Mathf.Sin(t * 13) * Mathf.Sin(t * 3.1f) > 0.92f ? 0.3f : 1;
                var renk = i == 4 ? new Color(0.55f, 0.7f, 0.95f) : new Color(0.95f, 0.88f, 0.62f);
                float k = 0.95f * (guc ? 1 : 0) * fl * titre;
                lp[i] = new Vector4(p.x, 2.6f, p.z, 0);
                lc[i] = new Vector4(renk.r * k, renk.g * k, renk.b * k, 7.5f);
            }
            // Alarm lambası: dönen kırmızı ışık
            if (oyun.alarm)
            {
                float a = t * 6;
                lp[5] = V(Mathf.Cos(a) * 3, 2.2f, 0.5f + Mathf.Sin(a) * 3);
                lc[5] = new Vector4(1.6f, 0.08f, 0.04f, 8);
            }
            else { lp[5] = new Vector4(0, -10, 0, 0); lc[5] = new Vector4(0, 0, 0, 1); }
            // Kıvılcım / sıçrama flaşı
            float f = oyun.flas * 1.5f;
            lp[6] = V(9.6f, 1.5f, -1.8f);
            lc[6] = new Vector4(0.6f * f, 0.75f * f, 1.0f * f, 6);
            // TV parıltısı
            lp[7] = V(-6.2f, 2.0f, -2.0f);
            lc[7] = oyun.tvAcik > 0 && guc ? new Vector4(0.2f, 0.3f, 0.7f, 4) : new Vector4(0, 0, 0, 4);

            Shader.SetGlobalVectorArray(ID_LP, lp);
            Shader.SetGlobalVectorArray(ID_LC, lc);
            Vector4 amb = guc ? new Vector4(0.2f, 0.19f, 0.16f, 0) : new Vector4(0.022f, 0.022f, 0.03f, 0);
            if (oyun.alarm) amb.x += 0.12f + 0.08f * Mathf.Sin(t * 12);
            Shader.SetGlobalVector(ID_Amb, amb);
            Shader.SetGlobalVector(ID_CamPos, kamGoz);
            Shader.SetGlobalVector(ID_FlDir, kamIleri);
            Shader.SetGlobalFloat(ID_Fl, oyun.fener ? 1 : 0);
            Shader.SetGlobalVector(ID_Fog, guc ? new Vector4(0.05f, 0.05f, 0.045f, 0) : Vector4.zero);
            Shader.SetGlobalVector(ID_Res, new Vector4(RW, RH, 0, 0));
        }

        void Ciz(float t)
        {
            RtKontrol();
            IsiklariHazirla(t);
            bool guc = oyun.elektrik;

            // tavan lambaları
            foreach (var (p, s) in tavanIsiklari)
                KupCiz(p, Quaternion.identity, s, guc ? new Color(1, 0.97f, 0.85f) : new Color(0.25f, 0.25f, 0.24f), guc ? 1 : 0);
            // alarm lambası
            KupCiz(V(0, 2.88f, 0.5f), Quaternion.Euler(0, t * 6 * Mathf.Rad2Deg, 0), new Vector3(0.18f, 0.16f, 0.18f),
                oyun.alarm ? new Color(1, 0.15f, 0.1f) : new Color(0.4f, 0.08f, 0.06f), oyun.alarm ? 1 : 0);
            // klavyeler (yumruklanınca zıplar)
            for (int i = 0; i < BILGISAYAR_MASALARI.Length; i++)
            {
                var m = MASALAR[BILGISAYAR_MASALARI[i]];
                float z = oyun.pc[i].zipla;
                KupCiz(V(m.x, 0.755f + z * 0.06f, m.y + 0.2f), Quaternion.Euler(0, -z * 0.2f * Mathf.Rad2Deg, z * 0.15f * Mathf.Rad2Deg),
                    new Vector3(0.44f, 0.03f, 0.15f), new Color(0.72f, 0.68f, 0.57f));
            }
            // telefon ahizesi (çalarken titrer)
            {
                var tm = MASALAR[TELEFON_MASASI];
                float z = oyun.telefonCaliyor && Time.unscaledTime % 3 < 1.4f ? Mathf.Sin(t * 60) * 0.012f : 0;
                KupCiz(V(tm.x - 0.1f + z, 0.83f, tm.y - 0.02f), Quaternion.identity, new Vector3(0.26f, 0.05f, 0.07f), new Color(0.82f, 0.12f, 0.09f));
            }
            // öğütücü ışığı
            {
                var c = !guc ? new Color(0.1f, 0.1f, 0.1f) : oyun.sikisik ? (Mathf.FloorToInt(t * 4) % 2 == 1 ? new Color(1, 0.1f, 0.05f) : new Color(0.3f, 0.05f, 0.05f)) : new Color(0.2f, 1, 0.3f);
                KupCiz(V(OGUTUCU.x + 0.2f, 0.88f, OGUTUCU.y + 0.252f), Quaternion.identity, new Vector3(0.05f, 0.05f, 0.01f), c, 1);
            }
            // sunucu LED'leri
            var ledBoy = new Vector3(0.012f, 0.025f, 0.04f);
            for (int i = 0; i < RAFLAR.Length; i++)
            {
                var r = oyun.raflar[i];
                float zc = RAFLAR[i];
                for (int k = 0; k < 8; k++)
                {
                    float y = 0.32f + k * 0.22f;
                    float hash = Mathf.Sin(k * 12.9f + i * 78.2f + Mathf.Floor(t * (3 + k % 3)) * 3.7f);
                    Color c;
                    if (!guc) c = k == 0 && Mathf.FloorToInt(t * 2) % 2 == 1 ? new Color(1, 0.1f, 0.05f) : new Color(0.08f, 0.08f, 0.08f);
                    else if (r.kivilcim > 0) c = Random.value < 0.5f ? new Color(1, 0.2f, 0.1f) : new Color(0.2f, 0.05f, 0.05f);
                    else c = hash > 0.3f ? new Color(0.2f, 1, 0.3f) : hash > -0.2f ? new Color(1, 0.7f, 0.1f) : new Color(0.05f, 0.2f, 0.08f);
                    KupCiz(V(9.885f, y, zc + 0.2f), Quaternion.identity, ledBoy, c, 1);
                    KupCiz(V(9.885f, y, zc + 0.12f), Quaternion.identity, ledBoy, hash > 0 ? c : new Color(0.05f, 0.08f, 0.05f), 1);
                }
            }
            // şartel kolu
            KupCiz(V(SARTEL.x, SARTEL.y + (guc ? 0.08f : -0.12f), SARTEL.z + 0.06f), Quaternion.identity, new Vector3(0.06f, 0.16f, 0.06f),
                guc ? new Color(0.2f, 0.2f, 0.2f) : new Color(0.9f, 0.2f, 0.1f), guc ? 0 : 0.5f);
            // parçacıklar
            foreach (var p in parcaciklar)
                KupCiz(p.p, Quaternion.Euler(0, p.p.x * 7 * Mathf.Rad2Deg, p.p.z * 5 * Mathf.Rad2Deg), Vector3.one * p.boy, p.c, p.emi);

            // ekranların ışıması (elektrik yoksa monitörler söner, borsa ekranı UPS'te)
            foreach (var kv in ekranRenderer)
            {
                float acik = kv.Key == "poster" ? 0 : kv.Key == "kapi" ? (guc ? 0.55f : 0.25f) : kv.Key == "borsa" ? 1 : guc ? 1 : 0;
                ekranMpb.SetFloat(ID_Emi, acik);
                kv.Value.SetPropertyBlock(ekranMpb);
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
