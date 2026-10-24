using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorAraclari
{
    /// <summary>
    /// "Cuma 17:57" planı (ekibin blockout'u, murkyss/Borsaci_Panigi): 13×9 m, beş bölüm.
    ///   Batı  x 0..3.5   : CEO odası (z 4.5..9, cam duvar) / çay ocağı (z 0..4.5)
    ///   Orta  x 3.5..9.5 : açık ofis, 5 masa, kuzeyde borsa ekranı, güneyde müfettiş kapısı
    ///   Doğu  x 9.5..13  : sunucu odası (z 4.5..9, cam duvar) / arşiv (z 0..4.5)
    /// Plan koordinatları doğrudan Unity koordinatıdır (z kuzey). Kesintron ve Firar bu planda geçer.
    /// </summary>
    public static partial class SahneInsaci
    {
        const float AH = 2.7f;   // tavan
        const float ADH = 2.2f;  // kapı yüksekliği
        const float ADW = 1.1f;  // iç kapı genişliği

        // ---- Plan koordinatıyla yardımcılar (eski yardımcılar HTML koordinatı alır: z işareti ters) ----
        static GameObject AK(string ad, Transform e, float x, float y0, float z, float sx, float sy, float sz, Material m, bool carp = false, bool statik = true)
            => Kutu(ad, e, x, y0, -z, sx, sy, sz, m, carp, statik);
        static GameObject AKM(string ad, Transform e, float x, float y, float z, float sx, float sy, float sz, Material m, bool carp = false, bool statik = true)
            => KupM(ad, e, x, y, -z, sx, sy, sz, m, carp, statik);
        static GameObject AC(string ad, Transform e, float x1, float y1, float z1, float x2, float y2, float z2) => Carp(ad, e, x1, y1, -z1, x2, y2, -z2);
        static SabitHedef AE(SabitTur tur, int no, Transform e, float x1, float y1, float z1, float x2, float y2, float z2) => Etkilesim(tur, no, e, x1, y1, -z1, x2, y2, -z2);
        static Transform AG(string ad, Transform e, float x, float y, float z) => Grup(ad, e, new Vector3(x, y, z));
        static Renderer AEkran(string ad, Transform e, float x, float y, float z, Vector3 yon, float w, float h, RenderTexture rt, List<EkranKaydi> l) => Ekran(ad, e, x, y, -z, yon, w, h, rt, l);

        /// <summary>x sabit, z boyunca duvar; kapılar (merkez z, genişlik), üstlerinde lento.</summary>
        /// <remarks>Duvarlar zemine ve tavana 5 cm gömülür; uzat0/uzat1 uçları komşu dış duvarın içine uzatır (birleşimde çatlak olmasın).</remarks>
        static void DuvarX(string ad, Transform e, float x, float z0, float z1, float t, Material m, float uzat0, float uzat1, params (float c, float w)[] kapilar)
        {
            var g = Grup(ad, e, Vector3.zero);
            float cur = z0 - uzat0; int i = 0;
            foreach (var (c, w) in kapilar.OrderBy(k => k.c))
            {
                float a = c - w / 2, b = c + w / 2;
                if (a > cur) AK($"{ad}_{i++}", g, x, -0.05f, (cur + a) / 2, t, AH + 0.1f, a - cur, m, true);
                AK($"{ad}_Lento{i++}", g, x, ADH, c, t, AH - ADH + 0.05f, w, m);
                cur = b;
            }
            z1 += uzat1;
            if (z1 > cur) AK($"{ad}_{i}", g, x, -0.05f, (cur + z1) / 2, t, AH + 0.1f, z1 - cur, m, true);
        }

        /// <summary>z sabit, x boyunca duvar; kapılar (merkez x, genişlik).</summary>
        static void DuvarZ(string ad, Transform e, float z, float x0, float x1, float t, Material m, float uzat0, float uzat1, params (float c, float w)[] kapilar)
        {
            var g = Grup(ad, e, Vector3.zero);
            float cur = x0 - uzat0; int i = 0;
            foreach (var (c, w) in kapilar.OrderBy(k => k.c))
            {
                float a = c - w / 2, b = c + w / 2;
                if (a > cur) AK($"{ad}_{i++}", g, (cur + a) / 2, -0.05f, z, a - cur, AH + 0.1f, t, m, true);
                AK($"{ad}_Lento{i++}", g, c, ADH, z, w, AH - ADH + 0.05f, t, m);
                cur = b;
            }
            x1 += uzat1;
            if (x1 > cur) AK($"{ad}_{i}", g, (cur + x1) / 2, -0.05f, z, x1 - cur, AH + 0.1f, t, m, true);
        }

        /// <summary>x sabit cam bölme (alt panel + cam + dikmeler), ortada kapı boşluğu.</summary>
        static void CamBolmeX(string ad, Transform e, float x, float z0, float z1, float kapiZ)
        {
            var g = Grup(ad, e, Vector3.zero);
            var taban = M("BolmeTaban", 0.5f, 0.52f, 0.55f);
            foreach (var (a, b) in new[] { (z0, kapiZ - ADW / 2), (kapiZ + ADW / 2, z1) })
            {
                float zc = (a + b) / 2, uz = b - a;
                AK("Taban", g, x, -0.05f, zc, 0.12f, 0.95f, uz, taban);
                AC("CamCarpisma", g, x - 0.06f, 0, a, x + 0.06f, AH, b);
                Cam(g, x, 0.9f + (AH - 0.9f) / 2, -zc, uz, AH - 0.9f);
                AK("Dikme", g, x, -0.05f, a + 0.04f, 0.1f, AH + 0.1f, 0.08f, Metal);
                AK("Dikme", g, x, -0.05f, b - 0.04f, 0.1f, AH + 0.1f, 0.08f, Metal);
            }
            AK("Lento", g, x, ADH, kapiZ, 0.12f, AH - ADH + 0.05f, ADW, taban);
        }

        /// <summary>Kareli zemin (köşe renkli mesh, beyaz PSX malzemesi; mekan rengi çarpan olarak uygulanır).</summary>
        static Renderer AZemin(string ad, Transform e, float x0, float x1, float z0, float z1, Color a, Color b, float kare)
        {
            var go = new GameObject("Zemin_" + ad);
            go.transform.SetParent(e, false);
            var r = Gorunum(go, Varlik.MeshKaydet("Zemin_Atlas_" + ad, () =>
            {
                var g = new Geo();
                for (float x = x0; x < x1 - 0.01f; x += kare)
                    for (float z = z0; z < z1 - 0.01f; z += kare)
                    {
                        float w = Mathf.Min(kare, x1 - x), d = Mathf.Min(kare, z1 - z);
                        bool tek = (Mathf.RoundToInt(x / kare) + Mathf.RoundToInt(z / kare)) % 2 != 0;
                        g.Kutu(new Vector3(x + w / 2, -0.05f, z + d / 2), new Vector3(w, 0.1f, d), tek ? a : b, 0, 0.03f);
                    }
                return g.MeshYap("Zemin_Atlas_" + ad);
            }), Beyaz);
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return r;
        }

        /// <summary>Masa + sandalye. sandalyeGuneyde: oturan kuzeye bakar. d = masadan "uzak" yön (+1 kuzey).</summary>
        static void AMasa(Transform e, float cx, float cz, bool sandalyeGuneyde, float en = 1.4f, float derin = 0.7f)
        {
            float d = sandalyeGuneyde ? 1 : -1;
            AK("Tabla", e, cx, 0.71f, cz, en, 0.05f, derin, MasaM);
            foreach (var (dx, dz) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
                AK("Ayak", e, cx + dx * (en / 2 - 0.06f), 0, cz + dz * (derin / 2 - 0.06f), 0.05f, 0.71f, 0.05f, Metal);
            AK("OnPanel", e, cx, 0.2f, cz + d * (derin / 2 - 0.03f), en - 0.1f, 0.5f, 0.03f, M("MasaPaneli", 0.45f, 0.36f, 0.25f));
            AC("MasaCarpisma", e, cx - en / 2, 0, cz - derin / 2, cx + en / 2, 0.76f, cz + derin / 2);
            float sz = cz - d * (derin / 2 + 0.38f);
            var s = AG("Sandalye", e, cx, 0, sz);
            AK("Oturak", s, cx, 0.42f, sz, 0.5f, 0.08f, 0.48f, SandalyeM);
            AK("Sirtlik", s, cx, 0.5f, sz - d * 0.24f, 0.5f, 0.6f, 0.06f, SandalyeM);
            AK("Govde", s, cx, 0.05f, sz, 0.06f, 0.37f, 0.06f, Metal);
            AK("Taban_1", s, cx, 0, sz, 0.5f, 0.05f, 0.05f, Metal); AK("Taban_2", s, cx, 0, sz, 0.05f, 0.045f, 0.5f, Metal);
            AC("SandalyeCarpisma", s, cx - 0.27f, 0, sz - 0.27f, cx + 0.27f, 1.1f, sz + 0.27f);
        }

        /// <summary>Masadaki bilgisayar: monitör oturana bakar; sahte haber için yumruklanabilir.</summary>
        static Transform ABilgisayar(Transform e, int no, float cx, float cz, bool sandalyeGuneyde, List<EkranKaydi> ekranlar, List<Transform> klavyeler)
        {
            float d = sandalyeGuneyde ? 1 : -1;
            var pc = AG("Bilgisayar", e, cx, 0.76f, cz + d * 0.1f);
            AK("Monitor", pc, cx, 0.76f, cz + d * 0.1f, 0.44f, 0.4f, 0.36f, Bej);
            AK("MonitorArkasi", pc, cx, 0.8f, cz + d * 0.3f, 0.32f, 0.32f, 0.08f, Bej2);
            AK("Kasa", pc, cx - 0.5f, 0.76f, cz + d * 0.08f, 0.18f, 0.38f, 0.36f, Bej2);
            AEkran("pc" + no, pc, cx, 0.965f, cz - d * 0.095f, sandalyeGuneyde ? Vector3.back : Vector3.forward, 0.34f, 0.27f, Varlik.RT("pc" + no, 128, 128), ekranlar);
            klavyeler.Add(AKM("Klavye", pc, cx, 0.755f, cz - d * 0.22f, 0.44f, 0.03f, 0.15f, M("Klavye", 0.72f, 0.68f, 0.57f), false, false).transform);
            AE(SabitTur.Bilgisayar, no, pc, cx - 0.32f, 0.72f, cz - 0.34f, cx + 0.32f, 1.2f, cz + 0.34f);
            return pc;
        }

        // ---------- Ekibin FBX modelleri (doku atlası ile, PSX malzemesinde) ----------
        static Material ModelMat(string kaynak)
        {
            string ad = kaynak.Contains("Detay") ? "Model_Detay" : kaynak.Contains("Emissive") || kaynak.Contains("Isikli") ? "Model_Isikli" : kaynak.Contains("Ekran") ? "Model_Ekran" : kaynak.Contains("Klasor") ? "Model_Klasor" : "Model_Palet";
            return Varlik.VarsaYoksaKaydet($"{KOK}/Materyaller/{ad}.mat", () =>
            {
                var m = new Material(Varlik.Psx) { name = ad };
                m.SetColor("_Color", ad == "Model_Ekran" ? new Color(0.3f, 0.95f, 0.45f) : Color.white);
                if (ad != "Model_Ekran")
                {
                    m.SetFloat("_UseTex", 1);
                    m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>($"{KOK}/Dokular/Atlas/{(ad == "Model_Detay" ? "T_Detay_Atlas" : ad == "Model_Klasor" ? "T_Klasor_Raf" : "T_Palet_Ofis")}.png"));
                }
                if (ad == "Model_Isikli" || ad == "Model_Ekran") m.SetFloat("_Emi", 1);
                return m;
            });
        }

        /// <summary>
        /// Kendi dokusuyla gelen hazır model (Cosmos paketi gibi) için PSX malzemesi: Materyaller/Model_ad.mat.
        /// Doku PSX görünümü için noktasal filtreyle, mip'siz alınır.
        /// </summary>
        static Material DokuluModelMat(string ad, string doku)
        {
            string dokuYolu = $"{KOK}/Modeller/{doku}.png";
            if (AssetImporter.GetAtPath(dokuYolu) is TextureImporter ti && (ti.filterMode != FilterMode.Point || ti.mipmapEnabled))
            {
                ti.filterMode = FilterMode.Point;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            return Varlik.VarsaYoksaKaydet($"{KOK}/Materyaller/Model_{ad}.mat", () =>
            {
                var m = new Material(Varlik.Psx) { name = "Model_" + ad };
                m.SetColor("_Color", Color.white);
                m.SetFloat("_UseTex", 1);
                m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu));
                return m;
            });
        }

        /// <summary>
        /// FBX modelini ebeveynin altına koyar, hedef kutuya sığdırır, tabanını verilen noktaya oturtur.
        /// doku verilirse model ekip atlası yerine kendi dokusuyla çizilir (dosya ve doku Modeller/ altına göre).
        /// </summary>
        static GameObject Model(string dosya, Transform ebeveyn, Vector3 taban, Vector3 hedef, float yDonus, string doku = null)
        {
            string yol = $"{KOK}/Modeller/{dosya}.fbx";
            // Blender Z-yukarı: eksen dönüşümü mesh'e işlensin (ekibin projesindeki ayarla aynı)
            // Dokulu hazır modellerde mesh okunabilir olsun (köşe rengi eklemek için kopyalanır)
            if (AssetImporter.GetAtPath(yol) is ModelImporter imp && (!imp.bakeAxisConversion || (doku != null && !imp.isReadable)))
            {
                imp.bakeAxisConversion = true;
                if (doku != null) imp.isReadable = true;
                imp.SaveAndReimport();
            }
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (kaynak == null) { Debug.LogWarning($"[SahneInsaci] Model yok: {dosya}"); return null; }
            var go = (GameObject)Object.Instantiate(kaynak);
            string ad = System.IO.Path.GetFileName(dosya);
            go.name = ad;
            var dokuMat = doku != null ? DokuluModelMat(ad, doku) : null;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(m => dokuMat != null ? dokuMat : ModelMat(m != null ? m.name : "")).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            if (dokuMat != null)
            {
                // PSX shader köşe rengini çarpan olarak kullanır; köşe rengi olmayan hazır modellere beyaz renkli kopya mesh ver
                int i = 0;
                foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
                {
                    var src = mf.sharedMesh;
                    if (src == null || src.colors32.Length == src.vertexCount) continue;
                    mf.sharedMesh = Varlik.MeshKaydet($"Model_{ad}_{i++}", () =>
                    {
                        var kopya = Object.Instantiate(src);
                        kopya.colors32 = Enumerable.Repeat(new Color32(255, 255, 255, 255), kopya.vertexCount).ToArray();
                        return kopya;
                    });
                }
            }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            // Modelin kendi kök dönüşü ve ölçeği korunur (eksen/birim farkı), üstüne y dönüşü eklenir
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0, yDonus, 0) * kaynak.transform.rotation);
            var b = Sinirlar(go);
            float s = Mathf.Min(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
            go.transform.localScale = kaynak.transform.localScale * s;
            b = Sinirlar(go);
            go.transform.position += taban - new Vector3(b.center.x, b.min.y, b.center.z);
            go.transform.SetParent(ebeveyn, true);
            return go;
        }

        static Bounds Sinirlar(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        /// <summary>Görseli FBX modeli olan taşınabilir eşya (çarpışma kutusu eşya tipinin ölçüsünde).</summary>
        static Esya ModelPrefab(string ad, string tip, string dosya, float yDonus)
        {
            string yol = $"{KOK}/Prefablar/{ad}.prefab";
            var mevcut = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (mevcut != null) return mevcut.GetComponent<Esya>();
            var t = EsyaTipleri.T[tip];
            var go = new GameObject(ad);
            go.AddComponent<BoxCollider>().size = t.yari * 2;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = t.kutle;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Esya>().tip = tip;
            if (Model(dosya, go.transform, new Vector3(0, -t.yari.y, 0), t.yari * 2, yDonus) == null)
                Gorunum(go, Varlik.MeshKaydet("Esya_" + ad, () => Object.Instantiate(EsyaTipleri.MeshAl(tip, null))), Beyaz);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, yol);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Esya>();
        }

        // ================================================================
        public static void KurAtlas(string sahneYolu)
        {
            var oyun = SahneAc(out var sahne);
            var ortam = oyun.GetComponent<PsxOrtam>();
            var ekranlar = new List<EkranKaydi>();
            var K = oyun.transform;

            // ================= Kabuk: zeminler, tavan, duvarlar =================
            var bina = Grup("Bina", K, Vector3.zero);
            var zeminler = new[]
            {
                AZemin("AcikOfis", bina, 3.5f, 9.5f, 0f, 9f, C(0.27f, 0.31f, 0.38f), C(0.24f, 0.28f, 0.35f), 1f),   // halı
                AZemin("CEO", bina, 0f, 3.5f, 4.5f, 9f, C(0.45f, 0.3f, 0.2f), C(0.4f, 0.27f, 0.18f), 0.5f),         // parke
                AZemin("CayOcagi", bina, 0f, 3.5f, 0f, 4.5f, C(0.75f, 0.77f, 0.74f), C(0.62f, 0.64f, 0.6f), 0.5f),  // karo
                AZemin("Sunucu", bina, 9.5f, 13f, 4.5f, 9f, C(0.5f, 0.52f, 0.55f), C(0.44f, 0.46f, 0.49f), 0.6f),
                AZemin("Arsiv", bina, 9.5f, 13f, 0f, 4.5f, C(0.46f, 0.46f, 0.45f), C(0.42f, 0.42f, 0.41f), 1f),     // beton
            };
            AC("ZeminCarpisma", bina, -1, -1, -1, 14, 0, 10);
            var tavan = AKM("Tavan", bina, 6.5f, AH + 0.05f, 4.5f, 13.4f, 0.1f, 9.4f, Tavan);
            AC("TavanCarpisma", bina, -1, AH, -1, 14, AH + 1, 10);
            var izgara = new GameObject("TavanIzgarasi"); izgara.transform.SetParent(bina, false);
            Gorunum(izgara, Varlik.MeshKaydet("TavanIzgarasi_Atlas", () =>
            {
                var g = new Geo();
                for (float x = 0.6f; x < 13f; x += 1.2f) g.Kutu(new Vector3(x, AH - 0.005f, 4.5f), new Vector3(0.04f, 0.02f, 9f), C(0.5f, 0.5f, 0.46f), 0, 0);
                for (float z = 0.6f; z < 9f; z += 1.2f) g.Kutu(new Vector3(6.5f, AH - 0.005f, z), new Vector3(13f, 0.02f, 0.04f), C(0.5f, 0.5f, 0.46f), 0, 0);
                return g.MeshYap("TavanIzgarasi_Atlas");
            }), Beyaz);

            var duvarlar = Grup("Duvarlar", bina, Vector3.zero);
            DuvarZ("Dis_Kuzey", duvarlar, 9.1f, -0.2f, 13.2f, 0.2f, Duvar, 0, 0);
            DuvarZ("Dis_Guney", duvarlar, -0.1f, -0.2f, 13.2f, 0.2f, Duvar, 0, 0, (6.5f, 1.2f)); // müfettiş kapısı
            DuvarX("Dis_Bati", duvarlar, -0.1f, 0f, 9f, 0.2f, Duvar, 0.1f, 0.1f);
            DuvarX("Dis_Dogu", duvarlar, 13.1f, 0f, 9f, 0.2f, Duvar, 0.1f, 0.1f);
            DuvarX("Ic_CayOcagi_Ofis", duvarlar, 3.5f, 0f, 4.5f, 0.12f, Duvar, 0.1f, 0, (2.25f, ADW));
            DuvarZ("Ic_CEO_CayOcagi", duvarlar, 4.5f, 0f, 3.44f, 0.12f, Duvar, 0.1f, 0);
            DuvarX("Ic_Arsiv_Ofis", duvarlar, 9.5f, 0f, 4.5f, 0.12f, Duvar, 0.1f, 0, (2.25f, ADW));
            DuvarZ("Ic_Sunucu_Arsiv", duvarlar, 4.5f, 9.56f, 13f, 0.12f, Duvar, 0, 0.1f);
            CamBolmeX("Cam_CEO_Ofis", bina, 3.5f, 4.5f, 9f, 6.5f);
            CamBolmeX("Cam_Sunucu_Ofis", bina, 9.5f, 4.5f, 9f, 6.5f);

            // ================= Açık ofis =================
            var ofis = Grup("AcikOfis", K, Vector3.zero);
            // Kuzeyde dev borsa ekranı
            var borsa = AG("BorsaEkrani", ofis, 6.5f, 0, 8.95f);
            AK("Cerceve", borsa, 6.5f, 0.95f, 8.95f, 3.9f, 1.8f, 0.08f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            AEkran("borsa", borsa, 6.5f, 1.85f, 8.89f, Vector3.back, 3.6f, 1.55f, Varlik.RT("borsa", 512, 256), ekranlar);
            AK("Hoparlor", borsa, 6.5f, 0.55f, 8.88f, 0.3f, 0.25f, 0.15f, Koyu);
            // Duvar saati ve kuzeydoğuda televizyon (ödül haberleri)
            AK("DuvarSaati", ofis, 4.3f, 2.02f, 8.97f, 0.35f, 0.35f, 0.05f, Koyu);
            AK("SaatKadrani", ofis, 4.3f, 2.05f, 8.935f, 0.29f, 0.29f, 0.01f, M("SaatKadrani", 0.9f, 0.9f, 0.86f));
            var tv = AG("Televizyon", ofis, 9.0f, 1.9f, 8.9f);
            AK("Govde", tv, 9.0f, 1.58f, 8.77f, 0.72f, 0.62f, 0.35f, M("TvGovde", 0.12f, 0.12f, 0.13f));
            AK("Aski", tv, 9.0f, 1.8f, 8.97f, 0.2f, 0.1f, 0.06f, Metal);
            AEkran("tv", tv, 9.0f, 1.9f, 8.575f, Vector3.back, 0.56f, 0.42f, Varlik.RT("tv", 128, 128), ekranlar);

            // Müfettiş kapısı (güney dış duvar, buzlu cam)
            var kapi = AG("MufettisKapisi", ofis, 6.5f, 0, 0);
            var pervaz = M("KapiPervazi", 0.3f, 0.2f, 0.12f);
            AK("Kanat", kapi, 6.5f, 0, -0.03f, 1.2f, ADH, 0.08f, Ahsap, true);
            AK("Pervaz_Sol", kapi, 5.88f, 0, 0.02f, 0.08f, 2.24f, 0.12f, pervaz); AK("Pervaz_Sag", kapi, 7.12f, 0, 0.02f, 0.08f, 2.24f, 0.12f, pervaz);
            AK("Pervaz_Ust", kapi, 6.5f, ADH, 0.02f, 1.32f, 0.08f, 0.12f, pervaz);
            AK("Kol", kapi, 6.9f, 1.0f, 0.05f, 0.06f, 0.06f, 0.1f, M("KapiKolu", 0.75f, 0.66f, 0.3f));
            AK("AcilCikis", kapi, 6.5f, 2.38f, 0.04f, 0.5f, 0.16f, 0.06f, M("AcilCikis", 0.15f, 0.8f, 0.35f, 1));
            AEkran("kapi", kapi, 6.5f, 1.4f, 0.025f, Vector3.forward, 0.9f, 1.1f, Varlik.RT("kapi", 128, 256), ekranlar);

            var klavyeler = new List<Transform>();
            var kagit = M("Kagit", 0.9f, 0.9f, 0.86f);
            // Senin masan (ortada): kırmızı telefon + geri alım terminali
            var senin = AG("Masa_Senin", ofis, 6.5f, 0, 4.5f);
            AMasa(senin, 6.5f, 4.5f, true, 1.6f, 0.8f);
            var tel = AG("KirmiziTelefon", senin, 6.95f, 0.76f, 4.45f);
            // Cosmos telefon modeli tek parça: modelin tamamı "Ahize"nin altında, çalarken bütün telefon titrer
            Transform ahize = AG("Ahize", tel, 6.95f, 0.76f, 4.45f);
            if (Model("Cosmos/SM_Telefon", ahize, new Vector3(6.95f, 0.76f, 4.45f), new Vector3(0.28f, 0.1f, 0.37f), 0, "Cosmos/T_Telefon_B") == null)
            {
                Object.DestroyImmediate(ahize.gameObject);
                AK("Govde", tel, 6.95f, 0.76f, 4.45f, 0.26f, 0.07f, 0.2f, Kirmizi);
                AK("Tuslar", tel, 6.95f, 0.83f, 4.48f, 0.1f, 0.01f, 0.1f, M("TelefonTuslari", 0.9f, 0.85f, 0.8f));
                ahize = AKM("Ahize", tel, 6.95f, 0.83f, 4.52f, 0.26f, 0.05f, 0.07f, M("Ahize", 0.82f, 0.12f, 0.09f), false, false).transform;
            }
            AE(SabitTur.Telefon, -1, tel, 6.75f, 0.72f, 4.25f, 7.15f, 1.0f, 4.65f);
            var terminal = AG("Terminal", senin, 6.05f, 0.76f, 4.6f);
            AK("Monitor", terminal, 6.05f, 0.76f, 4.62f, 0.52f, 0.44f, 0.36f, M("TerminalMonitor", 0.26f, 0.28f, 0.3f));
            AK("GeriAlimDugmesi", terminal, 6.05f, 0.76f, 4.3f, 0.16f, 0.06f, 0.1f, M("GeriAlimDugmesi", 0.9f, 0.1f, 0.08f, 0.6f));
            AEkran("terminal", terminal, 6.05f, 0.99f, 4.425f, Vector3.back, 0.42f, 0.31f, Varlik.RT("terminal", 128, 128), ekranlar);
            AE(SabitTur.Terminal, -1, terminal, 5.75f, 0.72f, 4.2f, 6.35f, 1.3f, 4.85f);
            AK("KagitYigini", senin, 6.55f, 0.76f, 4.7f, 0.22f, 0.06f, 0.3f, kagit);

            // Meslektaşların masaları: Selin (PR), Murat (muhasebe), Kaan (stajyer) bilgisayarları sahte haber basar
            var selin = AG("Masa_Selin_PR", ofis, 5.0f, 0, 7.5f);
            AMasa(selin, 5.0f, 7.5f, true);
            ABilgisayar(selin, 0, 5.0f, 7.5f, true, ekranlar, klavyeler);
            var murat = AG("Masa_Murat_Muhasebe", ofis, 8.0f, 0, 7.5f);
            AMasa(murat, 8.0f, 7.5f, true);
            ABilgisayar(murat, 1, 8.1f, 7.5f, true, ekranlar, klavyeler);
            AK("HesapMakinesi", murat, 8.55f, 0.76f, 7.3f, 0.2f, 0.04f, 0.25f, M("HesapMakinesi", 0.78f, 0.74f, 0.6f));
            var kaan = AG("Masa_Kaan_Stajyer", ofis, 5.0f, 0, 1.7f);
            AMasa(kaan, 5.0f, 1.7f, false);
            ABilgisayar(kaan, 2, 5.0f, 1.7f, false, ekranlar, klavyeler);
            AK("KagitYigini", kaan, 5.5f, 0.76f, 1.75f, 0.3f, 0.14f, 0.22f, kagit);
            var asistan = AG("Masa_Asistan_Bos", ofis, 8.0f, 0, 1.7f);
            AMasa(asistan, 8.0f, 1.7f, false);
            AK("EsyaKolisi", asistan, 8.45f, 0.76f, 1.65f, 0.45f, 0.3f, 0.35f, M("Koli", 0.62f, 0.45f, 0.26f));
            var bitki = AG("Bitki", ofis, 9.05f, 0, 0.45f);
            AK("Saksi", bitki, 9.05f, 0, 0.45f, 0.4f, 0.4f, 0.4f, M("Saksi", 0.5f, 0.3f, 0.2f), true);
            for (int i = 0; i < 5; i++)
                AKM("Yaprak", bitki, 9.05f + (float)rnd.NextDouble() * 0.3f - 0.15f, 0.62f + i * 0.12f, 0.45f + (float)rnd.NextDouble() * 0.3f - 0.15f,
                    0.32f, 0.16f, 0.32f, M("Yaprak_" + (i + 1), 0.2f, 0.42f + i * 0.03f, 0.18f));

            // ================= CEO odası (boş: CEO kaçtı) =================
            var ceo = Grup("CEO_Odasi", K, Vector3.zero);
            AMasa(AG("Masa_CEO", ceo, 1.75f, 0, 7.4f), 1.75f, 7.4f, false, 1.6f, 0.8f);
            AK("CEO_Monitor", ceo, 1.75f, 0.76f, 7.25f, 0.44f, 0.4f, 0.36f, Bej);
            var kasa = AG("Kasa", ceo, 0.4f, 0, 8.5f);
            AK("Govde", kasa, 0.4f, 0, 8.5f, 0.6f, 0.9f, 0.6f, M("Kasa", 0.25f, 0.27f, 0.25f), true);
            AK("Kadran", kasa, 0.72f, 0.5f, 8.5f, 0.04f, 0.16f, 0.16f, Metal);
            var faks = AG("Faks", ceo, 0.35f, 0, 5.3f);
            AK("Dolap", faks, 0.35f, 0, 5.3f, 0.5f, 0.8f, 0.7f, Bej2, true);
            if (Model("Cosmos/SM_Faks", faks, new Vector3(0.35f, 0.8f, 5.3f), new Vector3(0.46f, 0.25f, 0.6f), 0, "Cosmos/T_Faks_B") == null)
            {
                AK("Makine", faks, 0.35f, 0.8f, 5.3f, 0.4f, 0.15f, 0.36f, Bej);
                AK("Kagit", faks, 0.3f, 0.95f, 5.3f, 0.04f, 0.12f, 0.3f, M("FaksKagidi", 0.95f, 0.95f, 0.9f));
            }
            AK("MisafirKoltugu", ceo, 2.8f, 0, 8.3f, 0.7f, 0.5f, 0.7f, M("DeriKoltuk", 0.35f, 0.15f, 0.1f), true);
            var poster = AG("Poster", ceo, 0.02f, 1.65f, 6.6f);
            AEkran("poster", poster, 0.02f, 1.65f, 6.6f, Vector3.right, 0.85f, 1.15f, Varlik.RT("poster", 128, 256), ekranlar);

            // ================= Çay ocağı (su sebili: damacana buradan gelir) =================
            var cay = Grup("CayOcagi", K, Vector3.zero);
            AK("Tezgah", cay, 0.3f, 0, 2.0f, 0.6f, 0.9f, 3.0f, MasaM, true);
            AK("Semaver", cay, 0.3f, 0.9f, 1.0f, 0.3f, 0.4f, 0.3f, Metal);
            AK("KahveMakinesi", cay, 0.3f, 0.9f, 2.1f, 0.3f, 0.35f, 0.3f, Koyu);
            AK("Masa_Cay", cay, 2.1f, 0, 2.0f, 0.8f, 0.75f, 0.8f, MasaM, true);
            AEkran("borsa", cay, 1.75f, 1.9f, 4.42f, Vector3.back, 0.6f, 0.4f, Varlik.RT("borsa", 512, 256), ekranlar);
            float sx = 0.4f, sz = 3.9f;
            var sebil = AG("Sebil", cay, sx, 0, sz);
            AK("Govde", sebil, sx, 0, sz, 0.42f, 1.0f, 0.42f, M("Sebil", 0.88f, 0.88f, 0.85f), true);
            AK("Musluk_Soguk", sebil, sx + 0.22f, 0.62f, sz - 0.05f, 0.05f, 0.05f, 0.06f, M("MuslukSoguk", 0.2f, 0.35f, 0.9f));
            AK("Musluk_Sicak", sebil, sx + 0.22f, 0.62f, sz + 0.05f, 0.05f, 0.05f, 0.06f, M("MuslukSicak", 0.85f, 0.2f, 0.15f));
            var sebilUstu = AG("SebilUstu", sebil, sx, 1.0f, sz);
            AE(SabitTur.Sebil, -1, sebil, sx - 0.25f, 0, sz - 0.25f, sx + 0.25f, 1.0f, sz + 0.25f);

            // ================= Sunucu odası =================
            var sunucu = Grup("SunucuOdasi", K, Vector3.zero);
            var raflar = new List<Transform>();
            var ledler = new List<Renderer>();
            var ledMat = M("Led", 0.2f, 1, 0.3f, 1);
            float rx = 12.45f; // kabin merkezi; ön yüz batıya bakar (x = 11.95)
            for (int i = 0; i < 3; i++)
            {
                float zc = 5.4f + i * 1.2f;
                var raf = AG("SunucuKabini_" + (i + 1), sunucu, rx, 0, zc);
                raflar.Add(raf);
                AK("Govde", raf, rx, 0, zc, 1.0f, 2.05f, 0.7f, M("SunucuKabini", 0.1f, 0.11f, 0.13f), true).AddComponent<RafIsaret>().no = i;
                int p = 0;
                for (float y = 0.25f; y < 2.0f; y += 0.22f) AK("Panel_" + (++p), raf, rx - 0.505f, y, zc, 0.01f, 0.12f, 0.6f, M("SunucuPaneli", 0.17f, 0.18f, 0.21f));
                var ledGrup = AG("Ledler", raf, rx - 0.515f, 0, zc);
                for (int k = 0; k < 8; k++)
                {
                    float y = 0.32f + k * 0.22f;
                    ledler.Add(AKM($"Led_{k + 1}a", ledGrup, rx - 0.515f, y, zc - 0.2f, 0.012f, 0.025f, 0.04f, ledMat, false, false).GetComponent<Renderer>());
                    ledler.Add(AKM($"Led_{k + 1}b", ledGrup, rx - 0.515f, y, zc - 0.12f, 0.012f, 0.025f, 0.04f, ledMat, false, false).GetComponent<Renderer>());
                }
                AE(SabitTur.Sunucu, i, raf, rx - 0.52f, 0, zc - 0.36f, rx + 0.5f, 2.05f, zc + 0.36f);
            }
            AK("KabloKanali", sunucu, rx, 2.05f, 6.6f, 0.4f, 0.08f, 3.6f, Metal);
            AK("KabloYigini", sunucu, 11.2f, 0, 5.0f, 0.8f, 0.2f, 0.5f, Koyu);
            AK("UPS", sunucu, 10.2f, 0, 8.4f, 0.8f, 0.5f, 0.6f, M("UPS", 0.2f, 0.2f, 0.22f), true);
            // Şartel: sunucu odasının kuzey duvarında (HTML koordinatıyla, eski kodun aynısı)
            var st = new Vector3(11.4f, 1.45f, -8.9f);
            var sigorta = Grup("SigortaKutusu", sunucu, V(st.x, st.y, st.z));
            Kutu("Kutu", sigorta, st.x, st.y - 0.35f, st.z - 0.02f, 0.5f, 0.7f, 0.12f, M("SigortaKutusu", 0.55f, 0.58f, 0.55f));
            Kutu("Etiket", sigorta, st.x, st.y + 0.42f, st.z, 0.4f, 0.08f, 0.04f, M("SigortaEtiketi", 0.9f, 0.75f, 0.1f));
            var kol = KupM("SartelKolu", sigorta, st.x, st.y + 0.08f, st.z + 0.06f, 0.06f, 0.16f, 0.06f, M("SartelKolu", 0.2f, 0.2f, 0.2f), false, false).GetComponent<Renderer>();
            Etkilesim(SabitTur.Sartel, -1, sigorta, st.x - 0.3f, st.y - 0.4f, st.z - 0.2f, st.x + 0.3f, st.y + 0.4f, st.z + 0.1f);

            // ================= Arşiv: raflar, kâğıt öğütücü (ekibin modeli), dosya dolabı =================
            var arsiv = Grup("Arsiv", K, Vector3.zero);
            var rafM = M("ArsivRafi", 0.4f, 0.32f, 0.22f);
            var klasorM = new[] { M("Klasor", 0.85f, 0.2f, 0.15f), M("KlasorMavi", 0.2f, 0.3f, 0.6f), M("KlasorSari", 0.85f, 0.7f, 0.2f) };
            AK("Raf_Dogu", arsiv, 12.75f, 0, 2.2f, 0.45f, 2.0f, 3.4f, rafM, true);
            AK("Raf_Guney", arsiv, 11.3f, 0, 0.28f, 2.2f, 2.0f, 0.45f, rafM, true);
            for (int r = 0; r < 4; r++)
                for (int i = 0; i < 6; i++)
                {
                    AK("Klasor", arsiv, 12.5f, 0.15f + r * 0.48f, 0.8f + i * 0.5f, 0.06f, 0.32f, 0.35f, klasorM[(r + i) % 3]);
                    AK("Klasor", arsiv, 10.45f + i * 0.33f, 0.15f + r * 0.48f, 0.53f, 0.25f, 0.32f, 0.06f, klasorM[(r + i + 1) % 3]);
                }
            float ox = 10.2f, oz = 4.16f;
            var ogutucu = AG("Ogutucu", arsiv, ox, 0, oz);
            if (Model("KagitOgutucu", ogutucu, new Vector3(ox, 0, oz), new Vector3(0.62f, 0.92f, 0.5f), 180) == null)
            {
                AK("Govde", ogutucu, ox, 0, oz, 0.62f, 0.8f, 0.46f, M("OgutucuGovde", 0.2f, 0.21f, 0.23f));
                AK("Kafa", ogutucu, ox, 0.8f, oz, 0.66f, 0.12f, 0.5f, M("OgutucuKafa", 0.32f, 0.33f, 0.35f));
            }
            AC("OgutucuCarpisma", ogutucu, ox - 0.33f, 0, oz - 0.25f, ox + 0.33f, 0.92f, oz + 0.25f);
            var ogutucuLedi = AKM("Led", ogutucu, ox + 0.15f, 0.84f, oz - 0.2f, 0.05f, 0.05f, 0.01f, M("OgutucuLedi", 0.2f, 1, 0.3f, 1), false, false).GetComponent<Renderer>();
            var agiz = AC("Agiz_Tetikleyici", ogutucu, ox - 0.33f, 0.9f, oz - 0.25f, ox + 0.33f, 1.25f, oz + 0.25f);
            agiz.layer = 2;
            agiz.GetComponent<BoxCollider>().isTrigger = true;
            agiz.AddComponent<OgutucuAgzi>();
            AE(SabitTur.Ogutucu, -1, ogutucu, ox - 0.35f, 0, oz - 0.27f, ox + 0.35f, 1.0f, oz + 0.27f);
            float dx_ = 11.05f, dz_ = 4.1f;
            var dolap = AG("DosyaDolabi", arsiv, dx_, 0, dz_);
            AK("Govde", dolap, dx_, 0, dz_, 0.55f, 1.0f, 0.6f, M("DosyaDolabi", 0.48f, 0.5f, 0.46f), true);
            foreach (float y in new[] { 0.15f, 0.45f, 0.75f }) AK("Cekmece", dolap, dx_, y, dz_ - 0.3f, 0.5f, 0.2f, 0.02f, M("Cekmece", 0.4f, 0.42f, 0.38f));
            AEkran("borsa", arsiv, 12.1f, 1.9f, 4.42f, Vector3.back, 0.6f, 0.4f, Varlik.RT("borsa", 512, 256), ekranlar);
            AK("CopKovasi", arsiv, 9.85f, 0, 3.5f, 0.3f, 0.4f, 0.3f, M("CopKovasi", 0.25f, 0.27f, 0.3f), true);

            // ================= Şirket mekanları (Kesintron, Firar) =================
            oyun.mekanlar = new[]
            {
                AtlasKontrolOdasi(K, oyun, poster.gameObject, bitki.gameObject),
                AtlasHavalimani(K, oyun, poster.gameObject, bitki.gameObject, ekranlar),
            };
            foreach (var m in oyun.mekanlar) m.kok.SetActive(false);
            oyun.boyaDuvar = duvarlar.GetComponentsInChildren<Renderer>();
            oyun.boyaZemin = zeminler;
            oyun.boyaTavan = new[] { tavan.GetComponent<Renderer>() };

            // ================= Lambalar ve ışıklar (en çok 5 tavan ışığı; sonuncusu sunucu odası, mavimsi) =================
            var lambalar = Grup("TavanLambalari", K, Vector3.zero);
            var lambaMat = M("Lamba", 1, 0.97f, 0.85f, 1);
            var lambaR = new[] { (5f, 2.4f), (8f, 2.4f), (5f, 6.9f), (8f, 6.9f), (1.75f, 6.8f), (1.75f, 2.2f), (11.25f, 6.75f), (11.25f, 2.25f) }
                .Select((p, i) => AKM("Lamba_" + (i + 1), lambalar, p.Item1, AH - 0.03f, p.Item2, 1.2f, 0.04f, 0.55f, lambaMat, false, false).GetComponent<Renderer>()).ToArray();
            var alarmLambasi = AKM("AlarmLambasi", lambalar, 6.5f, AH - 0.12f, 4.5f, 0.18f, 0.16f, 0.18f, M("AlarmLambasi", 0.4f, 0.08f, 0.06f), false, false).GetComponent<Renderer>();
            var isiklar = Grup("Isiklar", K, Vector3.zero);
            var sicak = new Color(0.95f, 0.88f, 0.62f);
            var tavanIsiklari = new[]
            {
                Isik("TavanIsigi_OfisGuney", isiklar, new Vector3(6.5f, 2.35f, 2.4f), sicak, 0.95f, 6.5f, false),
                Isik("TavanIsigi_OfisKuzey", isiklar, new Vector3(6.5f, 2.35f, 6.9f), sicak, 0.95f, 6.5f, false),
                Isik("TavanIsigi_Bati", isiklar, new Vector3(1.75f, 2.35f, 4.5f), sicak, 0.9f, 6f, false),
                Isik("TavanIsigi_Arsiv", isiklar, new Vector3(11.25f, 2.35f, 2.25f), sicak, 0.85f, 5f, false),
                Isik("TavanIsigi_Sunucu", isiklar, new Vector3(11.25f, 2.35f, 6.75f), new Color(0.55f, 0.7f, 0.95f), 0.95f, 5f, false),
            };
            var alarmIsigi = Isik("AlarmIsigi", isiklar, new Vector3(6.5f, 2.0f, 4.5f), new Color(1.6f, 0.08f, 0.04f), 1, 8, true);
            var flasIsigi = Isik("KivilcimFlasi", isiklar, new Vector3(11.6f, 1.5f, 6.6f), new Color(0.6f, 0.75f, 1.0f), 1, 6, true);
            var tvIsigi = Isik("TvParlamasi", isiklar, new Vector3(9.0f, 1.9f, 7.9f), new Color(0.2f, 0.3f, 0.7f), 1, 4, true);
            ortam.isiklar = tavanIsiklari.Concat(new[] { alarmIsigi, flasIsigi, tvIsigi }).ToArray();

            // ================= Eşyalar (dosya kutusu ekibin modeliyle) =================
            var kutuP = ModelPrefab("GizliDosya_Atlas", "kutu", "DosyaKutusu", 0);
            var damacanaP = Prefab("Damacana", "damacana");
            var anahtarP = Prefab("IngilizAnahtari", "anahtar");
            var kupaP = new[]
            {
                Prefab("Kupa_Beyaz", "kupa", new Color(0.92f, 0.9f, 0.86f)), Prefab("Kupa_Kirmizi", "kupa", new Color(0.8f, 0.2f, 0.15f)),
                Prefab("Kupa_Mavi", "kupa", new Color(0.2f, 0.35f, 0.7f)), Prefab("Kupa_Sari", "kupa", new Color(0.95f, 0.8f, 0.2f)),
            };
            var esyaKoku = Grup("Esyalar", K, Vector3.zero);
            var noktalarPlan = new[] { new Vector2(12.1f, 1.2f), new Vector2(12.1f, 3.2f), new Vector2(5.8f, 0.9f), new Vector2(2.9f, 5.2f), new Vector2(9.0f, 8.0f), new Vector2(3.0f, 0.6f) };
            foreach (int i in new[] { 0, 2, 3 })
                Yerlestir(kutuP, esyaKoku, noktalarPlan[i].x, 0.16f, -noktalarPlan[i].y, Quaternion.Euler(0, (float)rnd.NextDouble() * 360, 0));
            Yerlestir(damacanaP, esyaKoku, sx, 1.27f, -sz, Quaternion.identity);
            Yerlestir(anahtarP, esyaKoku, dx_, 1.04f, -dz_, Quaternion.Euler(0, 90, 0));
            var kupaYer = new[] { new Vector2(6.85f, 4.75f), new Vector2(5.4f, 7.65f), new Vector2(8.45f, 7.65f), new Vector2(5.4f, 1.5f) };
            for (int i = 0; i < kupaYer.Length; i++)
                Yerlestir(kupaP[i], esyaKoku, kupaYer[i].x, 0.82f, -kupaYer[i].y, Quaternion.Euler(0, (float)rnd.NextDouble() * 360, 0));
            var noktalar = Grup("DosyaNoktalari", K, Vector3.zero);
            var dosyaNoktalari = noktalarPlan.Select((p, i) => AG("Nokta_" + (i + 1), noktalar, p.x, 0, p.y)).ToArray();

            // ================= Bağlantılar =================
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
            MufettisKurAtlas(K, oyun);
            // Polygonal Mind ofis paketiyle giydirme: koltuklar, dekor, karakterler (SahneInsaci.Paket.cs)
            PaketAtlas(K, oyun);
            // PSX ofis paketiyle mobilya: masa, koltuk, bilgisayar, sebil, kupa... (SahneInsaci.PsxOfis.cs)
            PsxOfisAtlas(K, oyun);
            // Plan 13×9 m kuruldu; şimdi PlanOlcek katı büyütülür (SahneInsaci.Buyut.cs)
            PlaniBuyut(K);
            // Arşiv rafları: Enes'in raf modülü (Modeller/Arsiv.fbx) büyümüş rafları doldurur (SahneInsaci.PsxOfis.cs)
            ArsivRaflari(K);
            // Ekran yüzeyleri, uyarı şeritleri, müfettiş rotası (SahneInsaci.Duzelt.cs; elle düzenlenen haritaya da uygulanır)
            AtlasDuzelt(K, oyun);
            OrtakBitir(sahne, sahneYolu, K, oyun, PlanNokta(new Vector3(6.5f, 0, 3.2f)), Quaternion.identity);
        }

        // ================= Kesintron Enerji: kontrol odası giydirmesi =================
        static MekanKaydi AtlasKontrolOdasi(Transform K, Oyun oyun, GameObject poster, GameObject bitki)
        {
            var g = Grup("Mekan_KontrolOdasi", K, Vector3.zero);

            // Açık ofisin batı duvarında şebeke haritası (çay ocağı kapısının kuzeyi), doğuya bakar
            var harita = AG("SebekeHaritasi", g, 3.57f, 1.1f, 3.65f);
            AK("Cerceve", harita, 3.585f, 1.05f, 3.65f, 0.05f, 1.5f, 1.55f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            AK("Zemin", harita, 3.625f, 1.12f, 3.65f, 0.02f, 1.36f, 1.42f, M("HaritaZemin", 0.04f, 0.07f, 0.13f, 0.3f));
            var hat = M("SebekeHatti", 0.15f, 0.45f, 0.6f, 0.8f);
            float[] ys = { 1.4f, 1.8f, 2.2f }, zs = { 3.1f, 3.47f, 3.84f, 4.2f };
            foreach (float y in ys) AK("Hat", harita, 3.645f, y - 0.01f, 3.65f, 0.01f, 0.02f, 1.2f, hat);
            foreach (float z in zs) AK("Hat", harita, 3.645f, ys[0], z, 0.01f, ys[2] - ys[0], 0.02f, hat);
            var dugumMat = M("SebekeDugumu", 0.25f, 0.95f, 0.45f, 1);
            var dugumler = new List<Renderer>();
            foreach (float y in ys) foreach (float z in zs)
                dugumler.Add(AKM("Dugum", harita, 3.655f, y, z, 0.03f, 0.08f, 0.08f, dugumMat, false, false).GetComponent<Renderer>());
            AK("Simsek", harita, 3.65f, 2.32f, 3.1f, 0.02f, 0.18f, 0.1f, M("KesintronSari", 0.95f, 0.75f, 0.1f, 0.6f));
            oyun.sebekeLedleri = dugumler.ToArray();

            // Boş asistan masasında kontrol konsolu
            var konsol = AG("Konsol", g, 7.7f, 0.76f, 1.7f);
            AK("Govde", konsol, 7.7f, 0.76f, 1.85f, 0.8f, 0.3f, 0.35f, M("Konsol", 0.22f, 0.25f, 0.29f));
            var dugmeler = new[] { M("DugmeKirmizi", 0.9f, 0.15f, 0.1f, 0.8f), M("DugmeYesil", 0.2f, 0.9f, 0.3f, 0.8f), M("DugmeSari", 0.95f, 0.7f, 0.1f, 0.8f) };
            for (int sira = 0; sira < 2; sira++)
                for (int i = 0; i < 5; i++)
                    AK("Dugme", konsol, 7.4f + i * 0.15f, 1.06f, 1.76f + sira * 0.15f, 0.07f, 0.025f, 0.07f, dugmeler[(i + sira * 2) % 3]);

            // Tavanda kablo kanalları, sunucu camında yüksek gerilim şeritleri, arşivde belge torbaları
            foreach (float z in new[] { 3.0f, 6.0f }) AK("KabloKanali", g, 6.5f, AH - 0.15f, z, 5.8f, 0.1f, 0.3f, Metal);
            var sari = M("UyariSari", 0.9f, 0.7f, 0.1f);
            int s = 0;
            for (float z = 4.7f; z < 8.9f; z += 0.55f)
            {
                if (Mathf.Abs(z - 6.5f) < 0.7f) continue; // kapı boşluğu
                AK("UyariSeridi", g, 9.43f, 0.6f, z, 0.02f, 0.2f, 0.45f, s++ % 2 == 0 ? sari : Koyu);
            }
            AK("YuksekGerilim", g, 9.43f, 2.25f, 6.5f, 0.02f, 0.3f, 0.4f, sari);
            AK("YuksekGerilimIsareti", g, 9.405f, 2.32f, 6.5f, 0.02f, 0.14f, 0.08f, Koyu);
            var torba = M("CopTorbasi", 0.2f, 0.22f, 0.24f);
            AK("Torba", g, 10.8f, 0, 3.0f, 0.5f, 0.6f, 0.45f, torba, true);
            AK("Torba", g, 11.4f, 0, 2.5f, 0.45f, 0.5f, 0.45f, torba, true);

            return new MekanKaydi
            {
                tur = MekanTur.KontrolOdasi, kok = g.gameObject, gizle = new[] { poster, bitki },
                duvar = C(0.24f, 0.28f, 0.33f), zemin = new Color(0.8f, 0.9f, 1.1f), tavan = C(0.28f, 0.3f, 0.34f),
                isik = new Color(0.62f, 0.78f, 1.0f), ortam = new Color(0.1f, 0.12f, 0.16f), sis = new Color(0.02f, 0.03f, 0.05f),
            };
        }

        // ================= Firar Havayolları: havalimanı salonu giydirmesi =================
        static MekanKaydi AtlasHavalimani(Transform K, Oyun oyun, GameObject poster, GameObject bitki, List<EkranKaydi> ekranlar)
        {
            var g = Grup("Mekan_Havalimani", K, Vector3.zero);

            // Güney duvarında, kapının doğusunda kalkış panosu (kuzeye bakar)
            var pano = AG("KalkisPanosu", g, 8.3f, 1.8f, 0.02f);
            AK("Cerceve", pano, 8.3f, 1.2f, 0.03f, 2.2f, 1.2f, 0.06f, M("EkranCercevesi", 0.06f, 0.06f, 0.07f));
            AEkran("pano", pano, 8.3f, 1.8f, 0.085f, Vector3.forward, 2.0f, 1.0f, Varlik.RT("pano", 256, 128), ekranlar);

            // Kapının batısında pist manzaralı cam şerit ve uçak silueti
            var cam = AG("PistCami", g, 4.7f, 1.0f, 0.02f);
            AK("Gokyuzu", cam, 4.7f, 1.0f, 0.015f, 2.1f, 1.3f, 0.02f, M("Gokyuzu", 0.45f, 0.62f, 0.85f, 0.9f));
            AK("Pist", cam, 4.7f, 1.0f, 0.035f, 2.1f, 0.2f, 0.01f, M("Pist", 0.25f, 0.27f, 0.3f, 0.5f));
            foreach (float x in new[] { 3.7f, 4.7f, 5.7f }) AK("Kayit", cam, x, 1.0f, 0.07f, 0.07f, 1.3f, 0.04f, Metal);
            var ucak = M("Ucak", 0.95f, 0.95f, 0.97f, 0.9f);
            AK("Govde", cam, 4.9f, 1.55f, 0.05f, 1.3f, 0.16f, 0.01f, ucak);
            AK("Kanat", cam, 4.9f, 1.5f, 0.06f, 0.35f, 0.06f, 0.01f, ucak);
            AK("Kuyruk", cam, 4.3f, 1.68f, 0.06f, 0.15f, 0.25f, 0.01f, ucak);

            // Panonun altında üç kişilik bekleme koltuğu, kapı yanında bavullar
            var koltuk = M("Koltuk", 0.2f, 0.3f, 0.55f);
            var sira = AG("KoltukSirasi", g, 8.3f, 0, 0.55f);
            AK("Kiris", sira, 8.3f, 0.36f, 0.55f, 1.9f, 0.05f, 0.45f, Metal);
            AK("Ayak_1", sira, 7.45f, 0, 0.55f, 0.06f, 0.36f, 0.4f, Metal);
            AK("Ayak_2", sira, 9.15f, 0, 0.55f, 0.06f, 0.36f, 0.4f, Metal);
            for (int i = 0; i < 3; i++)
            {
                float x = 7.7f + i * 0.6f;
                AK("Oturak", sira, x, 0.41f, 0.55f, 0.52f, 0.07f, 0.45f, koltuk);
                AK("Sirtlik", sira, x, 0.45f, 0.33f, 0.52f, 0.45f, 0.06f, koltuk);
            }
            AC("KoltukCarpisma", sira, 7.35f, 0, 0.3f, 9.25f, 0.9f, 0.8f);
            AK("Bavul", g, 5.55f, 0, 0.45f, 0.42f, 0.6f, 0.25f, M("Bavul", 0.7f, 0.15f, 0.12f), true);
            AK("Bavul", g, 9.15f, 0, 1.15f, 0.3f, 0.45f, 0.2f, M("Bavul2", 0.12f, 0.15f, 0.3f), true);

            // Tavandan sarkan "KAPI 7" tabelası (müfettiş kapısının önünde)
            var tabela = AG("KapiTabelasi", g, 6.5f, 2.2f, 1.3f);
            AK("Cubuk_1", tabela, 6.1f, 2.4f, 1.3f, 0.02f, 0.3f, 0.02f, Metal);
            AK("Cubuk_2", tabela, 6.9f, 2.4f, 1.3f, 0.02f, 0.3f, 0.02f, Metal);
            AK("Tabela", tabela, 6.5f, 2.1f, 1.3f, 1.1f, 0.3f, 0.06f, M("TabelaSari", 0.95f, 0.78f, 0.1f, 0.6f));
            AK("Ok", tabela, 6.15f, 2.21f, 1.255f, 0.2f, 0.08f, 0.01f, Koyu);
            AK("Yedi", tabela, 6.85f, 2.17f, 1.255f, 0.08f, 0.16f, 0.01f, Koyu);

            // Müfettiş modeli ve gezinme ağı bütün sahnede ortak (SahneInsaci.Mufettis.cs)

            return new MekanKaydi
            {
                tur = MekanTur.Havalimani, kok = g.gameObject, gizle = new[] { poster, bitki },
                duvar = C(0.8f, 0.82f, 0.85f), zemin = new Color(2.4f, 2.3f, 2.2f), tavan = C(0.86f, 0.87f, 0.89f),
                isik = new Color(1.0f, 0.98f, 0.92f), ortam = new Color(0.25f, 0.26f, 0.28f), sis = new Color(0.08f, 0.09f, 0.1f),
            };
        }
    }
}
