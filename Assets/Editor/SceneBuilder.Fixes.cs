using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BorsaciPanigi.EditorTools
{
    /// <summary>
    /// Yeni modellerle geri gelen görüntü sorunlarının düzeltmeleri: ekran yüzeyi CRT camıyla aynı düzlemde,
    /// büyütmeden sonra üst üste binen uyarı şeritleri, müfettişin mobilyanın içinden geçen rotası,
    /// başka masaya kopyalanmış ama hâlâ klavyenin altında duran eşyalar, karanlıkta parlayan hazır modeller,
    /// öğütücü modelinin dışında havada kalan led, ağzı yukarı bakan damacana, masanın içinden geçen meslektaş kolları;
    /// ayrıca müfettişin yürüyüşü ve elindeki fener.
    /// Eşyaların yerine ve biçimine dokunmaz; tekrar çalıştırmak bir şey değiştirmez.
    /// Cuma 17:57 haritası elle düzenlendiği için orada SceneSetup.AtlasDuzelt ile sahnenin üstünde çalışır.
    /// </summary>
    public static partial class SceneBuilder
    {
        /// <summary>
        /// CRT modelinin camına oturan ekran: cam ile çerçevenin ön yüzü arasındaki boşluğun 3/4'üne alınır
        /// ve çerçevenin içinde kalacak kadar küçülür.
        /// Cam ile ekran aynı düzlemde olunca, ekranın kenarı çerçevenin altına taşınca PSX titremesinde kırılıyordu.
        /// </summary>
        static void EkraniYerlestir(Transform ekran, Transform monitor)
        {
            var gecici = new List<MeshCollider>();
            foreach (var mf in monitor.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null) continue;
                var go = new GameObject("__EkranOlcu");
                go.transform.SetParent(mf.transform, false);
                var mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                gecici.Add(mc);
            }
            Physics.SyncTransforms();
            var yon = -ekran.forward;   // ekranın baktığı yön
            var sag = ekran.right;
            var yukari = ekran.up;
            var p0 = ekran.position;
            // Ekran düzleminden bakan tarafa doğru, modelin en öndeki yüzeyi (yoksa NaN)
            float Derinlik(Vector3 p)
            {
                float en = float.NaN;
                foreach (var c in gecici)
                    if (c.Raycast(new Ray(p + yon * 0.5f, -yon), out var h, 1f))
                    {
                        float d = Vector3.Dot(h.point - p0, yon);
                        if (float.IsNaN(en) || d > en) en = d;
                    }
                return en;
            }
            float cam = Derinlik(p0);
            if (!float.IsNaN(cam))
            {
                // Camın kenarı: merkezden dışa doğru, yüzey 3 mm'den fazla öne çıkınca (çerçeve) ya da model bitince
                float cerceve = cam;
                float Kenar(Vector3 eksen)
                {
                    for (float d = 0.005f; d < 0.4f; d += 0.005f)
                    {
                        float z = Derinlik(p0 + eksen * d);
                        if (!float.IsNaN(z) && z > cam + 0.003f) cerceve = Mathf.Max(cerceve, z);
                        if (float.IsNaN(z) || z > cam + 0.003f) return d - 0.005f;
                    }
                    return 0.4f;
                }
                float r = Kenar(sag), l = Kenar(-sag), u = Kenar(yukari), a = Kenar(-yukari);
                var ps = ekran.parent != null ? ekran.parent.lossyScale : Vector3.one;
                float w = Mathf.Min(ekran.lossyScale.x, r + l - 0.01f), h = Mathf.Min(ekran.lossyScale.y, u + a - 0.01f);
                if (w > 0.05f && h > 0.05f)
                {
                    float pay = Mathf.Clamp((cerceve - cam) * 0.75f, 0.005f, 0.015f);
                    ekran.position = p0 + sag * (r - l) / 2 + yukari * (u - a) / 2 + yon * (cam + pay);
                    ekran.localScale = new Vector3(w / ps.x, h / ps.y, ekran.localScale.z);
                }
            }
            foreach (var c in gecici) Object.DestroyImmediate(c.gameObject);
        }

        /// <summary>Monitörü CRT modeli olan bütün ekranlar (masa bilgisayarları, geri alım terminali).</summary>
        static void EkranlariYerlestir(Game oyun)
        {
            if (oyun.ekranlar == null) return;
            foreach (var e in oyun.ekranlar)
            {
                var t = e.renderer != null ? e.renderer.transform : null;
                var mon = t != null && t.parent != null ? t.parent.Cast<Transform>().FirstOrDefault(c => c.name.StartsWith("Psx_computer_monitor")) : null;
                if (mon != null) EkraniYerlestir(t, mon);
            }
        }

        /// <summary>
        /// Kırmızı telefonun modeli bej geliyor: dokusu aynı kalır, kendi malzemesinin rengi kırmızı çarpandır
        /// (shader dokuyu renkle çarpar; Selin'in masasındaki aynı model bej kalır).
        /// </summary>
        static void TelefonuKirmiziYap(Game oyun)
        {
            if (oyun.ahize == null) return;
            string yol = $"{AssetUtils.MATERYAL}/{AssetNames.Get("PsxOfis_deskphone_Kirmizi")}.mat";
            foreach (var r in oyun.ahize.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null || !mats[i].name.StartsWith(AssetNames.Get("PsxOfis_deskphone")) || !mats[i].HasProperty("_Color")) continue;
                    var kirmizi = AssetDatabase.LoadAssetAtPath<Material>(yol);
                    if (kirmizi == null)
                    {
                        kirmizi = new Material(mats[i]);
                        AssetDatabase.CreateAsset(kirmizi, yol);
                    }
                    kirmizi.SetColor("_Color", new Color(1f, 0.16f, 0.13f, 1));
                    EditorUtility.SetDirty(kirmizi);
                    mats[i] = kirmizi;
                }
                r.sharedMaterials = mats;
            }
        }

        /// <summary>Masadaki telefonun kablosu masaya yapışık duruyor: ekranlar gibi derinlikte bir tık öne alınır (yeri değişmez).</summary>
        static void TelefonOfseti(Game oyun)
        {
            if (oyun.ahize == null) return;
            foreach (var r in oyun.ahize.GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.sharedMaterials)
                    if (m != null && m.name.StartsWith("PsxOffice_") && m.HasProperty("_OfsF"))
                    {
                        m.SetFloat("_OfsF", -1); m.SetFloat("_OfsU", -4);
                        EditorUtility.SetDirty(m);
                    }
        }

        /// <summary>
        /// Başka masaya kopyalanıp hâlâ eski klavyenin (ya da sandalyenin) altında duran eşyalar bulundukları masaya bağlanır:
        /// yoksa o klavye yumruklanınca öbür odadaki kopya da zıplar. Dünyadaki yeri değişmez.
        /// </summary>
        static void KopyalariBagla(Transform K, Game oyun)
        {
            var masalar = K.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Masa_") && t.Find("MasaCarpisma") != null).ToList();
            Transform MasaBul(Vector3 p) => masalar.FirstOrDefault(m =>
            {
                var b = m.Find("MasaCarpisma").GetComponent<Collider>().bounds;
                return p.x >= b.min.x - 0.05f && p.x <= b.max.x + 0.05f && p.z >= b.min.z - 0.05f && p.z <= b.max.z + 0.05f;
            });
            float Uzak(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
            foreach (var klavye in oyun.klavyeler ?? new Transform[0])
                foreach (var c in klavye.Cast<Transform>().ToList())
                {
                    var r = c.GetComponentInChildren<Renderer>();
                    if (r == null || Uzak(r.bounds.center, klavye.position) < 0.5f) continue;
                    var masa = MasaBul(r.bounds.center) ?? klavye.parent?.parent;
                    c.SetParent(masa, true);
                    Debug.Log($"[SceneBuilder] {c.name} klavyeden ayrıldı, {masa?.name} masasına bağlandı");
                }
            var sandalyeler = K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Sandalye").ToList();
            foreach (var s in sandalyeler)
                foreach (var c in s.Cast<Transform>().ToList())
                {
                    var r = c.GetComponentInChildren<Renderer>();
                    if (r == null || Uzak(r.bounds.center, s.position) < 0.6f) continue;
                    var yakin = sandalyeler.OrderBy(o => Uzak(r.bounds.center, o.position)).First();
                    if (yakin == s || Uzak(r.bounds.center, yakin.position) > 0.6f) continue;
                    c.SetParent(yakin, true);
                    Debug.Log($"[SceneBuilder] {c.name} kendi sandalyesine bağlandı: {yakin.parent?.name}");
                }
        }

        /// <summary>Kontrol odasının cam bölmesindeki uyarı şeritleri: büyütmeden sonra üst üste binen şerit kısaltılır (aynı düzlemde titreşmesin).</summary>
        static void SeritleriAyir(Transform K)
        {
            var g = K.Find("Mekan_KontrolOdasi");
            if (g == null) return;
            var seritler = g.Cast<Transform>().Where(t => t.name == "UyariSeridi" && t.GetComponent<Renderer>() != null).OrderBy(t => t.position.z).ToList();
            for (int i = 1; i < seritler.Count; i++)
            {
                var onceki = seritler[i - 1].GetComponent<Renderer>().bounds;
                var t = seritler[i];
                var b = t.GetComponent<Renderer>().bounds;
                if (Mathf.Abs(b.center.x - onceki.center.x) > 0.05f || b.min.z >= onceki.max.z) continue;
                float bas = onceki.max.z + 0.01f, son = b.max.z;
                if (son - bas < 0.1f) continue;
                var ls = t.localScale; ls.z *= (son - bas) / b.size.z; t.localScale = ls;
                t.position = new Vector3(t.position.x, t.position.y, (bas + son) / 2);
            }
        }

        /// <summary>
        /// Büyütülmüş Cuma 17:57 planında (PlanOlcek = 1.4) müfettiş rotası: borsa ekranı önündeki koridor yazıcının köşesinden,
        /// çay ocağı ve arşiv kapıları pervazdan geçiyordu. Koridor masalarla yazıcının ortasına, kapılar düz geçişe alınır.
        /// </summary>
        static readonly (int no, float x, float z)[] atlasRotasi =
        {
            (4, 5.35f, 11.15f), (5, 9.1f, 11.15f), (6, 12.9f, 11.15f),   // borsa ekranı önü
            (10, 5.45f, 3.15f), (11, 3.9f, 3.15f),                        // çay ocağı kapısı
            (14, 12.75f, 3.15f), (15, 14.7f, 3.15f),                      // arşiv kapısı
        };

        static void RotayiDuzelt(Game oyun)
        {
            if (oyun.devriyeDugum == null || oyun.devriyeDugum.Length != 18 || !Mathf.Approximately(PlanOlcek, 1.4f)) return;
            foreach (var (no, x, z) in atlasRotasi)
                if (oyun.devriyeDugum[no] != null) oyun.devriyeDugum[no].position = new Vector3(x, 0, z);
        }

        /// <summary>
        /// Hazır modellerin (ikinci UV kanalı olmayan meshler) malzemelerinde köşe ışıması kapatılır. Shader bu kanalı ışıma diye
        /// okuyor; kanal yokken sürücünün verdiği değerle masalar, çalışanlar, faks... karanlıkta kendi kendine parlıyordu.
        /// Kanalı olan hazır modeller de (ışık haritası UV'si, ör. kahve makinesi) kapatılır; yalnızca koddan üretilen meshler ışır.
        /// Açık sahnedeki ve Prefabs/ altındaki bütün çiziciler taranır.
        /// </summary>
        static void KoseIsimasiniKapat()
        {
            var rs = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToList();
            foreach (var yol in AssetDatabase.FindAssets("t:Prefab", new[] { AssetUtils.PREFAB }).Select(AssetDatabase.GUIDToAssetPath))
                if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) is GameObject pf) rs.AddRange(pf.GetComponentsInChildren<Renderer>(true));
            var kapat = new HashSet<Material>();
            var isikli = new HashSet<Material>();
            foreach (var r in rs)
            {
                var mesh = r is SkinnedMeshRenderer sm ? sm.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh == null) continue;
                // Hazır modelin (ya da Model_ kopyasının) ikinci UV kanalı ışık haritası içindir, ışıma değil (kahve makinesi parlıyordu)
                bool hazir = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(mesh)) is ModelImporter || mesh.name.StartsWith("Model_");
                foreach (var m in r.sharedMaterials)
                    if (m != null && m.HasProperty("_KoseIsima")) (hazir || mesh.uv2.Length == 0 ? kapat : isikli).Add(m);
            }
            foreach (var m in kapat)
            {
                if (isikli.Contains(m)) { Debug.LogWarning($"[SceneBuilder] {m.name} hem hazır modelde hem köşe ışımalı meshte; ışıma açık bırakıldı"); continue; }
                if (m.GetFloat("_KoseIsima") == 0) continue;
                m.SetFloat("_KoseIsima", 0);
                EditorUtility.SetDirty(m);
            }
        }

        /// <summary>Öğütücünün yeşil ledi kutu gövdeye göre konmuştu: modelin ön yüzüne (ledin yüksekliğinde) oturur.</summary>
        static void OgutucuLediniOturt(Game oyun)
        {
            var led = oyun.ogutucuLedi;
            var model = oyun.ogutucu != null ? oyun.ogutucu.Cast<Transform>().FirstOrDefault(t => t.name == "KagitOgutucu") : null;
            if (led == null || model == null) return;
            var gecici = new List<MeshCollider>();
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>())
            {
                var go = new GameObject("__LedOlcu");
                go.transform.SetParent(mf.transform, false);
                var mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                gecici.Add(mc);
            }
            Physics.SyncTransforms();
            var b = Sinirlar(model.gameObject);
            var lt = led.transform;
            float on = lt.position.z < b.center.z ? -1 : 1;   // ön yüz odaya bakar (iki sahnede de -z)
            float yari = led.bounds.extents.z;
            for (float y = lt.position.y; y > b.min.y + 0.1f; y -= 0.02f)
            {
                var bas = new Vector3(lt.position.x, y, b.center.z + on);
                float enOn = float.NaN;
                foreach (var c in gecici)
                    if (c.Raycast(new Ray(bas, new Vector3(0, 0, -on)), out var h, 2f) && (float.IsNaN(enOn) || h.point.z * on > enOn * on)) enOn = h.point.z;
                if (float.IsNaN(enOn)) continue;
                lt.position = new Vector3(lt.position.x, y, enOn + on * (yari + 0.003f));
                break;
            }
            foreach (var c in gecici) Object.DestroyImmediate(c.gameObject);
        }

        /// <summary>
        /// Damacana sebilin üstünde ve elde ağzı aşağı dursun (sebilden yeni alınmış gibi): prefabdaki model ağzı yukarıysa
        /// 180° çevrilir, ağız ucu çarpışma kutusunun tabanına oturur.
        /// </summary>
        static void DamacanaAgziAsagi(Item prefab)
        {
            string yol = prefab != null ? AssetDatabase.GetAssetPath(prefab) : null;
            if (string.IsNullOrEmpty(yol)) return;
            var kok = PrefabUtility.LoadPrefabContents(yol);
            var model = kok.transform.Cast<Transform>().FirstOrDefault(t => t.GetComponentInChildren<MeshFilter>() != null);
            bool degisti = false;
            if (model != null)
            {
                var noktalar = model.GetComponentsInChildren<MeshFilter>().Where(m => m.sharedMesh != null)
                    .SelectMany(m => m.sharedMesh.vertices.Select(v => m.transform.TransformPoint(v))).ToList();
                float y0 = noktalar.Min(p => p.y), y1 = noktalar.Max(p => p.y), h = y1 - y0;
                float Yaricap(float a, float c) => noktalar.Where(p => p.y >= y0 + a * h && p.y <= y0 + c * h).Select(p => new Vector2(p.x, p.z).magnitude).DefaultIfEmpty(0).Max();
                if (Yaricap(0.85f, 1) < Yaricap(0, 0.15f))   // dar uç (ağız) yukarıda
                {
                    model.RotateAround(kok.transform.position, Vector3.right, 180);
                    var b = Sinirlar(model.gameObject);
                    float taban = -ItemTypes.T[prefab.tip].yari.y;
                    model.position += new Vector3(-b.center.x, taban - b.min.y, -b.center.z);
                    degisti = true;
                }
            }
            if (degisti) PrefabUtility.SaveAsPrefabAsset(kok, yol);
            PrefabUtility.UnloadPrefabContents(kok);
        }

        /// <summary>
        /// Masadaki meslektaşların kolları: el hedefleri klavyenin şimdiki yerine, kolların girmeyeceği hacim masanın tablasına
        /// göre yeniden kurulur (omuzlar masa hizasında; dirsek aşağı sarkınca ön kol masanın içinden geçiyordu).
        /// </summary>
        static void CalisanKollari()
        {
            foreach (var kk in Object.FindObjectsByType<KeyboardArms>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (kk.transform.parent != null) KlavyeKollariniAyarla(kk, kk.transform.parent);
        }

        /// <summary>
        /// Müfettişe yürüyüş: paket karakterine MufettisYuruyus eklenir, kemikleri modelin avatarından bağlanır,
        /// fener sağ elin tuttuğu fener olur. Kutu müfettişte (paket yoksa) bir şey yapmaz.
        /// </summary>
        static void MufettisYuruyusu(Game oyun)
        {
            var muf = oyun.devriyeMufettis;
            if (muf == null) return;
            var k = muf.Cast<Transform>().FirstOrDefault(t => t.name.StartsWith("Karakter_") && t.GetComponentInChildren<SkinnedMeshRenderer>(true) != null);
            if (k == null) return;
            var avatar = AssetDatabase.LoadAllAssetsAtPath($"{PAKET}/Characters/{k.name.Replace("Karakter_", "mesh_office_")}.fbx").OfType<Avatar>().FirstOrDefault();
            if (avatar == null || !avatar.isHuman) { Debug.LogWarning($"[SceneBuilder] Müfettişin avatarı yok: {k.name}"); return; }
            var adlar = avatar.humanDescription.human.ToDictionary(h => h.humanName, h => h.boneName);
            var kemikler = k.GetComponentsInChildren<Transform>(true);
            var y = k.GetComponent<InspectorWalk>() ?? k.gameObject.AddComponent<InspectorWalk>();
            y.kemik = InspectorWalk.Sira.Select(b => adlar.TryGetValue(HumanTrait.BoneName[(int)b], out var ad) ? kemikler.FirstOrDefault(t => t.name == ad) : null).ToArray();
            y.fener = muf.Find("Fener");
            int eksik = y.kemik.Count(t => t == null);
            if (eksik > 0) Debug.LogWarning($"[SceneBuilder] Müfettişin {eksik} kemiği bulunamadı");
            MufettisSiluetiKaydet(muf, k, y.kemik);
        }

        /// <summary>
        /// Kapının buzlu camındaki müfettiş gölgesi, müfettiş modelinin kendisinden: duruş pozundaki (kollar yanda) mesh önden
        /// yazılımla rasterlenir (GPU gerekmez, toplu modda da çalışır), en öndeki yüzeyin doku tonu da saklanır: açık yerler
        /// (gömlek, yüz) gölgede biraz daha saydam kalır, takım elbise ve saç koyu. Çıktı Resources/InspectorSilhouette.png (128x256,
        /// kapı camı kanvasıyla aynı ölçek); oyun camın bulanıklığına göre yumuşatır (ScreenDisplays.SiluetUret). Dosya varsa dokunulmaz.
        /// </summary>
        static void MufettisSiluetiKaydet(Transform muf, Transform k, Transform[] kemik)
        {
            string yol = $"{AssetUtils.RESOURCES}/InspectorSilhouette.png";
            if (File.Exists(yol)) return;
            var sm = k.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (sm == null || sm.sharedMesh == null) return;
            bool acik = muf.gameObject.activeSelf;
            muf.gameObject.SetActive(true);
            // Modelin A duruşu (kollar açık) camda çöp adam gibi duruyor: kollar geçici olarak gövdenin yanına indirilir
            var eski = kemik.Select(t => t != null ? t.localRotation : Quaternion.identity).ToArray();
            int[] kol = { 9, 10, 12, 13 };   // InspectorWalk.Sira: sol üst/alt kol, sağ üst/alt kol
            foreach (int i in kol)
            {
                Transform t = kemik[i], uc = kemik[i + 1], kalca = kemik[0];
                if (t == null || uc == null || kalca == null) continue;
                float yan = Mathf.Sign(Vector3.Dot(t.position - kalca.position, muf.right));
                var hedef = (Vector3.down + muf.right * yan * 0.12f).normalized;
                t.rotation = Quaternion.FromToRotation(uc.position - t.position, hedef) * t.rotation;
            }
            var mesh = new Mesh();
            sm.BakeMesh(mesh, true);
            var m = sm.transform.localToWorldMatrix;
            for (int i = 0; i < kemik.Length; i++) if (kemik[i] != null) kemik[i].localRotation = eski[i];
            muf.gameObject.SetActive(acik);

            // Doku (tonlar için): paket karakterlerinin ortak atlası, okunabilir kopya
            Texture2D doku = null;
            string dokuYolu = $"{PAKET}/Characters/Textures/texture_01.png";
            if (File.Exists(dokuYolu)) { doku = new Texture2D(2, 2); doku.LoadImage(File.ReadAllBytes(dokuYolu)); }

            const int W = 128, H = 256, SS = 2;   // 2x2 örnekleme
            const float OLCEK = 140f, UST = 62f;  // piksel/metre; başın tepesi kanvasın 62. pikselinde
            var v = mesh.vertices; var uv = mesh.uv;
            var p = new Vector3[v.Length];
            Vector3 kok = muf.position, sag = muf.right, ileri = muf.forward;
            float tepe = float.MinValue;
            for (int i = 0; i < v.Length; i++) { var w = m.MultiplyPoint3x4(v[i]); tepe = Mathf.Max(tepe, w.y); p[i] = w; }
            for (int i = 0; i < v.Length; i++)
            {
                var d = p[i] - kok;
                // Camın dışından bakan: müfettişin sağı resmin solunda
                p[i] = new Vector3((W / 2f - Vector3.Dot(d, sag) * OLCEK) * SS, (UST + (tepe - p[i].y) * OLCEK) * SS, Vector3.Dot(d, ileri));
            }
            int w2 = W * SS, h2 = H * SS;
            var derin = new float[w2 * h2]; var ton = new float[w2 * h2]; var dolu = new bool[w2 * h2];
            for (int i = 0; i < derin.Length; i++) derin[i] = float.MinValue;
            var ucg = mesh.triangles;
            for (int t = 0; t < ucg.Length; t += 3)
            {
                int a = ucg[t], b = ucg[t + 1], c = ucg[t + 2];
                Vector3 A = p[a], B = p[b], C = p[c];
                float alan = (B.x - A.x) * (C.y - A.y) - (C.x - A.x) * (B.y - A.y);
                if (Mathf.Abs(alan) < 1e-6f) continue;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(A.x, Mathf.Min(B.x, C.x)))), x1 = Mathf.Min(w2 - 1, Mathf.CeilToInt(Mathf.Max(A.x, Mathf.Max(B.x, C.x))));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(A.y, Mathf.Min(B.y, C.y)))), y1 = Mathf.Min(h2 - 1, Mathf.CeilToInt(Mathf.Max(A.y, Mathf.Max(B.y, C.y))));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float px = x + 0.5f, py = y + 0.5f;
                        float wa = ((B.x - px) * (C.y - py) - (C.x - px) * (B.y - py)) / alan;
                        float wb = ((C.x - px) * (A.y - py) - (A.x - px) * (C.y - py)) / alan;
                        float wc = 1 - wa - wb;
                        if (wa < 0 || wb < 0 || wc < 0) continue;
                        float z = wa * A.z + wb * B.z + wc * C.z;   // büyük z: öne yakın
                        int k2 = y * w2 + x;
                        if (z <= derin[k2]) continue;
                        derin[k2] = z; dolu[k2] = true;
                        float l = 0.2f;
                        if (doku != null && uv.Length == v.Length)
                        {
                            var u = uv[a] * wa + uv[b] * wb + uv[c] * wc;
                            var renk = doku.GetPixelBilinear(u.x, u.y);
                            l = renk.r * 0.3f + renk.g * 0.59f + renk.b * 0.11f;
                        }
                        ton[k2] = l;
                    }
            }
            // Küçült: kapsama oranı ve tona göre saydamlık (açık yüzeyler gölgede soluk kalır)
            var px2 = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float kap = 0, l = 0;
                    for (int sy = 0; sy < SS; sy++)
                        for (int sx = 0; sx < SS; sx++)
                        {
                            int k2 = (y * SS + sy) * w2 + x * SS + sx;
                            if (dolu[k2]) { kap++; l += ton[k2]; }
                        }
                    float alfa = kap > 0 ? kap / (SS * SS) * Mathf.Lerp(1f, 0.5f, Mathf.Clamp01((l / kap - 0.25f) / 0.6f)) : 0;
                    px2[(H - 1 - y) * W + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alfa * 255));   // doku satırları alttan
                }
            var cikti = new Texture2D(W, H, TextureFormat.RGBA32, false);
            cikti.SetPixels32(px2); cikti.Apply();
            File.WriteAllBytes(yol, cikti.EncodeToPNG());
            AssetDatabase.ImportAsset(yol);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.textureType = TextureImporterType.Default; imp.isReadable = true; imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true; imp.wrapMode = TextureWrapMode.Clamp; imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed; imp.npotScale = TextureImporterNPOTScale.None;
            imp.SaveAndReimport();
            Debug.Log("[SceneBuilder] Müfettiş silueti kaydedildi: " + yol);
        }

        /// <summary>
        /// İşlevsiz düz kutular kalkar: Kesintron'un arşivdeki iki "çöp torbası", Firar'ın iki "bavulu" ve küplerden bekleme
        /// koltuğu, sunucu odasındaki "kablo yığını" yalnızca renkli küptü, ne oldukları anlaşılmıyordu.
        /// Yerine model konmuşsa (içinde küp olmayan bir mesh varsa) dokunulmaz.
        /// </summary>
        static void KutuDekorlariSil(Transform K)
        {
            foreach (var (grup, ad) in new[] { ("Mekan_KontrolOdasi", "Torba"), ("Mekan_Havalimani", "Bavul"), ("Mekan_Havalimani", "KoltukSirasi"), ("SunucuOdasi", "KabloYigini") })
            {
                var g = K.Find(grup);
                if (g == null) continue;
                foreach (var t in g.Cast<Transform>().Where(t => t.name == ad).ToList())
                {
                    var meshler = t.GetComponentsInChildren<MeshFilter>(true);
                    if (meshler.Length > 0 && meshler.All(m => m.sharedMesh != null && (m.sharedMesh.name == "Kup" || m.sharedMesh.name == AssetNames.Get("Kup")))) Object.DestroyImmediate(t.gameObject);
                }
            }
        }

        /// <summary>
        /// Oyunun bütün sesleri WAV olarak (Audio/), menü müziği dahil. Var olan WAV'a dokunulmaz (kendi kaydınla değiştirebilirsin);
        /// müzik yalnızca dosyası yoksa üretilir (birkaç saniye sürer).
        /// </summary>
        static AudioClip[] SesKlipleri()
        {
            var sesler = SoundSynth.HepsiniUret().Select(kv => AssetUtils.Wav(kv.Key, kv.Value, SoundSynth.SR)).ToList();
            var muzik = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AssetUtils.SES}/MenuMusic.wav") ?? AssetUtils.Wav("MenuMusic", MusicSynth.Uret(), MusicSynth.SR);
            sesler.Add(muzik);
            return sesler.ToArray();
        }

        /// <summary>
        /// Havalimanı pist camı: düz renkli gökyüzü kutusu, pist şeridi ve kutulardan uçak yerine PistManzarasi düzlemi gelir
        /// (gökyüzü, bulutlar, terminal, kule, pist ve arada bir kalkan uçak). Pencere kayıtları önde kalır. Kutunun yerine ve boyuna oturur.
        /// </summary>
        static void PistManzarasiKur(Transform K)
        {
            var cam = K.Find("Mekan_Havalimani/PistCami");
            if (cam == null) return;
            if (cam.Find("Manzara") != null) { PistManzarasiMat(); return; }   // kurulu: yalnızca önizleme dokusu yenilenir (silinmişse)
            var gok = cam.Find("Gokyuzu");
            if (gok == null || gok.GetComponent<Renderer>() == null) return;
            var b = gok.GetComponent<Renderer>().bounds;
            var go = new GameObject("Manzara");
            go.transform.SetParent(cam, false);
            // Duvara bakan yüz +z (odaya); ekranlarla aynı yönlendirme (Ekran: LookRotation(-yon))
            go.transform.SetPositionAndRotation(new Vector3(b.center.x, b.center.y, b.max.z + 0.002f), Quaternion.LookRotation(Vector3.back));
            go.transform.localScale = new Vector3(b.size.x, b.size.y, 1);
            go.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>($"{AssetUtils.MESH}/{AssetNames.Get("Dortgen")}.asset");
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = PistManzarasiMat();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            go.AddComponent<RunwayView>();
            // Eski kutular: gökyüzü, pist şeridi, kutulardan uçak (model konmuşsa dokunulmaz)
            foreach (var ad in new[] { "Gokyuzu", "Pist", "Govde", "Kanat", "Kuyruk" })
                foreach (var t in cam.Cast<Transform>().Where(t => t.name == ad && (t.GetComponent<MeshFilter>()?.sharedMesh?.name is string mn && (mn == "Kup" || mn == AssetNames.Get("Kup")))).ToList())
                    Object.DestroyImmediate(t.gameObject);
        }

        /// <summary>
        /// Oturulabilir sandalyeler: masasında meslektaş (paket karakteri) oturmayan her "Sandalye" grubuna, oturan masaya bakacak
        /// şekilde görünmez bir etkileşim kutusu (InteractableType.Sandalye) eklenir. Oturma 2-4. bölümlerde açık (Game.Seating.cs).
        /// </summary>
        static void OturmaYerleriKur(Transform K)
        {
            int no = K.GetComponentsInChildren<InteractableTarget>(true).Count(h => h.tur == InteractableType.Sandalye);
            foreach (var s in K.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Sandalye").ToList())
            {
                var carp = s.Find("SandalyeCarpisma");
                var masa = s.parent;
                while (masa != null && !masa.name.StartsWith("Masa")) masa = masa.parent;
                if (carp == null || masa == null || s.Find("Etkilesim_Sandalye") != null) continue;
                if (masa.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Karakter_"))) continue;   // dolu
                var c = carp.GetComponent<Collider>().bounds.center;
                var yon = masa.position - c; yon.y = 0;
                if (yon.sqrMagnitude < 1e-4f) continue;
                var go = new GameObject("Etkilesim_Sandalye");
                go.transform.SetParent(s, false);
                go.transform.SetPositionAndRotation(new Vector3(c.x, 0.55f, c.z), Quaternion.LookRotation(yon.normalized));
                var kutu = go.AddComponent<BoxCollider>();
                kutu.isTrigger = true; kutu.size = new Vector3(0.62f, 1.1f, 0.62f);
                var h = go.AddComponent<InteractableTarget>();
                h.tur = InteractableType.Sandalye; h.no = no++;
            }
        }

        /// <summary>
        /// Gizli dosya noktaları: bir modelin (ya da çarpışma kutusunun) içine düşen nokta en yakın boş yere taşınır;
        /// yoksa yerinde kalır, oyun doğarken yine boş yer arar (Game.DosyaYeriBul). Sahnedeki dosyalar sayılmaz.
        /// </summary>
        static void DosyaNoktalariniDuzelt(Game oyun)
        {
            if (oyun.dosyaNoktalari == null || oyun.kutuPrefab == null) return;
            var yari = oyun.kutuPrefab.GetComponent<BoxCollider>().size / 2;
            Physics.SyncTransforms();
            // Sahnedeki eşyalar (noktalarının üstünde duran dosyalar) sayılmaz
            foreach (var n in oyun.dosyaNoktalari.Where(n => n != null))
                if (!Game.DosyaYeriBos(n.position, yari, true) && Game.DosyaYeriBul(n.position, yari, out var yer))
                {
                    Debug.Log($"[SceneBuilder] {n.name} dolu bir yerdeydi, {Vector3.Distance(n.position, yer):F2} m kaydırıldı");
                    n.position = new Vector3(yer.x, n.position.y, yer.z);
                }
        }

        /// <summary>Pist manzarasının malzemesi; editörde görünsün diye dokusu manzaranın bir karesi (oyunda her kare yeniden çizilir).</summary>
        static Material PistManzarasiMat()
        {
            var onizleme = AssetUtils.Png(RunwayView.Onizleme(), "PistManzarasi");
            if (AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(onizleme)) is TextureImporter imp && imp.filterMode != FilterMode.Point)
            {
                imp.filterMode = FilterMode.Point; imp.SaveAndReimport();
            }
            var mat = AssetUtils.VarsaYoksaKaydet($"{AssetUtils.MATERYAL}/{AssetNames.Get("PistManzarasi")}.mat", () =>
            {
                var m = new Material(AssetUtils.Psx) { name = AssetNames.Get("PistManzarasi") };
                m.SetColor("_Color", Color.white);
                m.SetFloat("_UseTex", 1);
                m.SetFloat("_Emi", 0.85f);   // gündüz dışarısı: oda karanlıkken de aydınlık
                m.SetFloat("_OfsF", -1); m.SetFloat("_OfsU", -4);
                return m;
            });
            mat.SetTexture("_MainTex", onizleme);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Cuma 17:57 planının bütün düzeltmeleri (kurulumun sonunda ya da elle düzenlenen sahnenin üstünde).</summary>
        public static void AtlasDuzelt(Transform K, Game oyun)
        {
            // Kapalı nesneler (mekan giydirmeleri) de ölçülsün diye geçici olarak açılır
            var kapali = K.GetComponentsInChildren<Transform>(true).Where(t => !t.gameObject.activeSelf).Select(t => t.gameObject).ToList();
            foreach (var g in kapali) g.SetActive(true);
            EkranlariYerlestir(oyun);
            TelefonuKirmiziYap(oyun);
            TelefonOfseti(oyun);
            KopyalariBagla(K, oyun);
            SeritleriAyir(K);
            RotayiDuzelt(oyun);
            OgutucuLediniOturt(oyun);
            DamacanaAgziAsagi(oyun.damacanaPrefab);
            KoseIsimasiniKapat();
            oyun.sesKlipleri = SesKlipleri();   // yeni sesler ve menü müziği bu sahnede de hazır olsun
            CalisanKollari();
            KutuDekorlariSil(K);
            PistManzarasiKur(K);
            OturmaYerleriKur(K);
            DosyaNoktalariniDuzelt(oyun);
            MufettisYuruyusu(oyun);
            foreach (var g in kapali) g.SetActive(false);
        }
    }
}
