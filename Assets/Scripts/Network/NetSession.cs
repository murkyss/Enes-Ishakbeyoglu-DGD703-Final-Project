using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BorsaciPanigi
{
    /// <summary>Lobideki bir oyuncu. id: NGO istemci numarası (kurucu her zaman 0).</summary>
    public class NetPlayer
    {
        public ulong id;
        public string ad;
        public bool Kurucu => id == NetworkManager.ServerClientId;
    }

    /// <summary>Bir oyuncunun vardiyadaki son konumu. zaman: alındığı an (Time.realtimeSinceStartup).</summary>
    public class NetPose
    {
        public Vector3 p;
        public float yaw, pitch, zaman;
        public bool otur;
        public int vardiya;
    }

    /// <summary>
    /// Online mod bağlantı katmanı (Netcode for GameObjects 2.13 + Unity Transport).
    /// Sahnede ağ nesnesi yok: simülasyon kurucuda (host) döner, istemcilerle adlandırılmış mesajlarla konuşulur
    /// ("durum aynası", rapor: Borsacı Paniği online Steam fikirleri). NetworkManager koddan kurulur ve sahne değişse de yaşar.
    /// Şimdilik doğrudan IP ile bağlanılır; Steam lobileri sonraki adımda aynı katmanın taşıyıcısını değiştirecek.
    /// </summary>
    public static class NetSession
    {
        public const int AZAMI = 4;
        public const ushort PORT = 7777;
        /// <summary>Mesaj düzeni değişince artar; farklı sürümler birbirine bağlanmaz.</summary>
        public const int PROTOKOL = 2;

        const string MSJ_LISTE = "bp.liste";

        // ---------- Vardiya (kurucu yönetir, listeyle herkese gider) ----------
        /// <summary>Kurucu bir vardiya başlattı ve sürüyor (lobide "Vardiyaya katıl" görünür).</summary>
        public static bool vardiyaSuruyor;
        /// <summary>Süren vardiyanın bölüm sırası.</summary>
        public static int vardiyaBolum = -1;
        /// <summary>Her yeni vardiyada artar; eski vardiyadan kalan konum mesajları karışmasın.</summary>
        public static int vardiyaNo;
        /// <summary>Vardiya başlarken ofisteki oyuncu sayısı: zorluk buna göre ölçeklenir (Network/Game.NetworkScaling.cs).</summary>
        public static int vardiyaKisi = 1;

        /// <summary>Oyuncuların son bildirdiği konumları (kurucu toplar, herkese dağıtır).</summary>
        public static readonly Dictionary<ulong, NetPose> konumlar = new Dictionary<ulong, NetPose>();

        static NetworkManager nm;
        static UnityTransport utp;
        static SteamTransport steamT;

        /// <summary>Bir online oturum açık (kurucu ya da bağlı istemci).</summary>
        public static bool Acik => nm != null && nm.IsListening && !nm.ShutdownInProgress;
        /// <summary>Oyuncu kendisi ayrıldı: ardından gelen kopma olayı "bağlantı koptu" yazmasın.</summary>
        static bool kendimAyrildim;
        public static bool Kurucu => Acik && nm.IsServer;
        public static bool Istemci => Acik && !nm.IsServer;
        /// <summary>İstemci bağlanmaya çalışıyor ama henüz kabul edilmedi.</summary>
        public static bool Baglaniyor => Acik && !nm.IsServer && !nm.IsConnectedClient;
        public static ulong BenimId => Acik ? nm.LocalClientId : 0;

        /// <summary>Lobideki oyuncular (kurucu dahil). Kurucu tutar, değişince herkese yollar.</summary>
        public static readonly List<NetPlayer> oyuncular = new List<NetPlayer>();
        /// <summary>Lobide gösterilen son durum ("Bağlanıyor...", "Ofis dolu" gibi).</summary>
        public static string durum = "";
        /// <summary>Oyuncu listesi ya da bağlantı durumu değişti.</summary>
        public static event Action Degisti;

        const string AD_ANAHTAR = "BorsaciPanigi.ag.ad", IP_ANAHTAR = "BorsaciPanigi.ag.ip";

        /// <summary>Test: ad ve IP kayda yazılmaz, yalnız bellekte tutulur (oyuncunun kayıtlı adı bozulmasın).</summary>
        public static bool kaydetme;
        static string bellekAd, bellekIp;

        public static string Ad
        {
            get
            {
                var a = kaydetme ? bellekAd : PlayerPrefs.GetString(AD_ANAHTAR, "");
                // İlk açılışta Steam adı (Steam açıksa), yoksa rastgele bir stajyer adı
                if (string.IsNullOrWhiteSpace(a)) { a = Temizle(SteamNet.Ad ?? "") is var s && s != "" ? s : "Stajyer " + UnityEngine.Random.Range(10, 100); Ad = a; }
                return a;
            }
            set
            {
                if (kaydetme) { bellekAd = Temizle(value); return; }
                PlayerPrefs.SetString(AD_ANAHTAR, Temizle(value)); PlayerPrefs.Save();
            }
        }

        public static string SonIp
        {
            get => kaydetme ? bellekIp ?? "127.0.0.1" : PlayerPrefs.GetString(IP_ANAHTAR, "127.0.0.1");
            set
            {
                if (kaydetme) { bellekIp = value?.Trim(); return; }
                PlayerPrefs.SetString(IP_ANAHTAR, value?.Trim() ?? ""); PlayerPrefs.Save();
            }
        }

        static string Temizle(string ad)
        {
            ad = (ad ?? "").Replace("|", "").Trim();
            return ad.Length > 16 ? ad.Substring(0, 16) : ad;
        }

        /// <summary>Bu oturumdaki adım (kurucu aynı addan ikincisini numaralandırabilir). Kayıttaki Ad'dan ayrı tutulur:
        /// aynı bilgisayarda açılan iki kopya kaydı paylaşır.</summary>
        public static string OturumAdi => oyuncular.FirstOrDefault(o => o.id == BenimId)?.ad ?? oturumAdi;
        static string oturumAdi = "";

        public static string AdBul(ulong id) => oyuncular.FirstOrDefault(o => o.id == id)?.ad ?? $"Oyuncu {id}";

        // ===================== Kurulum =====================

        static void Hazirla()
        {
            if (nm != null) return;
            var go = new GameObject("NetSession");
            Object.DontDestroyOnLoad(go);
            utp = go.AddComponent<UnityTransport>();
            steamT = go.AddComponent<SteamTransport>();
            nm = go.AddComponent<NetworkManager>();
            nm.NetworkConfig ??= new NetworkConfig();
            nm.NetworkConfig.NetworkTransport = utp;
            nm.NetworkConfig.EnableSceneManagement = false;   // sahneyi her oyuncu kendisi yükler (kurucu söyler)
            nm.NetworkConfig.ConnectionApproval = true;
            nm.NetworkConfig.TickRate = 30;
            nm.ConnectionApprovalCallback = Onay;
            nm.OnClientConnectedCallback += Baglandi;
            nm.OnClientDisconnectCallback += Koptu;
            nm.OnClientStopped += _ => Kapandi();
            // İki pencereyle (ya da arka planda) denerken oyun durmasın
            Application.runInBackground = true;
        }

        /// <summary>
        /// Ofis kur: bu bilgisayar kurucu (host) olur. steamIle: arkadaşlar Steam davetiyle bağlanır (AgSteam lobiyi kurar),
        /// değilse IP adresine bağlanırlar.
        /// </summary>
        public static bool KurucuOl(bool steamIle = false)
        {
            if (Acik) return false;
            Hazirla();
            OturumuTemizle();
            vardiyaNo = 0;
            kendimAyrildim = false;
            SteamIle = steamIle;
            nm.NetworkConfig.NetworkTransport = steamIle ? steamT : utp;
            if (!steamIle) utp.SetConnectionData("0.0.0.0", PORT);
            if (!nm.StartHost())
            {
                Durum(steamIle ? "Steam ofisi açılamadı." : "Ofis kurulamadı. Port " + PORT + " kullanımda olabilir.");
                return false;
            }
            MesajlariKaydet();
            oturumAdi = Ad;
            oyuncular.Add(new NetPlayer { id = nm.LocalClientId, ad = oturumAdi });
            Durum(steamIle ? "Steam ofisi kuruldu." : "Ofis kuruldu. Arkadaşların IP adresine bağlanabilir.");
            ListeYolla();
            return true;
        }

        /// <summary>Oturum Steam üzerinden mi (lobi, davet, Steam Datagram Relay)?</summary>
        public static bool SteamIle { get; private set; }

        /// <summary>Steam: lobinin sahibine (kurucu) Steam kimliğiyle bağlan (SteamNet.LobiyeKatil çağırır).</summary>
        public static bool KatilSteam(ulong kurucuSteamId)
        {
            if (Acik) return false;
            Hazirla();
            OturumuTemizle();
            kendimAyrildim = false;
            SteamIle = true;
            steamT.hedefSteamId = kurucuSteamId;
            nm.NetworkConfig.NetworkTransport = steamT;
            oturumAdi = Ad;
            nm.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes($"BP|{PROTOKOL}|{oturumAdi}");
            if (!nm.StartClient()) { Durum("Steam bağlantısı başlatılamadı."); return false; }
            MesajlariKaydet();
            Durum("Kurucuya Steam üzerinden bağlanılıyor...");
            return true;
        }

        /// <summary>Kurucunun IP adresine bağlan.</summary>
        public static bool Katil(string ip)
        {
            if (Acik) return false;
            ip = (ip ?? "").Trim();
            if (ip == "" || ip.ToLowerInvariant() == "localhost") ip = "127.0.0.1";
            if (!System.Net.IPAddress.TryParse(ip, out _)) { Durum("IP adresi geçersiz: " + ip); return false; }
            Hazirla();
            OturumuTemizle();
            kendimAyrildim = false;
            SteamIle = false;
            nm.NetworkConfig.NetworkTransport = utp;
            SonIp = ip;
            utp.SetConnectionData(ip, PORT);
            oturumAdi = Ad;
            nm.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes($"BP|{PROTOKOL}|{oturumAdi}");
            if (!nm.StartClient()) { Durum("Bağlantı başlatılamadı."); return false; }
            MesajlariKaydet();
            Durum($"{ip} adresine bağlanılıyor...");
            return true;
        }

        /// <summary>Oturumdan çık (kurucu çıkarsa ofis kapanır, herkes düşer).</summary>
        public static void Ayril()
        {
            if (nm == null || !nm.IsListening) return;
            bool kurucuydu = nm.IsServer;
            kendimAyrildim = true;
            nm.Shutdown();
            if (SteamIle) SteamNet.LobidenCik();
            OturumuTemizle();
            Durum(kurucuydu ? "Ofis kapatıldı." : "Ofisten ayrıldın.");
        }

        static void OturumuTemizle()
        {
            oyuncular.Clear();
            konumlar.Clear();
            vardiyaSuruyor = false; vardiyaBolum = -1;
        }

        /// <summary>Lobide görünen durum yazısını değiştirir.</summary>
        public static void Durum(string s)
        {
            durum = s;
            Debug.Log("[Ağ] " + s);
            Degisti?.Invoke();
        }

        // ===================== Bağlantı olayları =====================

        /// <summary>Kurucu: gelen bağlantıyı kabul eder ya da nedeniyle geri çevirir.</summary>
        static void Onay(NetworkManager.ConnectionApprovalRequest istek, NetworkManager.ConnectionApprovalResponse cevap)
        {
            cevap.CreatePlayerObject = false;
            // Kurucunun kendisi
            if (istek.ClientNetworkId == nm.LocalClientId) { cevap.Approved = true; return; }
            var parca = Encoding.UTF8.GetString(istek.Payload ?? new byte[0]).Split('|');
            string red = null;
            if (parca.Length < 3 || parca[0] != "BP") red = "Bu bir Borsacı Paniği ofisi değil.";
            else if (parca[1] != PROTOKOL.ToString()) red = "Oyun sürümleri farklı. İkiniz de son sürümü kurun.";
            else if (oyuncular.Count >= AZAMI) red = $"Ofis dolu ({AZAMI} kişi).";
            cevap.Approved = red == null;
            cevap.Reason = red ?? "";
            if (red != null) { Debug.Log("[Ağ] Bağlantı reddedildi: " + red); return; }
            string ad = Temizle(parca[2]);
            if (ad == "") ad = "Stajyer";
            // Aynı adla iki kişi olmasın
            string asil = ad; int n = 2;
            while (oyuncular.Any(o => o.ad == ad)) ad = $"{asil} {n++}";
            oyuncular.Add(new NetPlayer { id = istek.ClientNetworkId, ad = ad });
        }

        static void Baglandi(ulong id)
        {
            if (nm.IsServer)
            {
                if (id == nm.LocalClientId) return;
                Durum($"{AdBul(id)} ofise girdi.");
                ListeYolla();
            }
            else if (id == nm.LocalClientId) Durum("Ofise bağlandın.");
        }

        static void Koptu(ulong id)
        {
            if (nm.IsServer)
            {
                if (id == nm.LocalClientId) return;
                string ad = AdBul(id);
                oyuncular.RemoveAll(o => o.id == id);
                konumlar.Remove(id);
                Durum($"{ad} ofisten çıktı.");
                ListeYolla();
            }
            else if (!kendimAyrildim && (id == nm.LocalClientId || id == NetworkManager.ServerClientId))
            {
                // Reddedildik ya da kurucu gitti
                string neden = string.IsNullOrEmpty(nm.DisconnectReason) ? "Bağlantı koptu (ofis kapanmış olabilir)." : nm.DisconnectReason;
                OturumuTemizle();
                Durum(neden);
            }
        }

        static void Kapandi()
        {
            if (SteamIle) SteamNet.LobidenCik();   // bağlantı koptuysa Steam lobisinde de kalınmaz
            OturumuTemizle();
            Degisti?.Invoke();
        }

        // ===================== Mesajlar =====================

        /// <summary>Oyunun diğer parçalarının mesaj dinleyicileri (ad → işleyici). Oturum açılınca hepsi kaydedilir.</summary>
        static readonly Dictionary<string, Action<ulong, FastBufferReader>> dinleyiciler = new Dictionary<string, Action<ulong, FastBufferReader>>();

        /// <summary>Bir mesajı dinle. İşleyici gönderenin numarasını ve okuyucuyu alır. Oturum açıkken de eklenebilir.</summary>
        public static void Dinle(string ad, Action<ulong, FastBufferReader> isleyici)
        {
            dinleyiciler[ad] = isleyici;
            if (Acik) nm.CustomMessagingManager.RegisterNamedMessageHandler(ad, (g, r) => isleyici(g, r));
        }

        static void MesajlariKaydet()
        {
            var cm = nm.CustomMessagingManager;
            cm.RegisterNamedMessageHandler(MSJ_LISTE, ListeGeldi);
            foreach (var kv in dinleyiciler)
            {
                var f = kv.Value;
                cm.RegisterNamedMessageHandler(kv.Key, (g, r) => f(g, r));
            }
        }

        /// <summary>Kurucu: oyuncu listesini ve vardiya durumunu istemcilere yollar.</summary>
        public static void ListeYolla()
        {
            if (!Kurucu) { Degisti?.Invoke(); return; }
            using var w = new FastBufferWriter(256, Allocator.Temp, 4096);
            w.WriteValueSafe(oyuncular.Count);
            foreach (var o in oyuncular) { w.WriteValueSafe(o.id); w.WriteValueSafe(o.ad); }
            w.WriteValueSafe(vardiyaSuruyor); w.WriteValueSafe(vardiyaBolum); w.WriteValueSafe(vardiyaNo); w.WriteValueSafe(vardiyaKisi);
            HerkeseYolla(MSJ_LISTE, w);
            Degisti?.Invoke();
        }

        static void ListeGeldi(ulong gonderen, FastBufferReader r)
        {
            if (nm.IsServer) return;
            r.ReadValueSafe(out int n);
            oyuncular.Clear();
            for (int i = 0; i < n; i++)
            {
                r.ReadValueSafe(out ulong id);
                r.ReadValueSafe(out string ad);
                oyuncular.Add(new NetPlayer { id = id, ad = ad });
            }
            r.ReadValueSafe(out vardiyaSuruyor); r.ReadValueSafe(out vardiyaBolum); r.ReadValueSafe(out vardiyaNo); r.ReadValueSafe(out vardiyaKisi);
            foreach (var id in konumlar.Keys.Where(k => oyuncular.All(o => o.id != k)).ToList()) konumlar.Remove(id);
            Degisti?.Invoke();
        }

        /// <summary>Kurucu: bağlı istemcilerin hepsine yollar. kendineDe: kurucunun kendi işleyicisi de hemen çalışır.</summary>
        public static void HerkeseYolla(string ad, FastBufferWriter w, NetworkDelivery teslim = NetworkDelivery.ReliableFragmentedSequenced, bool kendineDe = false)
        {
            if (!Kurucu) return;
            foreach (var id in nm.ConnectedClientsIds)
                if (id != nm.LocalClientId) nm.CustomMessagingManager.SendNamedMessage(ad, id, w, teslim);
            if (kendineDe) YereldeCalistir(ad, w);
        }

        /// <summary>Kurucu: tek bir istemciye yollar (kendisiyse işleyici burada çalışır).</summary>
        public static void Yolla(ulong hedef, string ad, FastBufferWriter w, NetworkDelivery teslim = NetworkDelivery.ReliableSequenced)
        {
            if (!Kurucu) return;
            if (hedef == nm.LocalClientId) YereldeCalistir(ad, w);
            else if (nm.ConnectedClientsIds.Contains(hedef)) nm.CustomMessagingManager.SendNamedMessage(ad, hedef, w, teslim);
        }

        /// <summary>Kurucuya yollar. Kurucu kendisiyse işleyici hemen burada çalışır (ağa çıkmaz).</summary>
        public static void KurucuyaYolla(string ad, FastBufferWriter w, NetworkDelivery teslim = NetworkDelivery.ReliableSequenced)
        {
            if (!Acik) return;
            if (nm.IsServer) YereldeCalistir(ad, w);
            else nm.CustomMessagingManager.SendNamedMessage(ad, NetworkManager.ServerClientId, w, teslim);
        }

        static void YereldeCalistir(string ad, FastBufferWriter w)
        {
            if (!dinleyiciler.TryGetValue(ad, out var f)) return;
            using var r = new FastBufferReader(w, Allocator.Temp);
            f(nm.LocalClientId, r);
        }

        /// <summary>Yeni vardiya: numara artar, herkes listeyle öğrenir (kurucu).</summary>
        public static void VardiyaDurumu(bool suruyor, int bolum)
        {
            if (!Kurucu) return;
            if (suruyor) { vardiyaNo++; vardiyaKisi = Mathf.Max(1, oyuncular.Count); }
            vardiyaSuruyor = suruyor; vardiyaBolum = suruyor ? bolum : -1;
            if (!suruyor) konumlar.Clear();
            ListeYolla();
        }

        // ===================== Yardımcılar =====================

        /// <summary>Bu bilgisayarın yerel ağ adresleri (kurucu, arkadaşlarına bunlardan birini söyler).</summary>
        public static List<string> YerelAdresler()
        {
            var liste = new List<string>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    // Sanal bağdaştırıcılar (WSL, Hyper-V, VirtualBox, VMware) arkadaşları yanıltmasın
                    string tanim = (ni.Name + " " + ni.Description).ToLowerInvariant();
                    if (new[] { "vethernet", "hyper-v", "virtualbox", "vmware", "wsl", "docker", "loopback" }.Any(tanim.Contains)) continue;
                    foreach (var a in ni.GetIPProperties().UnicastAddresses)
                        if (a.Address.AddressFamily == AddressFamily.InterNetwork) liste.Add(a.Address.ToString());
                }
            }
            catch (Exception e) { Debug.LogWarning("[Ağ] Yerel adresler okunamadı: " + e.Message); }
            return liste.Distinct().ToList();
        }
    }
}
