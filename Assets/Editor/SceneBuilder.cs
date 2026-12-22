using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Oyun sahnesini Unity nesneleriyle kurar: bina, ofis, sunucu odası, ışıklar, etkileşim alanları,
    /// eşyalar (prefab), oyuncu, kameralar, ekranlar ve arayüz. Ölçüler HTML sürümüyle birebir aynı.
    /// Kurulduktan sonra her şey sahnede düzenlenebilir; oyun kodu konumları sahneden okur.
    /// </summary>
    public static partial class SceneBuilder
    {
        static Mesh kup, dortgen;
        static readonly System.Random rnd = new System.Random(11);

        static Vector3 V(float x, float y, float z) => UILayout.V(x, y, z);
        static Color C(float r, float g, float b) => new Color(r, g, b, 1);
        static Material M(string ad, float r, float g, float b, float isima = 0) => AssetUtils.Mat(ad, C(r, g, b), isima);

        // ---- Renk paleti (HTML'deki R nesnesi) ----
        static Material Duvar => M("Duvar", 0.62f, 0.57f, 0.45f);
        static Material Supurgelik => M("Supurgelik", 0.3f, 0.27f, 0.22f);
        static Material Tavan => M("Tavan", 0.68f, 0.67f, 0.6f);
        static Material MasaM => M("Masa", 0.56f, 0.45f, 0.31f);
        static Material Bej => M("Bej", 0.78f, 0.74f, 0.62f);
        static Material Bej2 => M("Bej2", 0.68f, 0.64f, 0.53f);
        static Material Koyu => M("Koyu", 0.16f, 0.16f, 0.18f);
        static Material Metal => M("Metal", 0.42f, 0.44f, 0.47f);
        static Material Ahsap => M("Ahsap", 0.42f, 0.29f, 0.18f);
        static Material SandalyeM => M("Sandalye", 0.18f, 0.2f, 0.3f);
        static Material Kirmizi => M("Kirmizi", 0.75f, 0.1f, 0.08f);
        static Material Beyaz => M("PSX_Opak", 1, 1, 1);

        // ---------- Nesne yardımcıları (HTML koordinatıyla) ----------
        static Transform Grup(string ad, Transform ebeveyn, Vector3 konum)
        {
            var go = new GameObject(ad);
            if (ebeveyn != null) go.transform.SetParent(ebeveyn, false);
            go.transform.position = konum;
            return go.transform;
        }

        static Renderer Gorunum(GameObject go, Mesh mesh, Material m)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = m;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off;
            mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return mr;
        }

        /// <summary>Merkezi (cx, cy, cz) olan kutu.</summary>
        static GameObject KupM(string ad, Transform e, float cx, float cy, float cz, float sx, float sy, float sz, Material m, bool carp = false, bool statik = true)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(e, false);
            go.transform.position = V(cx, cy, cz);
            go.transform.localScale = new Vector3(sx, sy, sz);
            Gorunum(go, kup, m);
            if (carp) go.AddComponent<BoxCollider>();
            if (statik) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return go;
        }

        /// <summary>Tabanı y0'da olan kutu (mobilya kurmak için).</summary>
        static GameObject Kutu(string ad, Transform e, float cx, float y0, float cz, float sx, float sy, float sz, Material m, bool carp = false, bool statik = true)
            => KupM(ad, e, cx, y0 + sy / 2, cz, sx, sy, sz, m, carp, statik);

        /// <summary>Sadece çarpışma kutusu (görünmez).</summary>
        static GameObject Carp(string ad, Transform e, float x1, float y1, float z1, float x2, float y2, float z2)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(e, false);
            go.transform.position = V((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2);
            go.AddComponent<BoxCollider>().size = new Vector3(Mathf.Abs(x2 - x1), Mathf.Abs(y2 - y1), Mathf.Abs(z2 - z1));
            return go;
        }

        /// <summary>Görünmez etkileşim alanı (bakılınca ipucu, E ile kullanılır).</summary>
        static InteractableTarget Etkilesim(InteractableType tur, int no, Transform e, float x1, float y1, float z1, float x2, float y2, float z2)
        {
            var go = Carp("Etkilesim_" + tur, e, x1, y1, z1, x2, y2, z2);
            go.GetComponent<BoxCollider>().isTrigger = true;
            var h = go.AddComponent<InteractableTarget>();
            h.tur = tur; h.no = no;
            return h;
        }

        /// <summary>Dokulu ekran. yon: ekranın baktığı yön (Unity koordinatı).</summary>
        static Renderer Ekran(string ad, Transform e, float x, float y, float z, Vector3 yon, float w, float h, RenderTexture rt, List<ScreenEntry> liste)
        {
            var go = new GameObject("Ekran");
            go.transform.SetParent(e, false);
            go.transform.SetPositionAndRotation(V(x, y, z), Quaternion.LookRotation(-yon));
            go.transform.localScale = new Vector3(w, h, 1);
            var mat = AssetUtils.EkranMat(ad, rt);
            // Ekran yüzeyi monitörün/duvarın önünde: derinlikte bir tık öne alınır ki PSX titremesinde altındakiyle çakışmasın
            mat.SetFloat("_OfsF", -1); mat.SetFloat("_OfsU", -4);
            EditorUtility.SetDirty(mat);
            var r = Gorunum(go, dortgen, mat);
            liste.Add(new ScreenEntry { ad = ad, renderer = r });
            return r;
        }

        static void Cam(Transform e, float x, float y, float z, float uz, float yuk)
        {
            var go = new GameObject("Cam");
            go.transform.SetParent(e, false);
            go.transform.SetPositionAndRotation(V(x, y, z), Quaternion.LookRotation(Vector3.right));
            go.transform.localScale = new Vector3(uz, yuk, 1);
            Gorunum(go, dortgen, AssetUtils.CamMat());
        }

        static PsxLight Isik(string ad, Transform e, Vector3 konum, Color renk, float guc, float menzil, bool sadeceOyunda)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(e, false);
            go.transform.position = konum;
            var l = go.AddComponent<PsxLight>();
            l.renk = renk; l.guc = guc; l.menzil = menzil; l.sadeceOyunda = sadeceOyunda;
            return l;
        }

        static Camera Kamera(string ad, Transform e, int derinlik, int maske, CameraClearFlags temizle, float yakin)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(e, false);
            var c = go.AddComponent<Camera>();
            c.depth = derinlik; c.cullingMask = maske; c.clearFlags = temizle;
            c.backgroundColor = new Color(0.01f, 0.01f, 0.015f);
            c.fieldOfView = 72; c.nearClipPlane = yakin; c.farClipPlane = 40;
            c.allowHDR = false; c.allowMSAA = false;
            return c;
        }

        // ---------- Eşya prefabları ----------
        static Item Prefab(string ad, string tip, Color? renk = null)
        {
            string yol = $"{AssetUtils.PREFAB}/{AssetNames.Get(ad)}.prefab";
            var mevcut = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (mevcut != null) return mevcut.GetComponent<Item>();
            var t = ItemTypes.T[tip];
            var mesh = AssetUtils.MeshKaydet("Esya_" + ad, () => Object.Instantiate(ItemTypes.MeshAl(tip, renk)));
            var go = new GameObject(ad);
            Gorunum(go, mesh, Beyaz);
            go.AddComponent<BoxCollider>().size = t.yari * 2;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = t.kutle;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Item>().tip = tip;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, yol);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Item>();
        }

        static Item Yerlestir(Item prefab, Transform e, float x, float y, float z, Quaternion donus)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, e);
            go.transform.SetPositionAndRotation(V(x, y, z), donus);
            return go.GetComponent<Item>();
        }

        // ================================================================
        /// <summary>Ortak varlıkları hazırlar, boş sahneyi açar, kök nesneye Oyun ve PsxOrtam ekler.</summary>
        static Game SahneAc(out UnityEngine.SceneManagement.Scene sahne)
        {
            AssetUtils.Sifirla();
            foreach (var k in new[] { AssetUtils.MATERYAL, AssetUtils.MESH, AssetUtils.DOKU, AssetUtils.SES, AssetUtils.PREFAB, AssetUtils.SAHNE }) AssetUtils.Klasor(k);
            kup = AssetUtils.MeshKaydet("Kup", () => { var g = new Geo(); g.Kutu(Vector3.zero, Vector3.one, Color.white, 0, 0); return g.MeshYap("Kup"); });
            dortgen = AssetUtils.MeshKaydet("Dortgen", () =>
            {
                var g = new Geo();
                g.Yuz(new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0), Vector3.back, Color.white, 0);
                return g.MeshYap("Dortgen");
            });
            sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kok = new GameObject("BorsaciPanigi");
            kok.AddComponent<PsxEnvironment>();
            return kok.AddComponent<Game>();
        }

        public static void Kur(string sahneYolu)
        {
            var oyun = SahneAc(out var sahne);
            var ortam = oyun.GetComponent<PsxEnvironment>();
            var ekranlar = new List<ScreenEntry>();
            var K = oyun.transform;

            // ================= Bina =================
            var bina = Grup("Bina", K, Vector3.zero);
            var zeminOfis = new GameObject("Zemin_Ofis"); zeminOfis.transform.SetParent(bina, false);
            Gorunum(zeminOfis, AssetUtils.MeshKaydet("Zemin_Ofis", () =>
            {
                var g = new Geo();
                for (int x = -7; x < 7; x++) for (int z = -5; z < 5; z++)
                    g.Kutu(V(x + 0.5f, -0.05f, z + 0.5f), new Vector3(1, 0.1f, 1), ((x + z) & 1) != 0 ? C(0.28f, 0.31f, 0.27f) : C(0.25f, 0.28f, 0.24f), 0, 0.03f);
                return g.MeshYap("Zemin_Ofis");
            }), Beyaz);
            var zeminSunucu = new GameObject("Zemin_Sunucu"); zeminSunucu.transform.SetParent(bina, false);
            Gorunum(zeminSunucu, AssetUtils.MeshKaydet("Zemin_Sunucu", () =>
            {
                var g = new Geo();
                for (int x = 7; x < 11; x++) for (int z = -5; z < 5; z++)
                    g.Kutu(V(x + 0.5f, -0.05f, z + 0.5f), new Vector3(1, 0.1f, 1), ((x + z) & 1) != 0 ? C(0.5f, 0.52f, 0.55f) : C(0.44f, 0.46f, 0.49f), 0, 0.02f);
                return g.MeshYap("Zemin_Sunucu");
            }), Beyaz);
            foreach (var z in new[] { zeminOfis, zeminSunucu }) GameObjectUtility.SetStaticEditorFlags(z, StaticEditorFlags.BatchingStatic);
            Carp("ZeminCarpisma", bina, -8, -1, -6, 12, 0, 6);

            var tavanGo = KupM("Tavan", bina, 2, 3.05f, 0, 18.4f, 0.1f, 10.4f, Tavan);
            var izgara = new GameObject("TavanIzgarasi"); izgara.transform.SetParent(bina, false);
            Gorunum(izgara, AssetUtils.MeshKaydet("TavanIzgarasi", () =>
            {
                var g = new Geo();
                for (float x = -6; x <= 10; x += 1.2f) g.Kutu(V(x, 2.995f, 0), new Vector3(0.04f, 0.02f, 10), C(0.5f, 0.5f, 0.46f), 0, 0);
                for (float z = -4.4f; z <= 4.4f; z += 1.2f) g.Kutu(V(2, 2.995f, z), new Vector3(18, 0.02f, 0.04f), C(0.5f, 0.5f, 0.46f), 0, 0);
                return g.MeshYap("TavanIzgarasi");
            }), Beyaz);
            GameObjectUtility.SetStaticEditorFlags(izgara, StaticEditorFlags.BatchingStatic);
            Carp("TavanCarpisma", bina, -8, 3, -6, 12, 4, 6);

            var duvarlar = Grup("Duvarlar", bina, Vector3.zero);
            Kutu("KuzeyDuvar", duvarlar, 2, -0.05f, -5.1f, 18.4f, 3.1f, 0.2f, Duvar, true); // zemine ve tavana gömülü: birleşimde çatlak olmasın
            Kutu("GuneyDuvar_Sol", duvarlar, -5.9f, -0.05f, 5.1f, 2.6f, 3.1f, 0.2f, Duvar, true);
            Kutu("GuneyDuvar_Sag", duvarlar, 3.9f, -0.05f, 5.1f, 14.6f, 3.1f, 0.2f, Duvar, true);
            Kutu("KapiUstu", duvarlar, -4.0f, 2.2f, 5.1f, 1.2f, 0.85f, 0.2f, Duvar);
            Kutu("BatiDuvar", duvarlar, -7.1f, -0.05f, 0, 0.2f, 3.1f, 10.6f, Duvar, true);
            Kutu("DoguDuvar", duvarlar, 11.1f, -0.05f, 0, 0.2f, 3.1f, 10.6f, M("DuvarSunucu", 0.55f, 0.57f, 0.6f), true);
            var sp = Grup("Supurgelikler", bina, Vector3.zero);
            Kutu("Kuzey", sp, 0, 0, -4.98f, 14, 0.12f, 0.04f, Supurgelik); Kutu("Bati", sp, -6.98f, 0, 0, 0.04f, 0.12f, 10, Supurgelik);
            Kutu("Guney_Sag", sp, 1.8f, 0, 4.98f, 10.4f, 0.12f, 0.04f, Supurgelik); Kutu("Guney_Sol", sp, -5.85f, 0, 4.98f, 2.3f, 0.12f, 0.04f, Supurgelik);

            // Cam bölme (ofis | sunucu odası), kapı boşluğu z ∈ [-0.6, 0.6]
            var bolme = Grup("CamBolme", bina, V(7, 0, 0));
            var bolmeTaban = M("BolmeTaban", 0.5f, 0.52f, 0.55f);
            foreach (var (z1, z2) in new[] { (-5f, -0.6f), (0.6f, 5f) })
            {
                float zc = (z1 + z2) / 2, uz = z2 - z1;
                Kutu("Taban", bolme, 7, 0, zc, 0.14f, 0.9f, uz, bolmeTaban);
                Carp("CamCarpisma", bolme, 6.93f, 0, z1, 7.07f, 3, z2);
                Cam(bolme, 7, 1.9f, zc, uz, 2.0f);
            }
            foreach (float z in new[] { -5f, -2.8f, -0.6f, 0.6f, 2.8f, 5f }) Kutu("Dikme", bolme, 7, 0, z, 0.1f, 3, 0.08f, Metal);
            Kutu("UstKiris", bolme, 7, 2.9f, 0, 0.12f, 0.1f, 10, Metal);
            Kutu("KapiUstu", bolme, 7, 2.2f, 0, 0.12f, 0.7f, 1.2f, bolmeTaban);

            // ================= Ofis =================
            var ofis = Grup("Ofis", K, Vector3.zero);

            // Müfettiş kapısı (buzlu camlı, kapalı)
            var kapi = Grup("MufettisKapisi", ofis, V(-4.0f, 0, 5.0f));
            var pervaz = M("KapiPervazi", 0.3f, 0.2f, 0.12f);
            Kutu("Kanat", kapi, -4.0f, 0, 5.03f, 1.2f, 2.2f, 0.08f, Ahsap, true);
            Kutu("Pervaz_Sol", kapi, -4.62f, 0, 4.98f, 0.08f, 2.24f, 0.12f, pervaz); Kutu("Pervaz_Sag", kapi, -3.38f, 0, 4.98f, 0.08f, 2.24f, 0.12f, pervaz);
            Kutu("Pervaz_Ust", kapi, -4.0f, 2.2f, 4.98f, 1.32f, 0.08f, 0.12f, pervaz);
            Kutu("Kol", kapi, -3.6f, 1.0f, 4.95f, 0.06f, 0.06f, 0.1f, M("KapiKolu", 0.75f, 0.66f, 0.3f));
            Kutu("AcilCikis", kapi, -4.0f, 2.42f, 4.96f, 0.5f, 0.16f, 0.06f, M("AcilCikis", 0.15f, 0.8f, 0.35f, 1));
            Ekran("kapi", kapi, -4.0f, 1.5f, 4.97f, Vector3.forward, 0.9f, 1.1f, AssetUtils.RT("kapi", 128, 256), ekranlar);

            // Dev borsa ekranı
            var borsa = Grup("BorsaEkrani", ofis, V(0, 0, -4.95f));
            Kutu("Cerceve", borsa, 0, 0.55f, -4.95f, 5.5f, 2.4f, 0.1f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            Ekran("borsa", borsa, 0, 1.75f, -4.88f, Vector3.back, 5.2f, 2.2f, AssetUtils.RT("borsa", 512, 256), ekranlar);
            Kutu("Hoparlor", borsa, 0, 0.3f, -4.85f, 0.3f, 0.25f, 0.2f, Koyu);

            // Masalar, sandalyeler, bilgisayarlar, telefon
            var klavyeler = new List<Transform>();
            Transform ahize = null;
            var masalar = Grup("Masalar", ofis, Vector3.zero);
            var masaPaneli = M("MasaPaneli", 0.45f, 0.36f, 0.25f);
            var kagit = M("Kagit", 0.9f, 0.9f, 0.86f);
            for (int i = 0; i < UILayout.MASALAR.Length; i++)
            {
                float cx = UILayout.MASALAR[i].x, cz = UILayout.MASALAR[i].y;
                var masa = Grup("Masa_" + (i + 1), masalar, V(cx, 0, cz));
                Kutu("Tabla", masa, cx, 0.71f, cz, 1.6f, 0.05f, 0.8f, MasaM);
                int a = 0;
                foreach (var (dx, dz) in new[] { (-0.74f, -0.34f), (0.74f, -0.34f), (-0.74f, 0.34f), (0.74f, 0.34f) })
                    Kutu("Ayak_" + (++a), masa, cx + dx, 0, cz + dz, 0.05f, 0.71f, 0.05f, Metal);
                Kutu("OnPanel", masa, cx, 0.2f, cz - 0.37f, 1.5f, 0.5f, 0.03f, masaPaneli);
                Carp("MasaCarpisma", masa, cx - 0.8f, 0, cz - 0.4f, cx + 0.8f, 0.76f, cz + 0.4f);
                var sandalye = Grup("Sandalye", masa, V(cx, 0, cz + 0.78f));
                Kutu("Oturak", sandalye, cx, 0.42f, cz + 0.78f, 0.5f, 0.08f, 0.48f, SandalyeM);
                Kutu("Sirtlik", sandalye, cx, 0.5f, cz + 1.02f, 0.5f, 0.6f, 0.06f, SandalyeM);
                Kutu("Govde", sandalye, cx, 0.05f, cz + 0.78f, 0.06f, 0.37f, 0.06f, Metal);
                Kutu("Taban_1", sandalye, cx, 0, cz + 0.78f, 0.5f, 0.05f, 0.05f, Metal); Kutu("Taban_2", sandalye, cx, 0, cz + 0.78f, 0.05f, 0.045f, 0.5f, Metal);
                Carp("SandalyeCarpisma", sandalye, cx - 0.27f, 0, cz + 0.52f, cx + 0.27f, 1.1f, cz + 1.06f);
                Kutu("KagitYigini", masa, cx + 0.55f, 0.76f, cz + 0.05f, 0.22f, 0.04f + (float)rnd.NextDouble() * 0.06f, 0.3f, kagit);
                if (System.Array.IndexOf(UILayout.BILGISAYAR_MASALARI, i) >= 0)
                {
                    var pc = Grup("Bilgisayar", masa, V(cx, 0.76f, cz - 0.15f));
                    Kutu("Monitor", pc, cx, 0.76f, cz - 0.15f, 0.44f, 0.4f, 0.4f, Bej);
                    Kutu("MonitorArkasi", pc, cx, 0.8f, cz - 0.37f, 0.32f, 0.32f, 0.12f, Bej2);
                    Kutu("MonitorAyagi", pc, cx, 0.76f, cz - 0.15f, 0.3f, 0.02f, 0.3f, Bej2);
                    Kutu("Kasa", pc, cx - 0.55f, 0.76f, cz - 0.1f, 0.18f, 0.38f, 0.4f, Bej2);
                    Ekran("pc" + i, pc, cx, 0.965f, cz + 0.065f, Vector3.back, 0.34f, 0.27f, AssetUtils.RT("pc" + i, 128, 128), ekranlar);
                    klavyeler.Add(KupM("Klavye", pc, cx, 0.755f, cz + 0.2f, 0.44f, 0.03f, 0.15f, M("Klavye", 0.72f, 0.68f, 0.57f), false, false).transform);
                    Etkilesim(InteractableType.Bilgisayar, i, pc, cx - 0.32f, 0.72f, cz - 0.4f, cx + 0.32f, 1.2f, cz + 0.32f);
                }
                if (i == UILayout.TELEFON_MASASI)
                {
                    var tel = Grup("KirmiziTelefon", masa, V(cx - 0.1f, 0.76f, cz + 0.05f));
                    Kutu("Govde", tel, cx - 0.1f, 0.76f, cz + 0.05f, 0.26f, 0.07f, 0.2f, Kirmizi);
                    Kutu("Tuslar", tel, cx - 0.1f, 0.83f, cz + 0.02f, 0.1f, 0.01f, 0.1f, M("TelefonTuslari", 0.9f, 0.85f, 0.8f));
                    ahize = KupM("Ahize", tel, cx - 0.1f, 0.83f, cz - 0.02f, 0.26f, 0.05f, 0.07f, M("Ahize", 0.82f, 0.12f, 0.09f), false, false).transform;
                    Etkilesim(InteractableType.Telefon, -1, tel, cx - 0.3f, 0.72f, cz - 0.15f, cx + 0.1f, 1.0f, cz + 0.25f);
                }
            }

            // Ana terminal (Hisse Geri Alım)
            float ex = UILayout.TERMINAL.x, ez = UILayout.TERMINAL.y;
            var terminal = Grup("Terminal", ofis, V(ex, 0, ez));
            Kutu("Govde", terminal, ex, 0, ez, 0.9f, 1.0f, 0.5f, M("TerminalGovde", 0.2f, 0.22f, 0.24f), true);
            Kutu("Monitor", terminal, ex, 1.0f, ez - 0.05f, 0.52f, 0.42f, 0.36f, M("TerminalMonitor", 0.26f, 0.28f, 0.3f));
            Kutu("GeriAlimDugmesi", terminal, ex, 0.82f, ez + 0.255f, 0.16f, 0.08f, 0.04f, M("GeriAlimDugmesi", 0.9f, 0.1f, 0.08f, 0.6f));
            Kutu("Raf", terminal, ex, 1.0f, ez + 0.2f, 0.6f, 0.03f, 0.18f, M("TerminalRafi", 0.3f, 0.32f, 0.34f));
            Ekran("terminal", terminal, ex, 1.22f, ez + 0.145f, Vector3.back, 0.42f, 0.31f, AssetUtils.RT("terminal", 128, 128), ekranlar);
            Etkilesim(InteractableType.Terminal, -1, terminal, ex - 0.45f, 0, ez - 0.3f, ex + 0.45f, 1.45f, ez + 0.3f);

            // Kâğıt öğütücü
            float ox = UILayout.OGUTUCU.x, oz = UILayout.OGUTUCU.y;
            var ogutucu = Grup("Ogutucu", ofis, V(ox, 0, oz));
            Kutu("Govde", ogutucu, ox, 0, oz, 0.62f, 0.8f, 0.46f, M("OgutucuGovde", 0.2f, 0.21f, 0.23f));
            Carp("OgutucuCarpisma", ogutucu, ox - 0.33f, 0, oz - 0.25f, ox + 0.33f, 0.92f, oz + 0.25f);
            Kutu("Kafa", ogutucu, ox, 0.8f, oz, 0.66f, 0.12f, 0.5f, M("OgutucuKafa", 0.32f, 0.33f, 0.35f));
            Kutu("Yarik", ogutucu, ox, 0.92f, oz, 0.5f, 0.012f, 0.06f, M("Siyah", 0.02f, 0.02f, 0.02f));
            Kutu("UyariBandi", ogutucu, ox, 0.55f, oz + 0.235f, 0.4f, 0.12f, 0.02f, M("UyariBandi", 0.85f, 0.65f, 0.1f));
            var ogutucuLedi = KupM("Led", ogutucu, ox + 0.2f, 0.88f, oz + 0.252f, 0.05f, 0.05f, 0.01f, M("OgutucuLedi", 0.2f, 1, 0.3f, 1), false, false).GetComponent<Renderer>();
            var agiz = Carp("Agiz_Tetikleyici", ogutucu, ox - 0.33f, 0.9f, oz - 0.25f, ox + 0.33f, 1.25f, oz + 0.25f);
            agiz.layer = 2;
            agiz.GetComponent<BoxCollider>().isTrigger = true;
            agiz.AddComponent<ShredderMouth>();
            Etkilesim(InteractableType.Ogutucu, -1, ogutucu, ox - 0.35f, 0, oz - 0.27f, ox + 0.35f, 1.0f, oz + 0.27f);

            var faks = Grup("Faks", ofis, V(5.3f, 0, -4.6f));
            Kutu("Dolap", faks, 5.3f, 0, -4.6f, 0.6f, 0.75f, 0.5f, Bej2, true);
            Kutu("Makine", faks, 5.3f, 0.75f, -4.62f, 0.46f, 0.15f, 0.36f, Bej);
            Kutu("Kagit", faks, 5.3f, 0.9f, -4.7f, 0.3f, 0.12f, 0.04f, M("FaksKagidi", 0.95f, 0.95f, 0.9f));

            float dx_ = UILayout.DOLAP.x, dz_ = UILayout.DOLAP.y;
            var dolap = Grup("DosyaDolabi", ofis, V(dx_, 0, dz_));
            Kutu("Govde", dolap, dx_, 0, dz_, 0.55f, 1.0f, 0.6f, M("DosyaDolabi", 0.48f, 0.5f, 0.46f), true);
            foreach (float y in new[] { 0.15f, 0.45f, 0.75f }) Kutu("Cekmece", dolap, dx_ - 0.28f, y, dz_, 0.02f, 0.2f, 0.5f, M("Cekmece", 0.4f, 0.42f, 0.38f));

            var tvp = UILayout.TV;
            var tv = Grup("Televizyon", ofis, V(tvp.x, tvp.y, tvp.z));
            Kutu("Govde", tv, -6.85f, tvp.y - 0.32f, tvp.z, 0.45f, 0.62f, 0.72f, M("TvGovde", 0.12f, 0.12f, 0.13f));
            Kutu("Aski", tv, -6.98f, tvp.y - 0.4f, tvp.z, 0.1f, 0.1f, 0.2f, Metal);
            Ekran("tv", tv, tvp.x + 0.015f, tvp.y, tvp.z, Vector3.right, 0.56f, 0.42f, AssetUtils.RT("tv", 128, 128), ekranlar);

            var poster = Grup("Poster", ofis, V(-6.985f, 1.65f, 1.6f));
            Ekran("poster", poster, -6.98f, 1.65f, 1.6f, Vector3.right, 0.85f, 1.15f, AssetUtils.RT("poster", 128, 256), ekranlar);

            var bitki = Grup("Bitki", ofis, V(-6.4f, 0, 4.4f));
            Kutu("Saksi", bitki, -6.4f, 0, 4.4f, 0.45f, 0.45f, 0.45f, M("Saksi", 0.5f, 0.3f, 0.2f), true);
            for (int i = 0; i < 6; i++)
                KupM("Yaprak_" + (i + 1), bitki, -6.4f + (float)rnd.NextDouble() * 0.4f - 0.2f, 0.7f + i * 0.12f, 4.4f + (float)rnd.NextDouble() * 0.4f - 0.2f,
                    0.35f, 0.18f, 0.35f, M("Yaprak_" + (i + 1), 0.2f, 0.42f + i * 0.03f, 0.18f));
            Kutu("CopKovasi", ofis, 5.75f, 0, -4.55f, 0.3f, 0.4f, 0.3f, M("CopKovasi", 0.25f, 0.27f, 0.3f), true);

            // ================= Şirket mekanları (aynı iskelet, farklı dekor) =================
            oyun.mekanlar = MekanlariKur(K, oyun, poster.gameObject, bitki.gameObject, izgara);
            oyun.boyaDuvar = duvarlar.GetComponentsInChildren<Renderer>().Where(r => r.name != "DoguDuvar").ToArray();
            oyun.boyaZemin = new[] { zeminOfis.GetComponent<Renderer>() };
            oyun.boyaTavan = new[] { tavanGo.GetComponent<Renderer>() };

            // ================= Sunucu odası =================
            var sunucu = Grup("SunucuOdasi", K, V(9, 0, 0));
            float sx = UILayout.SEBIL.x, sz = UILayout.SEBIL.y;
            var sebil = Grup("Sebil", sunucu, V(sx, 0, sz));
            Kutu("Govde", sebil, sx, 0, sz, 0.42f, 1.0f, 0.42f, M("Sebil", 0.88f, 0.88f, 0.85f), true);
            Kutu("Musluk_Soguk", sebil, sx, 0.62f, sz + 0.22f, 0.06f, 0.05f, 0.05f, M("MuslukSoguk", 0.2f, 0.35f, 0.9f));
            Kutu("Musluk_Sicak", sebil, sx + 0.1f, 0.62f, sz + 0.22f, 0.06f, 0.05f, 0.05f, M("MuslukSicak", 0.85f, 0.2f, 0.15f));
            var sebilUstu = Grup("SebilUstu", sebil, V(sx, 1.0f, sz));
            Etkilesim(InteractableType.Sebil, -1, sebil, sx - 0.25f, 0, sz - 0.25f, sx + 0.25f, 1.0f, sz + 0.25f);

            var raflar = new List<Transform>();
            var ledler = new List<Renderer>();
            var ledMat = M("Led", 0.2f, 1, 0.3f, 1);
            for (int i = 0; i < UILayout.RAFLAR.Length; i++)
            {
                float zc = UILayout.RAFLAR[i];
                var raf = Grup("SunucuKabini_" + (i + 1), sunucu, V(10.4f, 0, zc));
                raflar.Add(raf);
                Kutu("Govde", raf, 10.4f, 0, zc, 1.0f, 2.05f, 0.7f, M("SunucuKabini", 0.1f, 0.11f, 0.13f), true).AddComponent<ShelfMarker>().no = i;
                int p = 0;
                for (float y = 0.25f; y < 2.0f; y += 0.22f) Kutu("Panel_" + (++p), raf, 9.895f, y, zc, 0.01f, 0.12f, 0.6f, M("SunucuPaneli", 0.17f, 0.18f, 0.21f));
                var ledGrup = Grup("Ledler", raf, V(9.885f, 0, zc));
                for (int k = 0; k < 8; k++)
                {
                    float y = 0.32f + k * 0.22f;
                    ledler.Add(KupM($"Led_{k + 1}a", ledGrup, 9.885f, y, zc + 0.2f, 0.012f, 0.025f, 0.04f, ledMat, false, false).GetComponent<Renderer>());
                    ledler.Add(KupM($"Led_{k + 1}b", ledGrup, 9.885f, y, zc + 0.12f, 0.012f, 0.025f, 0.04f, ledMat, false, false).GetComponent<Renderer>());
                }
                Etkilesim(InteractableType.Sunucu, i, raf, 9.88f, 0, zc - 0.36f, 10.9f, 2.05f, zc + 0.36f);
            }
            Kutu("KabloKanali", sunucu, 10.4f, 2.05f, -1.8f, 0.4f, 0.08f, 4.4f, Metal);
            Kutu("UPS", sunucu, 9.0f, 0, 3.8f, 0.8f, 0.5f, 0.6f, M("UPS", 0.2f, 0.2f, 0.22f), true);
            var st = UILayout.SARTEL;
            var sigorta = Grup("SigortaKutusu", sunucu, V(st.x, st.y, st.z));
            Kutu("Kutu", sigorta, st.x, st.y - 0.35f, st.z - 0.02f, 0.5f, 0.7f, 0.12f, M("SigortaKutusu", 0.55f, 0.58f, 0.55f));
            Kutu("Etiket", sigorta, st.x, st.y + 0.42f, st.z, 0.4f, 0.08f, 0.04f, M("SigortaEtiketi", 0.9f, 0.75f, 0.1f));
            var kol = KupM("SartelKolu", sigorta, st.x, st.y + 0.08f, st.z + 0.06f, 0.06f, 0.16f, 0.06f, M("SartelKolu", 0.2f, 0.2f, 0.2f), false, false).GetComponent<Renderer>();
            Etkilesim(InteractableType.Sartel, -1, sigorta, st.x - 0.3f, st.y - 0.4f, st.z - 0.2f, st.x + 0.3f, st.y + 0.4f, st.z + 0.1f);

            // ================= Lambalar ve PSX ışıkları =================
            var lambalar = Grup("TavanLambalari", K, Vector3.zero);
            var lambaMat = M("Lamba", 1, 0.97f, 0.85f, 1);
            var lambaR = UILayout.TAVAN_ISIKLARI.Select((p, i) =>
                KupM("Lamba_" + (i + 1), lambalar, p.x, 2.97f, p.y, 1.2f, 0.04f, 0.55f, lambaMat, false, false).GetComponent<Renderer>()).ToArray();
            var alarmLambasi = KupM("AlarmLambasi", lambalar, 0, 2.88f, 0.5f, 0.18f, 0.16f, 0.18f, M("AlarmLambasi", 0.4f, 0.08f, 0.06f), false, false).GetComponent<Renderer>();

            var isiklar = Grup("Isiklar", K, Vector3.zero);
            var tavanIsiklari = UILayout.TAVAN_ISIKLARI.Select((p, i) =>
                Isik("TavanIsigi_" + (i + 1), isiklar, V(p.x, 2.6f, p.y), i == 4 ? new Color(0.55f, 0.7f, 0.95f) : new Color(0.95f, 0.88f, 0.62f), 0.95f, 7.5f, false)).ToArray();
            var alarmIsigi = Isik("AlarmIsigi", isiklar, V(0, 2.2f, 0.5f), new Color(1.6f, 0.08f, 0.04f), 1, 8, true);
            var flasIsigi = Isik("KivilcimFlasi", isiklar, V(9.6f, 1.5f, -1.8f), new Color(0.6f, 0.75f, 1.0f), 1, 6, true);
            var tvIsigi = Isik("TvParlamasi", isiklar, V(-6.2f, 2.0f, -2.0f), new Color(0.2f, 0.3f, 0.7f), 1, 4, true);
            ortam.isiklar = tavanIsiklari.Concat(new[] { alarmIsigi, flasIsigi, tvIsigi }).ToArray();

            // ================= Eşyalar =================
            var kutuP = Prefab("GizliDosya", "kutu");
            var damacanaP = Prefab("Damacana", "damacana");
            var anahtarP = Prefab("IngilizAnahtari", "anahtar");
            var kupaP = new[]
            {
                Prefab("Kupa_Beyaz", "kupa", new Color(0.92f, 0.9f, 0.86f)), Prefab("Kupa_Kirmizi", "kupa", new Color(0.8f, 0.2f, 0.15f)),
                Prefab("Kupa_Mavi", "kupa", new Color(0.2f, 0.35f, 0.7f)), Prefab("Kupa_Sari", "kupa", new Color(0.95f, 0.8f, 0.2f)),
            };
            var esyaKoku = Grup("Esyalar", K, Vector3.zero);
            foreach (int i in new[] { 0, 2, 3 })
                Yerlestir(kutuP, esyaKoku, UILayout.DOSYA_NOKTALARI[i].x, 0.16f, UILayout.DOSYA_NOKTALARI[i].y, Quaternion.Euler(0, (float)rnd.NextDouble() * 360, 0));
            Yerlestir(damacanaP, esyaKoku, sx, 1.27f, sz, Quaternion.identity);
            Yerlestir(anahtarP, esyaKoku, dx_, 1.04f, dz_, Quaternion.Euler(0, -0.3f * Mathf.Rad2Deg, 0));
            for (int i = 0; i < UILayout.MASALAR.Length; i++)
                Yerlestir(kupaP[i], esyaKoku, UILayout.MASALAR[i].x + 0.35f, 0.82f, UILayout.MASALAR[i].y + 0.12f, Quaternion.Euler(0, (float)rnd.NextDouble() * 360, 0));
            var noktalar = Grup("DosyaNoktalari", K, Vector3.zero);
            var dosyaNoktalari = UILayout.DOSYA_NOKTALARI.Select((p, i) => Grup("Nokta_" + (i + 1), noktalar, V(p.x, 0, p.y))).ToArray();

            // ================= Bağlantılar (bu sahneye özgü) =================
            oyun.esyaKoku = esyaKoku;
            oyun.kutuPrefab = kutuP;
            oyun.damacanaPrefab = damacanaP;
            oyun.dosyaNoktalari = dosyaNoktalari;
            oyun.sebilUstu = sebilUstu;
            oyun.ogutucu = ogutucu;
            oyun.raflar = raflar.ToArray();
            oyun.tavanIsiklari = tavanIsiklari;
            oyun.alarmIsigi = alarmIsigi; oyun.flasIsigi = flasIsigi; oyun.tvIsigi = tvIsigi;
            oyun.tavanLambalari = lambaR;
            oyun.alarmLambasi = alarmLambasi;
            oyun.klavyeler = klavyeler.ToArray();
            oyun.ahize = ahize;
            oyun.ogutucuLedi = ogutucuLedi;
            oyun.sunucuLedleri = ledler.ToArray();
            oyun.sartelKolu = kol;
            oyun.ekranlar = ekranlar.ToArray();
            MufettisKurOfis(K, oyun);
            // Cuma 17:57 planındaki ortak eşyaların modelleri: masa, bilgisayar, telefon, öğütücü, sebil... (SceneBuilder.OldOffice.cs)
            EskiOfisiGuncelle(K, oyun);
            OrtakBitir(sahne, sahneYolu, K, oyun, V(UILayout.BASLANGIC.x, 0, UILayout.BASLANGIC.y), Quaternion.Euler(0, 0.15f * Mathf.Rad2Deg * -1, 0));
        }

        /// <summary>Her sahnede aynı olan kısım: başlangıç noktası, oyuncu, kameralar, ekran tuvalleri, arayüz, sesler; sonra kaydeder.</summary>
        static void OrtakBitir(UnityEngine.SceneManagement.Scene sahne, string sahneYolu, Transform K, Game oyun, Vector3 baslangicKonum, Quaternion baslangicYon)
        {
            var baslangic = Grup("Baslangic", K, baslangicKonum);
            baslangic.rotation = baslangicYon;
            var oyuncuGo = new GameObject("Oyuncu") { layer = 2 };
            oyuncuGo.transform.SetParent(K, false);
            oyuncuGo.transform.position = baslangic.position + Vector3.up * 0.02f;
            var cc = oyuncuGo.AddComponent<CharacterController>();
            cc.radius = 0.28f; cc.height = 1.7f; cc.center = new Vector3(0, 0.86f, 0);
            cc.stepOffset = 0.05f; cc.skinWidth = 0.02f; cc.slopeLimit = 45;
            var kameralar = Grup("Kameralar", K, Vector3.zero);
            var ana = Kamera("AnaKamera", kameralar, 0, ~((1 << 5) | (1 << 8)), CameraClearFlags.SolidColor, 0.05f);
            ana.transform.SetPositionAndRotation(baslangic.position + Vector3.up * 1.6f, baslangic.rotation);
            ana.gameObject.AddComponent<AudioListener>();
            // Eldeki eşya ayrı kamerada, derinlik temizlenerek çizilir (duvara gömülmesin)
            var tut = Kamera("TutKamera", kameralar, 1, 1 << 8, CameraClearFlags.Depth, 0.01f);
            tut.transform.SetPositionAndRotation(ana.transform.position, ana.transform.rotation);
            // Ekrana boş kamera; oyun görüntüsü arayüzdeki RawImage ile pikselli büyütülür
            var ek = Kamera("EkranKamerasi", kameralar, 10, 0, CameraClearFlags.SolidColor, 0.3f);
            ek.backgroundColor = Color.black;

            // ================= Ekran dokuları, arayüz, sesler =================
            var tuvalKok = new GameObject("EkranTuvalleri").transform;
            oyun.ekranBaglanti = ScreenDisplays.Insa(tuvalKok, AssetUtils.Png, AssetUtils.RT);
            // Arayüz sahneye kurulmaz: oyun başlarken Resources/GameUI.prefab yüklenir (Borsacı Paniği → Arayüzü Kur)
            oyun.sesKlipleri = SesKlipleri();

            oyun.oyuncu = cc;
            oyun.baslangicNoktasi = baslangic;
            oyun.anaKamera = ana;
            oyun.tutKamera = tut;
            oyun.ortam = oyun.GetComponent<PsxEnvironment>();
            oyun.psxMateryal = Beyaz;
            oyun.kupMesh = kup;

            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne, sahneYolu);
            AssetDatabase.SaveAssets();
        }
    }
}
