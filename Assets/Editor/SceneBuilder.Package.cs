using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Polygonal Mind "Low Poly Office Pack" (Asset Store, ücretsiz) ile Cuma 17:57 planını giydirir:
    /// ofis koltukları, kasa, kanepe, saat, saksı, çöp kovası, yangın dolabı, mikrodalga... ve karakterler
    /// (masalarında oturan Selin, Murat, Kaan; çay ocağında temizlikçi; takım elbiseli müfettiş).
    /// Paketin malzemeleri PSX malzemesine çevrilir. Paket projede yoksa bu adım atlanır, plan kutularla kalır.
    /// Sadece Cuma 17:57 planında çalışır; eski ofis sahnesine dokunmaz.
    /// Koordinatlar plan koordinatıdır (13×9 m, büyütmeden önce); PlaniBuyut sonra hepsini yerine kaydırır.
    /// </summary>
    public static partial class SceneBuilder
    {
        const string PAKET = "Assets/PolygonalMind/LowPolyOffice";
        const string PAKET_ANIM = PAKET + "/Scenes/Demo Scene";
        const float KarakterOlcek = 0.745f;   // paket karakterleri 2.35 m geliyor → ~1.75 m

        static bool PaketVar => AssetDatabase.IsValidFolder(PAKET);

        // Paket modellerinin ön yüzü: eşyalar -z'ye, koltuk/kanepe/karakter +z'ye bakar.
        // Ön yüzü -z olan modeli d yönüne çeviren y açısı:
        const float OnDogu = -90, OnBati = 90, OnKuzey = 180, OnGuney = 0;

        // ---------- Malzeme ----------
        static void PaketDokuAyari(string yol)
        {
            if (AssetImporter.GetAtPath(yol) is TextureImporter ti && (ti.filterMode != FilterMode.Point || ti.maxTextureSize != 256 || ti.mipmapEnabled))
            {
                ti.filterMode = FilterMode.Point;
                ti.maxTextureSize = 256;   // 2048'lik atlas PSX görünümü için küçültülür
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }

        static Material DokuluPsx(string ad, string dokuYolu)
        {
            PaketDokuAyari(dokuYolu);
            return AssetUtils.VarsaYoksaKaydet($"{AssetUtils.MATERYAL}/{AssetNames.Get(ad)}.mat", () =>
            {
                var m = new Material(AssetUtils.Psx) { name = AssetNames.Get(ad) };
                m.SetColor("_Color", Color.white);
                m.SetFloat("_UseTex", 1);
                m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu));
                return m;
            });
        }

        /// <summary>Paket malzemesinin PSX karşılığı: dokuluysa paket atlası, değilse aynı renkte düz PSX malzemesi.</summary>
        static Material PaketMat(Material kaynak, bool karakter)
        {
            if (karakter || (kaynak != null && kaynak.name == "character"))
                return DokuluPsx("Paket_Karakter", $"{PAKET}/Characters/Textures/texture_01.png");
            Texture doku = kaynak != null ? kaynak.mainTexture : null;
            Color renk = kaynak != null && kaynak.HasProperty("_Color") ? kaynak.color : Color.gray;
            if (doku == null && kaynak != null)
            {
                var ayni = AssetDatabase.LoadAssetAtPath<Material>($"{PAKET}/Props/Materials/{kaynak.name}.mat");
                if (ayni != null) { doku = ayni.mainTexture; renk = ayni.color; }
            }
            if (doku != null) return DokuluPsx("Paket_Doku", $"{PAKET}/Props/Textures/texture_01.png");
            return AssetUtils.Mat("Paket_" + (kaynak != null ? kaynak.name : "Gri"), new Color(renk.r, renk.g, renk.b, 1));
        }

        // ---------- Eşya modeli ----------
        /// <summary>
        /// Paketten eşya: Props/dosya.fbx. Hedef kutuya oranını bozmadan sığdırılır, tabanı verilen noktaya oturur.
        /// carp: kutu şeklinde çarpışma eklenir.
        /// </summary>
        static GameObject PaketEsya(string dosya, Transform ebeveyn, float x, float y, float z, Vector3 hedef, float yDonus, bool carp = false)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PAKET}/Props/{dosya}.fbx");
            if (kaynak == null) { Debug.LogWarning($"[SceneBuilder] Paket modeli yok: {dosya}"); return null; }
            var go = (GameObject)Object.Instantiate(kaynak);
            go.name = dosya.Replace("mesh_", "").Replace("Mesh_", "");
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(m => PaketMat(m, false)).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0, yDonus, 0) * kaynak.transform.rotation);
            var b = Sinirlar(go);
            float s = Mathf.Min(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
            go.transform.localScale = kaynak.transform.localScale * s;
            b = Sinirlar(go);
            go.transform.position += new Vector3(x, y, z) - new Vector3(b.center.x, b.min.y, b.center.z);
            go.transform.SetParent(ebeveyn, true);
            foreach (var t in go.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            if (carp)
            {
                b = Sinirlar(go);
                var c = new GameObject("Carpisma");
                c.transform.SetParent(go.transform, false);
                c.transform.position = b.center;
                c.transform.rotation = Quaternion.identity;
                var bc = c.AddComponent<BoxCollider>();
                var ls = c.transform.lossyScale;
                bc.size = new Vector3(b.size.x / ls.x, b.size.y / ls.y, b.size.z / ls.z);
            }
            return go;
        }

        static void Sil(Transform ebeveyn, params string[] adlar)
        {
            if (ebeveyn == null) return;
            foreach (var t in ebeveyn.Cast<Transform>().Where(t => adlar.Contains(t.name)).ToList()) Object.DestroyImmediate(t.gameObject);
        }

        // ---------- Karakter ----------
        static AnimatorController PaketAnimasyon(string ad)
        {
            string yol = $"{AssetUtils.ANIMASYON}/AC_{ad.Replace(" ", "").Replace("(", "").Replace(")", "")}.controller";
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(yol);
            if (ac != null) return ac;
            AssetUtils.Klasor(AssetUtils.ANIMASYON);
            string fbx = $"{PAKET_ANIM}/{ad}.fbx";
            // Mixamo klipleri paket karakterlerinde de oynasın: insansı (Humanoid) olarak al, kökü sabitle
            if (AssetImporter.GetAtPath(fbx) is ModelImporter mi && mi.animationType != ModelImporterAnimationType.Human)
            {
                mi.animationType = ModelImporterAnimationType.Human;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                var klipler = mi.defaultClipAnimations;
                foreach (var k in klipler)
                {
                    k.loopTime = true;
                    k.lockRootRotation = k.lockRootHeightY = k.lockRootPositionXZ = true;
                    k.keepOriginalOrientation = k.keepOriginalPositionY = k.keepOriginalPositionXZ = true;
                }
                mi.clipAnimations = klipler;
                mi.SaveAndReimport();
            }
            var klip = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
            if (klip == null) return null;
            return AnimatorController.CreateAnimatorControllerAtPathWithClip(yol, klip);
        }

        /// <summary>
        /// Paket karakteri. anim verilirse (Demo Scene'deki Mixamo kliplerinden biri) oyunda o animasyonu oynar
        /// ve editörde de o pozda görünür; verilmezse kolları aşağıda, ayakta sabit poz alır.
        /// konum: oturanlar için sandalyenin tabanı, ayaktakiler için ayak hizası.
        /// </summary>
        static GameObject PaketKarakter(string dosya, Transform ebeveyn, float x, float z, float yDonus, string anim, bool carp = false)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PAKET}/Characters/{dosya}.fbx");
            if (kaynak == null) { Debug.LogWarning($"[SceneBuilder] Paket karakteri yok: {dosya}"); return null; }
            var go = (GameObject)Object.Instantiate(kaynak);
            go.name = dosya.Replace("mesh_office_", "Karakter_");
            go.transform.SetParent(ebeveyn, false);
            go.transform.SetPositionAndRotation(new Vector3(x, 0, z), Quaternion.Euler(0, yDonus, 0));
            go.transform.localScale = kaynak.transform.localScale * KarakterOlcek;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(m => PaketMat(m, true)).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                if (r is SkinnedMeshRenderer sm) sm.updateWhenOffscreen = true;
            }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            foreach (var t in go.GetComponentsInChildren<Transform>()) t.gameObject.layer = 2;   // bakış ışını içinden geçsin

            var an = go.GetComponent<Animator>();
            var kalca = an.GetBoneTransform(HumanBodyBones.Hips);
            var el = new HumanPoseHandler(an.avatar, go.transform);
            var poz = new HumanPose();
            var ac = anim != null ? PaketAnimasyon(anim) : null;
            if (ac != null)
            {
                an.runtimeAnimatorController = ac;
                an.applyRootMotion = false;
                // Editörde de oturur görünsün: klibin bir karesini kalıcı poz olarak yaz (oyunda animasyon devralır)
                AnimationMode.StartAnimationMode();
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, ac.animationClips[0], 0.5f);
                AnimationMode.EndSampling();
                el.GetHumanPose(ref poz);
                AnimationMode.StopAnimationMode();
                // Örnekleme klibin kök dönüşünü de getirir (oyunda kilitli); gövde karakterin baktığı yöne baksın
                var ileri = poz.bodyRotation * Vector3.forward;
                ileri.y = 0;
                if (ileri.sqrMagnitude > 1e-4f) poz.bodyRotation = Quaternion.Inverse(Quaternion.LookRotation(ileri.normalized, Vector3.up)) * poz.bodyRotation;
                el.SetHumanPose(ref poz);
                // Kemik olmayan çocuklar (deri mesh nesnesi) örneklemeden kaymış olabilir: yerine koy
                foreach (Transform c in go.transform)
                    if (c.GetComponent<SkinnedMeshRenderer>() != null) { c.localPosition = Vector3.zero; c.localRotation = Quaternion.identity; }
                // Oyunda animatör kalçayı kökün 7 cm önüne koyar (sandalyenin ortası); editördeki sabit poz da oraya otursun
                var hedefKalca = go.transform.position + go.transform.forward * 0.07f;
                kalca.position = new Vector3(hedefKalca.x, kalca.position.y, hedefKalca.z);
            }
            else
            {
                el.GetHumanPose(ref poz);
                for (int i = 0; i < HumanTrait.MuscleCount; i++)
                {
                    string ad = HumanTrait.MuscleName[i];
                    if (ad.Contains("Arm Down-Up")) poz.muscles[i] = -0.55f;
                    else if (ad.Contains("Forearm Stretch")) poz.muscles[i] = 0.9f;
                }
                el.SetHumanPose(ref poz);
                Object.DestroyImmediate(an);   // sabit poz: oyunda animatör T-pozuna döndürmesin
                // Modelin iskeleti kökten kayık gelebilir: kalçayı istenen noktaya getir
                var k = kalca.position;
                go.transform.position += new Vector3(x - k.x, 0, z - k.z);
                if (carp)
                {
                    var cc = go.AddComponent<CapsuleCollider>();
                    float ol = go.transform.lossyScale.y;
                    cc.height = 1.7f / ol; cc.radius = 0.25f / ol; cc.center = go.transform.InverseTransformPoint(new Vector3(x, 0.85f, z));
                }
            }
            el.Dispose();
            return go;
        }

        /// <summary>
        /// Yazma klibiyle oturan karakterin ellerini masadaki klavyeye koyar (KlavyeKollari, oyunda her kare çalışır).
        /// Klibin elleri masanın altında kalıyor; IK onları klavyenin üstüne taşır. Editördeki sabit poza da bir kez uygulanır.
        /// </summary>
        static void KlavyeyeOturt(GameObject k, Transform masa)
        {
            if (k == null || masa == null) return;
            KlavyeKollariniAyarla(k.AddComponent<KeyboardArms>(), masa);
        }

        /// <summary>
        /// Ellerin hedefini masadaki klavyenin üstüne, kolların girmeyeceği hacmi masanın tablasına göre kurar.
        /// Tabla: masanın altındaki, üstü 0,6-0,9 m'de olan en geniş çizici (lamba, monitör, sandalye bu aralığın dışında).
        /// </summary>
        static void KlavyeKollariniAyarla(KeyboardArms kk, Transform masa)
        {
            var tr = kk.transform;
            var cizici = masa.GetComponentsInChildren<Renderer>(true).Where(r => !r.transform.IsChildOf(tr) && !(r is SkinnedMeshRenderer)).ToList();
            var klavye = cizici.FirstOrDefault(r => r.name.ToLower().Contains("keyboard")) ?? cizici.FirstOrDefault(r => r.name == "Klavye");
            if (klavye == null) return;
            var b = klavye.bounds;
            var yan = tr.right;
            var orta = new Vector3(b.center.x, b.max.y + 0.035f, b.center.z) - tr.forward * 0.03f;
            kk.solYerel = tr.InverseTransformPoint(orta - yan * 0.11f);
            kk.sagYerel = tr.InverseTransformPoint(orta + yan * 0.11f);

            var tabla = cizici.Where(r => r.bounds.max.y > 0.6f && r.bounds.max.y < 0.9f).OrderByDescending(r => r.bounds.size.x * r.bounds.size.z).FirstOrDefault();
            if (tabla != null)
            {
                // Payı: yanlarda 4 cm, üstte 3 cm (el klavyenin 3,5 cm üstünde, dışarıda kalır)
                var t = tabla.bounds;
                var dunya = new Bounds();
                dunya.SetMinMax(new Vector3(t.min.x - 0.04f, 0, t.min.z - 0.04f), new Vector3(t.max.x + 0.04f, t.max.y + 0.03f, t.max.z + 0.04f));
                var yerel = new Bounds(tr.InverseTransformPoint(dunya.center), Vector3.zero);
                for (int i = 0; i < 8; i++)
                    yerel.Encapsulate(tr.InverseTransformPoint(new Vector3((i & 1) == 0 ? dunya.min.x : dunya.max.x, (i & 2) == 0 ? dunya.min.y : dunya.max.y, (i & 4) == 0 ? dunya.min.z : dunya.max.z)));
                kk.masaYerel = yerel;
            }
            if (kk.Bul()) kk.Uygula(0);
        }

        /// <summary>Masa grubundaki kutu sandalyeyi paketin ofis koltuğuyla değiştirir (çarpışması aynı kalır).</summary>
        static void KoltuklariDegistir(Transform K)
        {
            foreach (var s in K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Sandalye" && t.Find("Sirtlik") != null).ToList())
            {
                var sirt = s.Find("Sirtlik");
                float yon = sirt.position.z < s.position.z ? 0 : 180;   // sırtlık güneydeyse oturan kuzeye bakar
                var p = s.position;
                if (PaketEsya("mesh_officechair", s, p.x, 0, p.z, new Vector3(0.62f, 1.05f, 0.7f), yon) == null) continue;
                Sil(s, "Oturak", "Sirtlik", "Govde", "Taban_1", "Taban_2");
            }
        }

        /// <summary>Müfettişin kutu gövdesini takım elbiseli paket karakteriyle değiştirir; feneri yerinde kalır.</summary>
        static void MufettisGorunumu(Game oyun)
        {
            var muf = oyun.devriyeMufettis;
            if (muf == null) return;
            bool aktif = muf.gameObject.activeSelf;
            muf.gameObject.SetActive(true);
            var eski = muf.Cast<Transform>().Where(t => t.name != "Fener").ToList();
            var k = PaketKarakter("mesh_office_m_black01", muf, muf.position.x, muf.position.z, muf.eulerAngles.y, null);
            if (k != null) foreach (var t in eski) Object.DestroyImmediate(t.gameObject);
            muf.gameObject.SetActive(aktif);
        }

        // ---------- Su sebili: tek parça model boynundan ikiye bölünür ----------
        /// <summary>Gövde (sebilde kalır) ve damacana (taşınan eşyanın görüntüsü) meshleri, Art/Meshes/ altına kaydedilir.</summary>
        static (Mesh govde, Mesh damacana) SebilMeshleri()
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PAKET}/Props/mesh_waterCooler.fbx");
            var mf = kaynak != null ? kaynak.GetComponentInChildren<MeshFilter>() : null;
            if (mf == null) return (null, null);
            var src = mf.sharedMesh;
            const float boyun = 0.22f;   // modelin yerel y'sinde gövdenin bittiği, damacananın başladığı yer
            // Sadece o parçanın üçgenleri ve kullandığı köşeler (ölçü/sınır doğru çıksın diye diğer parçanın köşeleri atılır)
            Mesh Parca(string ad, bool ust) => AssetUtils.MeshKaydet(ad, () =>
            {
                var v = src.vertices; var n = src.normals; var uv = src.uv;
                var harita = new Dictionary<int, int>();
                var yv = new List<Vector3>(); var yn = new List<Vector3>(); var yuv = new List<Vector2>();
                var altlar = new List<List<int>>();
                for (int sm = 0; sm < src.subMeshCount; sm++)
                {
                    var tr = src.GetTriangles(sm);
                    var yeni = new List<int>();
                    for (int i = 0; i < tr.Length; i += 3)
                    {
                        if ((v[tr[i]].y + v[tr[i + 1]].y + v[tr[i + 2]].y) / 3 > boyun != ust) continue;
                        for (int j = 0; j < 3; j++)
                        {
                            int k = tr[i + j];
                            if (!harita.TryGetValue(k, out int y))
                            {
                                y = yv.Count; harita[k] = y;
                                yv.Add(v[k]);
                                yn.Add(n.Length > k ? n[k] : Vector3.up);
                                yuv.Add(uv.Length > k ? uv[k] : Vector2.zero);
                            }
                            yeni.Add(y);
                        }
                    }
                    altlar.Add(yeni);
                }
                var m = new Mesh();
                m.SetVertices(yv); m.SetNormals(yn); m.SetUVs(0, yuv);
                m.subMeshCount = altlar.Count;
                for (int sm = 0; sm < altlar.Count; sm++) m.SetTriangles(altlar[sm], sm);
                m.RecalculateBounds();
                return m;
            });
            return (Parca("Paket_SebilGovde", false), Parca("Paket_SebilDamacana", true));
        }

        /// <summary>Mesh'ten görünür nesne: hedef kutuya oranıyla sığar, tabanı verilen noktaya oturur.</summary>
        static GameObject MeshNesne(string ad, Transform ebeveyn, Mesh mesh, Vector3 taban, Vector3 hedef, float yDonus, Material mat)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            var r = Gorunum(go, mesh, mat);
            go.transform.rotation = Quaternion.Euler(0, yDonus, 0);
            var b = r.bounds;
            float s = Mathf.Min(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
            go.transform.localScale = Vector3.one * s;
            b = r.bounds;
            go.transform.position += taban - new Vector3(b.center.x, b.min.y, b.center.z);
            return go;
        }

        /// <summary>Cuma 17:57 planının damacanası: paketin şişesiyle (eski ofisin damacanasına dokunmaz).</summary>
        static Item DamacanaPrefabAtlas(Mesh sise)
        {
            string yol = $"{AssetUtils.PREFAB}/{AssetNames.Get("Damacana_Atlas")}.prefab";
            var mevcut = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (mevcut != null) return mevcut.GetComponent<Item>();
            var t = ItemTypes.T["damacana"];
            var go = new GameObject("Damacana_Atlas");
            go.AddComponent<BoxCollider>().size = t.yari * 2;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = t.kutle;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Item>().tip = "damacana";
            MeshNesne("Model", go.transform, sise, new Vector3(0, -t.yari.y, 0), t.yari * 2, 0, DokuluPsx("Paket_Doku", $"{PAKET}/Props/Textures/texture_01.png"));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, yol);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Item>();
        }

        /// <summary>Kutu sebili paketin sebiliyle, sahnedeki damacanayı paketin şişesiyle değiştirir (etkileşim ve çarpışma aynı).</summary>
        static void SebilDegistir(Transform cay, Transform K, Game oyun)
        {
            var sebil = cay != null ? cay.Find("Sebil") : null;
            if (sebil == null) return;
            var (govde, sise) = SebilMeshleri();
            if (govde == null) return;
            var mat = DokuluPsx("Paket_Doku", $"{PAKET}/Props/Textures/texture_01.png");
            var kutu = sebil.Find("Govde");
            var p = sebil.position;
            MeshNesne("SebilModeli", sebil, govde, new Vector3(p.x, 0, p.z), new Vector3(0.5f, 1.0f, 0.5f), OnDogu, mat);
            if (kutu != null && kutu.GetComponent<MeshRenderer>() is MeshRenderer mr) Object.DestroyImmediate(mr);   // çarpışma kutusu kalır
            Sil(sebil, "Musluk_Soguk", "Musluk_Sicak");

            var yeni = DamacanaPrefabAtlas(sise);
            var esyalar = K.Find("Esyalar");
            if (esyalar != null)
                foreach (var e in esyalar.GetComponentsInChildren<Item>().Where(e => e.tip == "damacana").ToList())
                {
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(yeni.gameObject, esyalar);
                    go.transform.SetPositionAndRotation(e.transform.position, e.transform.rotation);
                    go.transform.SetSiblingIndex(e.transform.GetSiblingIndex());
                    Object.DestroyImmediate(e.gameObject);
                }
            oyun.damacanaPrefab = yeni;
        }

        // ================================================================
        static void PaketAtlas(Transform K, Game oyun)
        {
            if (!PaketVar) { Debug.Log("[SceneBuilder] Low Poly Office Pack yok; plan kutularla kuruldu."); return; }
            var ofis = K.Find("AcikOfis");
            var ceo = K.Find("CEO_Odasi");
            var cay = K.Find("CayOcagi");
            var arsiv = K.Find("Arsiv");
            var sunucu = K.Find("SunucuOdasi");

            KoltuklariDegistir(K);

            // ---- CEO odası: kasa, kanepe, askılık, masa vantilatörü, saksı ----
            var kasa = ceo.Find("Kasa");
            if (kasa != null && PaketEsya("mesh_safebox_01", kasa, 0.4f, 0, 8.5f, new Vector3(0.62f, 1.25f, 0.62f), OnDogu, true) != null)
                Sil(kasa, "Govde", "Kadran");
            if (PaketEsya("mesh_sofa", ceo, 3.06f, 0, 7.85f, new Vector3(0.7f, 1.0f, 1.75f), -90, true) != null)
                Sil(ceo, "MisafirKoltugu");
            PaketEsya("mesh_coatrack_01", ceo, 0.35f, 0, 7.45f, new Vector3(0.5f, 1.85f, 0.5f), 0, true);
            var ceoMasa = ceo.Find("Masa_CEO");
            if (ceoMasa != null) PaketEsya("mesh_fan", ceoMasa, 2.35f, 0.76f, 7.45f, new Vector3(0.3f, 0.34f, 0.25f), OnKuzey);
            PaketEsya("mesh_plant_a_01", ceo, 0.3f, 0, 6.05f, new Vector3(0.4f, 0.9f, 0.4f), 0, true);

            // ---- Çay ocağı: mikrodalga, ecza dolabı, ıslak zemin uyarısı, temizlikçi ----
            PaketEsya("mesh_microwave", cay, 0.3f, 0.9f, 3.1f, new Vector3(0.45f, 0.3f, 0.5f), OnDogu);
            PaketEsya("mesh_aidKit", cay, 3.38f, 1.25f, 0.9f, new Vector3(0.12f, 0.3f, 0.42f), OnBati);
            PaketEsya("mesh_caution_wetfloor", cay, 2.0f, 0, 0.9f, new Vector3(0.4f, 0.85f, 0.4f), 30, true);
            PaketEsya("mesh_cleaning_cube", cay, 1.45f, 0, 0.75f, new Vector3(0.4f, 0.35f, 0.5f), 70, true);
            PaketKarakter("mesh_office_f_cleaning01", cay, 1.65f, 1.3f, -90, null, true);
            SebilDegistir(cay, K, oyun);

            // ---- Açık ofis: duvar saati, yangın alarmı ve dolabı, saksı, çöp kovası, masa eşyaları, meslektaşlar ----
            if (PaketEsya("mesh_clock 1", ofis, 4.3f, 1.82f, 8.955f, new Vector3(0.4f, 0.4f, 0.07f), OnGuney) != null)
                Sil(ofis, "DuvarSaati", "SaatKadrani");
            PaketEsya("mesh_firealarm", ofis, 9.35f, 1.2f, 3.9f, new Vector3(0.18f, 0.42f, 0.34f), OnBati);
            PaketEsya("mesh_fireHose", ofis, 3.71f, 0.7f, 0.9f, new Vector3(0.3f, 0.75f, 0.75f), OnDogu);
            PaketEsya("mesh_bin_01", ofis, 7.55f, 0, 4.85f, new Vector3(0.34f, 0.45f, 0.34f), 0, true);
            PaketEsya("mesh_printer_01", ofis, 4.12f, 0, 8.45f, new Vector3(1.0f, 1.34f, 1.0f), OnGuney, true);   // fotokopi, saatin altında
            var bitki = ofis.Find("Bitki");
            if (bitki != null && PaketEsya("mesh_plant_b_01", bitki, 9.05f, 0, 0.45f, new Vector3(0.6f, 1.6f, 0.6f), 0, true) != null)
                foreach (var t in bitki.Cast<Transform>().Where(t => t.name == "Saksi" || t.name == "Yaprak").ToList()) Object.DestroyImmediate(t.gameObject);

            var selin = ofis.Find("Masa_Selin_PR");
            var murat = ofis.Find("Masa_Murat_Muhasebe");
            var kaan = ofis.Find("Masa_Kaan_Stajyer");
            if (selin != null)
            {
                PaketEsya("mesh_phone_01", selin, 5.6f, 0.76f, 7.38f, new Vector3(0.22f, 0.17f, 0.17f), OnGuney);
                KlavyeyeOturt(PaketKarakter("mesh_office_f_marketing01", selin, 5.0f, 6.77f, 0, "Typing"), selin);
            }
            if (murat != null)
            {
                PaketEsya("mesh_flexo", murat, 8.5f, 0.76f, 7.7f, new Vector3(0.27f, 0.35f, 0.45f), OnGuney);
                PaketEsya("Mesh_Stapler", murat, 7.55f, 0.76f, 7.25f, new Vector3(0.14f, 0.07f, 0.05f), 20);
                KlavyeyeOturt(PaketKarakter("mesh_office_m_accountant01", murat, 8.0f, 6.77f, 0, "Typing"), murat);
            }
            if (kaan != null) KlavyeyeOturt(PaketKarakter("mesh_office_m_intern01", kaan, 5.0f, 2.43f, 180, "Typing"), kaan);

            // ---- Arşiv: çöp kovası, yangın tüpü, kâğıt kolileri ----
            if (PaketEsya("mesh_bin_01", arsiv, 9.85f, 0, 3.5f, new Vector3(0.34f, 0.45f, 0.34f), 0, true) != null)
                Sil(arsiv, "CopKovasi");
            PaketEsya("mesh_extinguisher_01", arsiv, 9.72f, 0.55f, 1.1f, new Vector3(0.3f, 0.8f, 0.45f), OnDogu);
            PaketEsya("mesh_paperbox", arsiv, 10.0f, 0, 0.75f, new Vector3(0.45f, 0.3f, 0.38f), 10, true);
            PaketEsya("mesh_paperbox", arsiv, 10.02f, 0.3f, 0.73f, new Vector3(0.45f, 0.3f, 0.38f), -8);

            // ---- Sunucu odası: alet çantası ----
            PaketEsya("mesh_toolbox", sunucu, 10.9f, 0, 8.55f, new Vector3(0.5f, 0.38f, 0.32f), 20, true);

            // ---- Müfettiş: takım elbiseli paket karakteri ----
            MufettisGorunumu(oyun);
        }
    }
}
