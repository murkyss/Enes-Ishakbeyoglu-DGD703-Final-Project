using System.Linq;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Geçici online lobi (ana menü → Online mod; Hud ekranı "online"). Geliştirme ve test için IMGUI ile çizilir:
    /// ad, ofis kur / IP'ye katıl, ofistekiler, ayrıl. Oyunun asıl tasarımıyla lobi ekranı, Steam lobileriyle birlikte gelecek.
    /// </summary>
    public class NetLobby : MonoBehaviour
    {
        static NetLobby o;
        string ad, ip;
        /// <summary>Kurucunun seçtiği bölüm (sıra).</summary>
        static int secili;
        GUIStyle panel, baslik, alt, yazi, dugme, alan, kutu;
        Texture2D panelDoku, dugmeDoku, dugmeUstDoku, alanDoku;

        /// <summary>Lobi nesnesi yoksa kurar (sahne değişince de yaşar).</summary>
        public static void Hazirla()
        {
            SteamNet.Ac();   // Steam yalnız Online moda girilince açılır (davetler de ancak o zaman gelir)
            if (o != null) return;
            var go = new GameObject("NetLobby");
            DontDestroyOnLoad(go);
            o = go.AddComponent<NetLobby>();
        }

        static bool Gorunur => Hud.Ekran == "online";

        void Update()
        {
            if (Gorunur && Input.GetKeyDown(KeyCode.Escape)) Geri();
        }

        /// <summary>Lobiden ana menüye: açık oturum varsa kapanır.</summary>
        public static void Geri()
        {
            if (NetSession.Acik) NetSession.Ayril();
            Hud.Goster("ana");
        }

        static Texture2D Doku(Color c)
        {
            var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            t.SetPixel(0, 0, c); t.Apply();
            return t;
        }

        void Stiller()
        {
            if (panel != null) return;
            panelDoku = Doku(new Color(0.09f, 0.085f, 0.07f, 0.96f));
            dugmeDoku = Doku(new Color(0.22f, 0.2f, 0.14f));
            dugmeUstDoku = Doku(new Color(1f, 0.82f, 0.23f));
            alanDoku = Doku(new Color(0.02f, 0.02f, 0.02f));
            panel = new GUIStyle(GUI.skin.box) { normal = { background = panelDoku }, padding = new RectOffset(28, 28, 24, 24) };
            baslik = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.82f, 0.23f) } };
            alt = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, normal = { textColor = new Color(0.62f, 0.6f, 0.52f) } };
            yazi = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true, normal = { textColor = new Color(0.93f, 0.9f, 0.82f) } };
            kutu = new GUIStyle(yazi) { fontSize = 16, normal = { textColor = new Color(0.55f, 0.95f, 0.5f) } };
            dugme = new GUIStyle(GUI.skin.button)
            {
                fontSize = 18, fontStyle = FontStyle.Bold, fixedHeight = 44,
                normal = { background = dugmeDoku, textColor = new Color(0.93f, 0.9f, 0.82f) },
                hover = { background = dugmeUstDoku, textColor = Color.black },
                active = { background = dugmeUstDoku, textColor = Color.black },
            };
            alan = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 18, fixedHeight = 36, padding = new RectOffset(10, 10, 7, 7),
                normal = { background = alanDoku, textColor = new Color(0.55f, 0.95f, 0.5f) },
                focused = { background = alanDoku, textColor = new Color(0.7f, 1f, 0.65f) },
                hover = { background = alanDoku, textColor = new Color(0.55f, 0.95f, 0.5f) },
            };
        }

        void OnGUI()
        {
            if (!Gorunur) return;
            Stiller();
            if (NetSession.Acik) ad = NetSession.OturumAdi;   // bağlıyken kutu oturumdaki adı gösterir
            else ad ??= NetSession.Ad;
            ip ??= NetSession.SonIp;
            float s = Mathf.Max(0.5f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
            float W = Screen.width / s;
            // Steam açıkken sağda Steam sütunu (davetler, arkadaşlar); panel genişler
            bool steamSutun = SteamNet.Hazir && !(NetSession.Acik && !NetSession.SteamIle);
            float pg = Mathf.Min(steamSutun ? 980 : 640, W - 16);
            var r = new Rect(W / 2 - pg / 2, 24, pg, 672);
            GUILayout.BeginArea(r, panel);
            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical(GUILayout.Width(584));

            GUILayout.Label("ONLINE MOD", baslik);
            GUILayout.Label("Deneme sürümü: Steam'den arkadaşlarını davet et ya da aynı ağdaysanız IP ile bağlan.", alt);
            GUILayout.Space(10);

            GUILayout.Label("Adın", alt);
            GUI.enabled = !NetSession.Acik;
            ad = GUILayout.TextField(ad, 16, alan);
            GUI.enabled = true;
            GUILayout.Space(14);

            if (!NetSession.Acik)
            {
                // Steam: arkadaşlara açık lobi + davet (8. adım); Steam kapalıysa nedenini yazar
                GUI.enabled = SteamNet.Hazir;
                if (GUILayout.Button("STEAM İLE OFİS KUR  (arkadaş davet et)", dugme)) { NetSession.Ad = ad; SteamNet.OfisKur(); }
                GUI.enabled = true;
                GUILayout.Label(SteamNet.Hazir ? $"{SteamNet.durum} · Gelen davetler sağda görünür."
                    : string.IsNullOrEmpty(SteamNet.durum) ? "Steam kapalı: IP ile bağlanabilirsin." : SteamNet.durum, alt);
                GUILayout.Space(10);
                if (GUILayout.Button("IP İLE OFİS KUR  (aynı ağ)", dugme)) { NetSession.Ad = ad; NetSession.KurucuOl(); }
                GUILayout.Space(10);
                GUILayout.Label("Ya da bir arkadaşının ofisine katıl (IP adresi):", alt);
                GUILayout.BeginHorizontal();
                ip = GUILayout.TextField(ip, 40, alan, GUILayout.Width(380));
                GUILayout.Space(10);
                if (GUILayout.Button("KATIL", dugme)) { NetSession.Ad = ad; NetSession.Katil(ip); }
                GUILayout.EndHorizontal();
            }
            else
            {
                if (NetSession.Kurucu && NetSession.SteamIle)
                {
                    // Steam arayüzü (Shift+Tab) yalnız Steam'in başlattığı oyunda çalışır; yoksa davet sağdaki listeden
                    if (SteamNet.ArayuzVar && GUILayout.Button("STEAM DAVET PENCERESİ", dugme)) SteamNet.Davet();
                    GUILayout.Label("Steam ofisi açık. Arkadaşlarını sağdaki listeden davet et.", kutu);
                    GUILayout.Space(8);
                }
                else if (NetSession.Kurucu)
                {
                    var adres = NetSession.YerelAdresler();
                    GUILayout.Label("Arkadaşların şu adreslerden birine bağlansın (port " + NetSession.PORT + "):", alt);
                    GUILayout.Label(adres.Count > 0 ? string.Join("   ", adres) : "(yerel adres bulunamadı; aynı bilgisayarda 127.0.0.1)", kutu);
                    GUILayout.Space(8);
                }
                if (NetSession.Baglaniyor) GUILayout.Label("Bağlanıyor...", yazi);
                GUILayout.Label($"OFİSTEKİLER  {NetSession.oyuncular.Count}/{NetSession.AZAMI}", alt);
                foreach (var p in NetSession.oyuncular)
                    GUILayout.Label("■ " + p.ad + (p.Kurucu ? "  (kurucu)" : "") + (p.id == NetSession.BenimId ? "  ← sen" : ""), yazi);
                GUILayout.Space(10);
                var bolumler = Game.O != null ? Game.O.bolumler : null;
                if (NetSession.Kurucu && bolumler != null && bolumler.Length > 0)
                {
                    // Bölüm seçimi: online'da kampanya kilidi yok, her şirket seçilebilir
                    secili = Mathf.Clamp(secili, 0, bolumler.Length - 1);
                    var b = bolumler[secili];
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("◂", dugme, GUILayout.Width(52))) secili = (secili + bolumler.Length - 1) % bolumler.Length;
                    GUILayout.Label($"  {secili + 1}/{bolumler.Length}  {b.sirket} ({b.kod})", yazi, GUILayout.Height(44));
                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("▸", dugme, GUILayout.Width(52))) secili = (secili + 1) % bolumler.Length;
                    GUILayout.EndHorizontal();
                    GUILayout.Space(6);
                    if (GUILayout.Button("VARDİYAYI BAŞLAT", dugme)) Game.AgVardiyaBaslat(secili);
                }
                else if (NetSession.vardiyaSuruyor && bolumler != null && NetSession.vardiyaBolum >= 0 && NetSession.vardiyaBolum < bolumler.Length)
                {
                    GUILayout.Label($"Vardiya sürüyor: {bolumler[NetSession.vardiyaBolum].sirket}", yazi);
                    if (GUILayout.Button("VARDİYAYA KATIL", dugme)) Game.O.AgVardiyayaGir(NetSession.vardiyaBolum);
                }
                else GUILayout.Label("Kurucu vardiyayı başlatınca oyun açılacak.", alt);
                GUILayout.Space(8);
                if (GUILayout.Button(NetSession.Kurucu ? "OFİSİ KAPAT" : "AYRIL", dugme)) NetSession.Ayril();
            }

            GUILayout.FlexibleSpace();
            if (!string.IsNullOrEmpty(NetSession.durum)) GUILayout.Label(NetSession.durum, kutu);
            GUILayout.Space(8);
            if (GUILayout.Button("◂ ANA MENÜ  (Esc)", dugme)) Geri();
            GUILayout.EndVertical();
            if (steamSutun)
            {
                GUILayout.Space(24);
                GUILayout.BeginVertical();
                SteamSutunu();
                GUILayout.EndVertical();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        Vector2 kaydirma;
        readonly System.Collections.Generic.HashSet<ulong> davetEdilenler = new System.Collections.Generic.HashSet<ulong>();

        /// <summary>
        /// Steam sütunu. Steam arayüzü (Shift+Tab) yalnız Steam'in başlattığı oyunlara bağlandığı için davetler buradan:
        /// ofis yokken gelen davetler ve oyundaki arkadaşların ofisleri (KATIL), Steam ofisi kurulunca çevrimiçi arkadaşlar (DAVET).
        /// </summary>
        void SteamSutunu()
        {
            GUILayout.Label("STEAM", baslik);
            if (!NetSession.Acik)
            {
                davetEdilenler.Clear();
                var davetler = SteamNet.davetler.Where(d => Time.realtimeSinceStartup - d.zaman < 600).Reverse().ToList();
                GUILayout.Label("GELEN DAVETLER", alt);
                if (davetler.Count == 0) GUILayout.Label("Henüz davet yok. Arkadaşın Steam ofisi kurup seni davet edince burada görünür.", alt);
                foreach (var d in davetler)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(d.kimden.Name, yazi, GUILayout.Width(190));
                    if (GUILayout.Button("KATIL", dugme, GUILayout.Width(110))) { NetSession.Ad = ad; SteamNet.LobiyeKatil(d.lobi); }
                    GUILayout.EndHorizontal();
                }
                GUILayout.Space(12);
                // Arkadaşın ofisine davetsiz de katılınabilir (lobi arkadaşlara açık; bizim ofisimiz değilse katılınca çıkılır)
                var oyundakiler = SteamNet.CevrimiciArkadaslar().Where(f => SteamNet.ArkadasLobisi(f).HasValue).ToList();
                GUILayout.Label("OFİSİ AÇIK ARKADAŞLAR", alt);
                if (oyundakiler.Count == 0) GUILayout.Label("Şu an ofis açmış arkadaşın yok.", alt);
                foreach (var f in oyundakiler.Take(5))
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(f.Name, yazi, GUILayout.Width(190));
                    if (GUILayout.Button("KATIL", dugme, GUILayout.Width(110))) { var l = SteamNet.ArkadasLobisi(f); if (l.HasValue) { NetSession.Ad = ad; SteamNet.LobiyeKatil(l.Value); } }
                    GUILayout.EndHorizontal();
                }
                return;
            }
            if (!(NetSession.Kurucu && NetSession.SteamIle))
            {
                GUILayout.Label("Steam ofisindesin. Davetleri kurucu gönderir.", alt);
                return;
            }
            var arkadaslar = SteamNet.CevrimiciArkadaslar();
            GUILayout.Label($"ARKADAŞLARINI DAVET ET  ({arkadaslar.Count} çevrimiçi)", alt);
            if (arkadaslar.Count == 0) GUILayout.Label("Çevrimiçi Steam arkadaşın yok.", alt);
            kaydirma = GUILayout.BeginScrollView(kaydirma, GUILayout.Height(470));
            foreach (var f in arkadaslar)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(f.Name + (f.IsPlayingThisGame ? "  ●" : ""), yazi, GUILayout.Width(180));
                bool edildi = davetEdilenler.Contains(f.Id);
                if (GUILayout.Button(edildi ? "✓ TEKRAR" : "DAVET", dugme, GUILayout.Width(110)) && SteamNet.ArkadasDavet(f)) davetEdilenler.Add(f.Id);
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();
            GUILayout.Label("● oyunda (Spacewar/Borsacı Paniği). Davet edilen arkadaş oyunu açıp Online moda girince daveti görür.", alt);
        }

        void OnDestroy()
        {
            foreach (var t in new[] { panelDoku, dugmeDoku, dugmeUstDoku, alanDoku }) if (t != null) Destroy(t);
        }
    }
}
