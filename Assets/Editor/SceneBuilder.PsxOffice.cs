using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// "PSX style office pack" (valsekamerplant, itch.io, CC0) ile Cuma 17:57 planının mobilyası:
    /// masalar, koltuklar, CRT monitör/kasa/klavye, telefon, sebil + damacana, kupalar, saat, kanepe, kitaplık,
    /// dosya dolapları, kahve otomatı, masa lambası, kâğıt yığınları. Dokular paketin kendi PSX dokuları.
    /// Oyunun kullandığı her şey (çarpışmalar, etkileşim alanları, ekranlar, klavye ve ahize dönüşleri) yerinde kalır,
    /// sadece görüntü değişir. Paket yoksa adım atlanır. Sadece Cuma 17:57 planında çalışır.
    /// Paketteki modellerin ön yüzü +z'dir; masa ve koltuk modelleri tersine bakar (masada oturulan taraf +z, koltuğun önü -z).
    /// Koordinatlar plan koordinatı (büyütmeden önce).
    /// </summary>
    public static partial class SceneBuilder
    {
        const string PSX_OFIS = "Assets/PSXOffice";
        static bool PsxOfisVar => AssetDatabase.IsValidFolder(PSX_OFIS);

        // Ön yüzü +z olan modeli d yönüne çeviren y açısı
        const float YuzKuzey = 0, YuzGuney = 180, YuzDogu = 90, YuzBati = -90;

        static Material PsxOfisMat(Material kaynak)
        {
            var doku = kaynak != null ? kaynak.mainTexture : null;
            if (doku == null) return AssetUtils.Mat("PsxOfis_Gri", new Color(0.5f, 0.5f, 0.5f));
            return DokuluPsx("PsxOfis_" + doku.name, AssetDatabase.GetAssetPath(doku));
        }

        /// <summary>
        /// Paketten model: PSXOffice/dosya.fbx. Hedef kutuya oranıyla sığar (tam = true: kutuyu birebir doldurur),
        /// tabanı (x, y, z) noktasına oturur. carp: kutu çarpışma eklenir.
        /// </summary>
        static GameObject PsxEsya(string dosya, Transform ebeveyn, float x, float y, float z, Vector3 hedef, float yDonus, bool carp = false, bool tam = false)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PSX_OFIS}/{dosya}.fbx");
            if (kaynak == null) { Debug.LogWarning($"[SceneBuilder] PSX ofis modeli yok: {dosya}"); return null; }
            var go = (GameObject)Object.Instantiate(kaynak);
            go.name = "Psx_" + System.IO.Path.GetFileName(dosya);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Select(PsxOfisMat).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0, yDonus, 0) * kaynak.transform.rotation);
            var b = Sinirlar(go);
            var ls = kaynak.transform.localScale;
            if (tam)
            {
                // Dünya eksenlerinde birebir doldur (masa: plan ölçüsü ve 76 cm yükseklik)
                var olc = new Vector3(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
                // Modelin yerel eksenleri dünya eksenleriyle örtüşür (90° katları); ölçek bileşenlerini eşle
                var m = go.transform.rotation;
                Vector3 ax = m * Vector3.right, ay = m * Vector3.up, az = m * Vector3.forward;
                float Bil(Vector3 a) => Mathf.Abs(a.x) > 0.5f ? olc.x : Mathf.Abs(a.y) > 0.5f ? olc.y : olc.z;
                go.transform.localScale = new Vector3(ls.x * Bil(ax), ls.y * Bil(ay), ls.z * Bil(az));
            }
            else
            {
                float s = Mathf.Min(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
                go.transform.localScale = ls * s;
            }
            b = Sinirlar(go);
            go.transform.position += new Vector3(x, y, z) - new Vector3(b.center.x, b.min.y, b.center.z);
            go.transform.SetParent(ebeveyn, true);
            foreach (var t in go.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            if (carp)
            {
                b = Sinirlar(go);
                var c = new GameObject("Carpisma");
                c.transform.SetParent(go.transform, false);
                c.transform.SetPositionAndRotation(b.center, Quaternion.identity);
                var olc = c.transform.lossyScale;
                c.AddComponent<BoxCollider>().size = new Vector3(Mathf.Abs(b.size.x / olc.x), Mathf.Abs(b.size.y / olc.y), Mathf.Abs(b.size.z / olc.z));
            }
            return go;
        }

        /// <summary>Kutunun görüntüsünü siler; çarpışması (varsa) kalır.</summary>
        static void GorunumSil(Transform t)
        {
            if (t == null) return;
            if (t.GetComponent<Collider>() == null) { Object.DestroyImmediate(t.gameObject); return; }
            if (t.GetComponent<MeshRenderer>() is MeshRenderer mr) Object.DestroyImmediate(mr);
            if (t.GetComponent<MeshFilter>() is MeshFilter mf) Object.DestroyImmediate(mf);
        }

        /// <summary>
        /// Kutuya dokulu malzeme verir; UV'ler kutunun gerçek ölçüsüne göre (karo metrede bir tekrar) yeniden yazılır,
        /// böylece uzun tezgahta doku uzamaz. Mesh sahneye gömülür.
        /// </summary>
        static void DokuluKutu(Transform t, Material m, float karo)
        {
            var mf = t.GetComponent<MeshFilter>();
            var mr = t.GetComponent<MeshRenderer>();
            if (mf == null || mr == null || mf.sharedMesh == null) return;
            var mesh = Object.Instantiate(mf.sharedMesh);
            mesh.name = t.name + "_Dokulu";
            var s = t.lossyScale;
            var v = mesh.vertices;
            var n = mesh.normals;
            var uv = new Vector2[v.Length];
            var renk = new Color[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var a = Vector3.Scale(v[i], s);
                var nn = n[i];
                uv[i] = (Mathf.Abs(nn.x) > 0.5f ? new Vector2(a.z, a.y) : Mathf.Abs(nn.y) > 0.5f ? new Vector2(a.x, a.z) : new Vector2(a.x, a.y)) / karo;
                renk[i] = Color.white;
            }
            mesh.uv = uv;
            mesh.colors = renk;
            mf.sharedMesh = mesh;
            mr.sharedMaterial = m;
        }

        /// <summary>16×19 piksellik hesap makinesi dokusu (koyu gövde, yeşil ekran, gri tuşlar); yoksa üretilir.</summary>
        static string HesapMakinesiDokusu()
        {
            string yol = $"{AssetUtils.DOKU}/{AssetNames.Get("HesapMakinesi")}.png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(yol) != null) return yol;
            AssetUtils.Klasor(AssetUtils.DOKU);
            const int g = 16, y = 19;
            var d = new Texture2D(g, y, TextureFormat.RGBA32, false);
            var govde = new Color(0.18f, 0.18f, 0.2f);
            var ekran = new Color(0.55f, 0.66f, 0.45f);
            var tus = new Color(0.62f, 0.62f, 0.6f);
            var turuncu = new Color(0.85f, 0.45f, 0.15f);
            for (int j = 0; j < y; j++)
                for (int i = 0; i < g; i++)
                {
                    var c = govde;
                    if (j >= 13 && j <= 17 && i >= 2 && i <= 13) c = ekran;                       // üstte ekran
                    else if (j >= 1 && j <= 11 && i >= 1 && i <= 15)
                    {
                        int ti = (i - 1) % 4, tj = (j - 1) % 3;                                  // 4×4 tuş ızgarası
                        if (ti < 3 && tj < 2) c = (i - 1) / 4 == 3 ? turuncu : tus;
                    }
                    d.SetPixel(i, j, c);
                }
            System.IO.File.WriteAllBytes(yol, d.EncodeToPNG());
            Object.DestroyImmediate(d);
            AssetDatabase.ImportAsset(yol);
            if (AssetImporter.GetAtPath(yol) is TextureImporter ti2)
            {
                ti2.wrapMode = TextureWrapMode.Clamp;
                ti2.npotScale = TextureImporterNPOTScale.None;
                ti2.SaveAndReimport();
            }
            return yol;
        }

        // ---------- Arşiv rafları: Enes'in modülü (Art/Models/Archive.fbx, 1.4 × 0.5 × 2.0 m; eksen dönüşümünden sonra ön yüzü -z) ----------
        const string RafDoku = AssetUtils.DOKU + "/Atlas/T_Folder_Shelf.png";

        /// <summary>
        /// Ekibin FBX'lerinde Blender malzemelerini PSX malzemelerine bağlar (Project'te sürükleyip bırakınca da dokulu görünsün);
        /// FBX'teki kamera ve ışık alınmaz.
        /// </summary>
        static void EkipModelAyari(string dosya)
        {
            string yol = $"{AssetUtils.MODEL}/{AssetNames.Get(dosya)}.fbx";
            if (!(AssetImporter.GetAtPath(yol) is ModelImporter imp)) return;
            bool degisti = false;
            if (imp.importCameras || imp.importLights) { imp.importCameras = false; imp.importLights = false; degisti = true; }
            if (!imp.bakeAxisConversion) { imp.bakeAxisConversion = true; degisti = true; }
            var harita = imp.GetExternalObjectMap();
            foreach (var m in AssetDatabase.LoadAllAssetsAtPath(yol).OfType<Material>().ToList())
            {
                var hedef = ModelMat(m.name);
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), m.name);
                if (harita.TryGetValue(id, out var mevcut) && mevcut == hedef) continue;
                imp.AddRemap(id, hedef);
                degisti = true;
            }
            if (degisti) imp.SaveAndReimport();
        }

        /// <summary>
        /// Büyütmeden SONRA çalışır: kutu rafların (Raf_Dogu, Raf_Guney) yerini raf modülleri doldurur.
        /// Her raf boyuna göre tam sayıda modüle bölünür, modüller aradaki boşluk kalmayacak kadar esnetilir.
        /// Kutu rafın çarpışması yerinde kalır, görüntüsü ve üstündeki kutu klasörler kalkar.
        /// </summary>
        static void ArsivRaflari(Transform K)
        {
            var arsiv = K.Find("Arsiv");
            if (arsiv == null || AssetDatabase.LoadAssetAtPath<GameObject>($"{AssetUtils.MODEL}/{AssetNames.Get("Arsiv")}.fbx") == null) return;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(RafDoku) != null) PaketDokuAyari(RafDoku);
            foreach (var d in new[] { "Arsiv", "DosyaKutusu", "KagitOgutucu" }) EkipModelAyari(d);

            bool yerlesti = false;
            foreach (var (ad, yon) in new[] { ("Raf_Dogu", 90f), ("Raf_Guney", 180f) })
            {
                var raf = arsiv.Find(ad);
                if (raf == null || raf.GetComponent<Renderer>() == null) continue;
                var b = raf.GetComponent<Renderer>().bounds;
                bool zBoyu = b.size.z > b.size.x;            // raf hangi eksende uzanıyor
                float boy = zBoyu ? b.size.z : b.size.x;
                float derin = zBoyu ? b.size.x : b.size.z;
                int n = Mathf.Max(1, Mathf.RoundToInt(boy / 1.4f));
                float en = boy / n;
                for (int i = 0; i < n; i++)
                {
                    float t = -boy / 2 + en * (i + 0.5f);
                    var taban = new Vector3(b.center.x + (zBoyu ? 0 : t), b.min.y, b.center.z + (zBoyu ? t : 0));
                    var go = Model("Arsiv", arsiv, taban, new Vector3(1, 1, 1), yon);
                    if (go == null) continue;
                    go.name = $"RafModulu_{ad.Substring(4)}_{i + 1}";
                    TamSigdir(go, zBoyu ? new Vector3(derin, b.size.y, en) : new Vector3(en, b.size.y, derin), taban);
                    foreach (var tr in go.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(tr.gameObject, StaticEditorFlags.BatchingStatic);
                    yerlesti = true;
                }
                if (yerlesti) GorunumSil(raf);
            }
            if (yerlesti)
                foreach (var k in arsiv.Cast<Transform>().Where(t => t.name == "Klasor").ToList()) Object.DestroyImmediate(k.gameObject);
        }

        /// <summary>Modeli dünya eksenlerindeki hedef ölçüye birebir esnetir (dönüşü 90° katı olmalı), tabanı noktaya oturur.</summary>
        static void TamSigdir(GameObject go, Vector3 hedef, Vector3 taban)
        {
            var b = Sinirlar(go);
            var olc = new Vector3(hedef.x / Mathf.Max(0.001f, b.size.x), hedef.y / Mathf.Max(0.001f, b.size.y), hedef.z / Mathf.Max(0.001f, b.size.z));
            var m = go.transform.rotation;
            Vector3 ax = m * Vector3.right, ay = m * Vector3.up, az = m * Vector3.forward;
            float Bil(Vector3 a) => Mathf.Abs(a.x) > 0.5f ? olc.x : Mathf.Abs(a.y) > 0.5f ? olc.y : olc.z;
            var ls = go.transform.localScale;
            go.transform.localScale = new Vector3(ls.x * Bil(ax), ls.y * Bil(ay), ls.z * Bil(az));
            b = Sinirlar(go);
            go.transform.position += taban - new Vector3(b.center.x, b.min.y, b.center.z);
        }

        static Transform Bul(Transform kok, string ad) => kok == null ? null : kok.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == ad);

        /// <summary>Taşınabilir eşya prefabı, görüntüsü paketten (eski ofisin prefablarına dokunmaz).</summary>
        static Item PsxEsyaPrefab(string ad, string tip, string dosya, float yDonus)
        {
            string yol = $"{AssetUtils.PREFAB}/{AssetNames.Get(ad)}.prefab";
            var mevcut = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (mevcut != null) return mevcut.GetComponent<Item>();
            var t = ItemTypes.T[tip];
            var go = new GameObject(ad);
            go.AddComponent<BoxCollider>().size = t.yari * 2;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = t.kutle;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Item>().tip = tip;
            if (PsxEsya(dosya, go.transform, 0, -t.yari.y, 0, t.yari * 2, yDonus) is GameObject m)
                foreach (var tr in m.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(tr.gameObject, 0);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, yol);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<Item>();
        }

        /// <summary>Esyalar altında prefabı eskiPrefabAdi olan örnekleri yenisiyle değiştirir (konum/dönüş aynı, y kaydırılabilir).</summary>
        static void EsyaDegistir(Transform esyalar, System.Func<Item, bool> secici, Item yeni, float yKayma = 0)
        {
            if (esyalar == null || yeni == null) return;
            foreach (var e in esyalar.GetComponentsInChildren<Item>().Where(secici).ToList())
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(yeni.gameObject, esyalar);
                go.transform.SetPositionAndRotation(e.transform.position + Vector3.up * yKayma, e.transform.rotation);
                go.transform.SetSiblingIndex(e.transform.GetSiblingIndex());
                // Konum prefab örneğinde değişiklik olarak kalsın (prefab sonradan kaydedilirse sıfırlanmasın)
                PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
                Object.DestroyImmediate(e.gameObject);
            }
        }

        // ---------- Masa grubu ----------
        static readonly Dictionary<string, (string masa, string koltuk)> masaModelleri = new Dictionary<string, (string, string)>
        {
            ["Masa_Senin"] = ("desks/desk1", "chairs/office_chair_black"),
            ["Masa_CEO"] = ("desks/desk1_alt3", "chairs/office_chair_fancy"),
            ["Masa_Selin_PR"] = ("desks/desk2", "chairs/office_chair_blue"),
            ["Masa_Murat_Muhasebe"] = ("desks/desk2_alt2", "chairs/office_chair_grey"),
            ["Masa_Kaan_Stajyer"] = ("desks/desk2_weathered", "chairs/office_chair_orange"),
            ["Masa_Asistan_Bos"] = ("desks/desk1_weathered", "chairs/office_chair_grey_alt"),
        };

        static void PsxMasa(Transform masa)
        {
            if (masaModelleri.TryGetValue(masa.name, out var m)) PsxMasa(masa, m);
        }

        /// <summary>Masa grubunun görüntüsü paketten (eski ofisin masaları da: Ayak_1.., MonitorAyagi).</summary>
        static void PsxMasa(Transform masa, (string masa, string koltuk) m)
        {
            var tabla = masa.Find("Tabla");
            var sandalye = masa.Find("Sandalye");
            if (tabla == null) return;
            var tb = tabla.GetComponent<Renderer>().bounds;
            bool guneyde = sandalye == null || sandalye.position.z < tb.center.z;   // oturan güneyde → kuzeye bakar
            float yuz = guneyde ? YuzKuzey : YuzGuney;
            // Masa: oturulan taraf (modelde +z) sandalyeye baksın
            if (PsxEsya(m.masa, masa, tb.center.x, 0, tb.center.z, new Vector3(tb.size.x, 0.76f, tb.size.z), guneyde ? 180 : 0, false, true) != null)
                foreach (var t in masa.Cast<Transform>().Where(t => t.name == "Tabla" || t.name == "Ayak" || t.name.StartsWith("Ayak_") || t.name == "OnPanel").ToList()) Object.DestroyImmediate(t.gameObject);
            // Koltuk: önceki adımın koltuğunu (veya kutu sandalyeyi) paketinkiyle değiştir
            if (sandalye != null)
            {
                var p = sandalye.position;
                // Koltuk modelinin önü -z: oturan masaya baksın
                if (PsxEsya(m.koltuk, sandalye, p.x, 0, p.z, new Vector3(0.72f, 1.05f, 0.75f), yuz + 180) != null)
                    foreach (var t in sandalye.Cast<Transform>().Where(t => t.name == "officechair" || t.name == "Oturak" || t.name == "Sirtlik" || t.name == "Govde" || t.name.StartsWith("Taban_")).ToList())
                        Object.DestroyImmediate(t.gameObject);
            }
            // Bilgisayar: CRT monitör, kasa, klavye (ekran ve klavyenin kendisi oyunda kullanılır, yerinde kalır)
            foreach (var pc in masa.Cast<Transform>().Where(t => t.name == "Bilgisayar").ToList())
            {
                var mon = pc.Find("Monitor");
                if (mon != null)
                {
                    var b = mon.GetComponent<Renderer>().bounds;
                    if (PsxEsya("computers/computer_monitor", pc, b.center.x, b.min.y, b.center.z, new Vector3(0.46f, 0.44f, 0.36f), yuz + 180) != null)
                    { Object.DestroyImmediate(mon.gameObject); Sil(pc, "MonitorArkasi", "MonitorAyagi"); }
                }
                var kasa = pc.Find("Kasa");
                if (kasa != null)
                {
                    var b = kasa.GetComponent<Renderer>().bounds;
                    if (PsxEsya("computers/computer_tower", pc, b.center.x, b.min.y, b.center.z, new Vector3(0.2f, 0.42f, 0.42f), yuz + 180) != null)
                        Object.DestroyImmediate(kasa.gameObject);
                }
                var klavye = pc.Find("Klavye");
                if (klavye != null && klavye.GetComponent<MeshRenderer>() != null)
                {
                    var b = klavye.GetComponent<Renderer>().bounds;
                    Object.DestroyImmediate(klavye.GetComponent<MeshRenderer>());
                    Object.DestroyImmediate(klavye.GetComponent<MeshFilter>());
                    klavye.localScale = Vector3.one;
                    // Kutu klavye tablaya yarı gömülüydü; model tablanın üstüne oturur
                    PsxEsya("computers/computer_keyboard", klavye, b.center.x, Mathf.Max(b.min.y, tb.max.y), b.center.z, new Vector3(0.44f, 0.04f, 0.16f), yuz + 180);
                }
            }
        }

        // ================================================================
        static void PsxOfisAtlas(Transform K, Game oyun)
        {
            if (!PsxOfisVar) { Debug.Log("[SceneBuilder] PSX ofis paketi yok; önceki görünüm kaldı."); return; }
            var ofis = K.Find("AcikOfis");
            var ceo = K.Find("CEO_Odasi");
            var cay = K.Find("CayOcagi");
            var arsiv = K.Find("Arsiv");
            var esyalar = K.Find("Esyalar");

            // ---- Masalar, koltuklar, bilgisayarlar ----
            foreach (var masa in K.GetComponentsInChildren<Transform>(true).Where(t => masaModelleri.ContainsKey(t.name)).ToList()) PsxMasa(masa);

            // ---- Senin masan: geri alım terminali, kırmızı telefon, kâğıt yığını ----
            var senin = ofis.Find("Masa_Senin");
            var terminal = senin != null ? senin.Find("Terminal") : null;
            if (terminal != null && terminal.Find("Monitor") is Transform tm)
            {
                var b = tm.GetComponent<Renderer>().bounds;
                if (PsxEsya("computers/computer_monitor", terminal, b.center.x, b.min.y, b.center.z, new Vector3(0.52f, 0.46f, 0.36f), YuzGuney) != null)
                    Object.DestroyImmediate(tm.gameObject);
            }
            var ahize = Bul(senin, "Ahize");
            if (ahize != null)
            {
                var p = ahize.position;
                if (PsxEsya("extras/desk_phone_with_cable", ahize, p.x, 0.76f, p.z, new Vector3(0.32f, 0.1f, 0.33f), YuzGuney) != null)
                    foreach (var t in ahize.Cast<Transform>().Where(t => t.name.StartsWith("SM_") || t.name == "Govde" || t.name == "Tuslar").ToList()) Object.DestroyImmediate(t.gameObject);
            }
            foreach (var y in K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "KagitYigini").ToList())
            {
                var b = y.GetComponent<Renderer>().bounds;
                bool yatay = b.size.x > b.size.z;
                if (PsxEsya("stationary/paper_stack_large", y.parent, b.center.x, b.min.y, b.center.z, yatay ? new Vector3(b.size.x, 0.12f, b.size.z) : new Vector3(b.size.x, 0.08f, b.size.z), yatay ? 90 : 0) != null)
                    Object.DestroyImmediate(y.gameObject);
            }

            // ---- Meslektaşların masa eşyaları ----
            var selin = ofis.Find("Masa_Selin_PR");
            if (selin != null && selin.Find("phone_01") is Transform tel1 && PsxEsya("extras/desk_phone", selin, 5.6f, 0.76f, 7.38f, new Vector3(0.26f, 0.08f, 0.26f), YuzGuney) != null)
                Object.DestroyImmediate(tel1.gameObject);
            var murat = ofis.Find("Masa_Murat_Muhasebe");
            if (murat != null && murat.Find("flexo") is Transform lamba && PsxEsya("extras/square_desklamp", murat, 8.5f, 0.76f, 7.7f, new Vector3(0.22f, 0.38f, 0.34f), YuzGuney) != null)
                Object.DestroyImmediate(lamba.gameObject);
            if (murat != null && murat.Find("HesapMakinesi") is Transform hm && hm.GetComponent<MeshRenderer>() is MeshRenderer hmr)
                hmr.sharedMaterial = DokuluPsx("PsxOfis_HesapMakinesi", HesapMakinesiDokusu());
            var kaan = ofis.Find("Masa_Kaan_Stajyer");
            if (kaan != null) PsxEsya("extras/circular_desklamp", kaan, 4.55f, 0.76f, 1.45f, new Vector3(0.2f, 0.38f, 0.34f), YuzKuzey);

            // ---- Duvar saati ----
            if (ofis.Find("clock 1") is Transform saat && PsxEsya("extras/wall_clock", ofis, 4.3f, 1.82f, 8.975f, new Vector3(0.42f, 0.42f, 0.04f), YuzGuney) != null)
                Object.DestroyImmediate(saat.gameObject);

            // ---- CEO odası: deri masa ve koltuk (yukarıda), CRT, kanepe, kitaplık ----
            if (ceo.Find("CEO_Monitor") is Transform cm)
            {
                // Masanın çocuğu olur ki harita büyürken masayla birlikte kaysın
                var b = cm.GetComponent<Renderer>().bounds;
                var ceoMasa = ceo.Find("Masa_CEO");
                float mz = b.center.z;
                if (ceoMasa != null && Bul(ceoMasa, "Psx_desk1_alt3") is Transform cd)
                {
                    var db = Sinirlar(cd.gameObject);
                    mz = Mathf.Clamp(mz, db.min.z + 0.24f, db.max.z - 0.24f);
                }
                if (PsxEsya("computers/computer_monitor", ceoMasa != null ? ceoMasa : ceo, b.center.x, b.min.y, mz, new Vector3(0.46f, 0.44f, 0.42f), YuzKuzey) != null)
                    Object.DestroyImmediate(cm.gameObject);
            }
            if (ceo.Find("sofa") is Transform kanepe && PsxEsya("couches/couch_pattern", ceo, 3.06f, 0, 7.85f, new Vector3(0.75f, 1.0f, 1.8f), YuzBati, true) != null)
                Object.DestroyImmediate(kanepe.gameObject);
            PsxEsya("book_things/book_case_with_back", ceo, 1.75f, 0, 8.78f, new Vector3(1.6f, 2.0f, 0.42f), YuzGuney, true);

            // ---- Çay ocağı: sebil + damacana, kahve otomatı ----
            var sebil = cay.Find("Sebil");
            if (sebil != null)
            {
                const float boy = 1.15f;   // sebilin üstü (damacana buraya oturur)
                var p = sebil.position;
                if (PsxEsya("extras/water_cooler", sebil, p.x, 0, p.z, new Vector3(0.45f, boy, 0.5f), YuzDogu) != null)
                {
                    foreach (var t in sebil.Cast<Transform>().Where(t => t.name == "SebilModeli" || t.name.StartsWith("Musluk")).ToList()) Object.DestroyImmediate(t.gameObject);
                    if (sebil.Find("Govde") is Transform g)
                    {
                        GorunumSil(g);
                        g.localScale = new Vector3(g.localScale.x, boy, g.localScale.z);
                        g.position = new Vector3(g.position.x, boy / 2, g.position.z);
                    }
                    if (sebil.Find("SebilUstu") is Transform u) u.position = new Vector3(u.position.x, boy, u.position.z);
                    var sise = PsxEsyaPrefab("Damacana_PSX", "damacana", "extras/water_cooler_bottle", 0);
                    EsyaDegistir(esyalar, e => e.tip == "damacana", sise, boy - 1.0f);
                    oyun.damacanaPrefab = sise;
                }
            }
            PsxEsya("extras/coffee_machine", cay, 2.9f, 0, 0.62f, new Vector3(1.0f, 1.8f, 1.0f), YuzKuzey, true);
            // Tezgah: maun kaplama (doku metreye göre döşenir); kahve otomatı geldiği için küçük kutu makine kalkar
            var maun = DokuluPsx("PsxOfis_Maun", $"{PSX_OFIS}/textures/mahogony-table.png");
            if (cay.Find("Tezgah") is Transform tezgah) DokuluKutu(tezgah, maun, 0.6f);
            if (cay.Find("KahveMakinesi") is Transform km) Object.DestroyImmediate(km.gameObject);
            // Çay masası: paketin kare toplantı masası (çarpışma kutusu yerinde kalır)
            if (cay.Find("Masa_Cay") is Transform mc)
            {
                var b = mc.GetComponent<Renderer>().bounds;
                if (PsxEsya("desks/conference_desk_squared", mc, b.center.x, 0, b.center.z, new Vector3(b.size.x, b.size.y, b.size.z), YuzKuzey, false, true) != null)
                    GorunumSil(mc);
            }

            // ---- Arşiv: dosya dolapları ----
            var dolap = arsiv.Find("DosyaDolabi");
            if (dolap != null && PsxEsya("file_cabinets/file_cabinet_smaller", dolap, 11.05f, 0, 4.1f, new Vector3(0.55f, 1.0f, 0.6f), YuzGuney, true) != null)
                foreach (var t in dolap.Cast<Transform>().Where(t => t.name == "Govde" || t.name == "Cekmece").ToList()) Object.DestroyImmediate(t.gameObject);
            PsxEsya("file_cabinets/file_cabinet_small", arsiv, 11.75f, 0, 4.17f, new Vector3(0.5f, 1.45f, 0.55f), YuzGuney, true);
            PsxEsya("file_cabinets/file_cabinet_smallest", arsiv, 12.25f, 0, 4.17f, new Vector3(0.5f, 0.75f, 0.55f), YuzGuney, true);

            // ---- Kupalar: paketin kupaları ----
            var kupalar = new[] { ("Kupa_Beyaz", "extras/mug"), ("Kupa_Kirmizi", "extras/mug_alt"), ("Kupa_Mavi", "extras/mug_alt2"), ("Kupa_Sari", "extras/mug_alt3") };
            foreach (var (ad, dosya) in kupalar)
            {
                var yeni = PsxEsyaPrefab(ad + "_PSX", "kupa", dosya, 0);
                EsyaDegistir(esyalar, e => e.tip == "kupa" && e.name.StartsWith(ad), yeni);
            }
        }
    }
}
