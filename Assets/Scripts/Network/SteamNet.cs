using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Steam lobileri (yol haritası 8. adım; rapor: NGO + Facepunch + Steam lobileri + Steam Datagram Relay).
    /// Kurucu arkadaşlara açık bir Steam lobisi kurar ve NGO'yu Steam taşıyıcısıyla (SteamTasiyici) başlatır; arkadaşlarını
    /// Steam arayüzünden davet eder. Davet edilen oyuncu (oyun açık ve Online mod ekranına bir kez girmişse) daveti kabul
    /// edince lobiye girer, lobinin sahibine Steam kimliğiyle bağlanır. IP gerekmez, port açılmaz, IP adresleri görünmez.
    ///
    /// Steam yalnız Online moda girilince açılır (tek oyunculu oyun Steam'e dokunmaz). Şimdilik Valve'ın deneme uygulaması
    /// Spacewar (480) kullanılır: arkadaşlar oyunu "Spacewar oynuyor" diye görür. Kendi App ID'miz alınınca UYGULAMA değişir.
    /// </summary>
    public static class SteamNet
    {
        /// <summary>Steam uygulama numarası. 480 = Spacewar (Valve'ın herkese açık deneme uygulaması).</summary>
        public const uint UYGULAMA = 480;
        const string OYUN_ANAHTARI = "borsacipanigi";

        /// <summary>Steam açılmayacak (ağ testleri IP ile çalışır, oyuncunun Steam hesabına dokunmaz).</summary>
        public static bool kapali;

        static bool acildi, denendi;
        /// <summary>Steam'in durumu (lobide gösterilir).</summary>
        public static string durum = "";
        /// <summary>İçinde bulunulan Steam lobisi.</summary>
        public static Lobby? lobi;

        public static bool Hazir => acildi && SteamClient.IsValid;

        /// <summary>
        /// Steam arayüzü (Shift+Tab, Steam'in davet penceresi) bu süreçte çalışıyor mu? Steam arayüzü yalnız Steam'in
        /// başlattığı oyunlara bağlanır (Unity grafik sistemi betiklerden önce kurulur): exe doğrudan açılınca ya da deneme
        /// App ID'si (480) ile false olur. O yüzden davetler oyunun kendi listesinden gönderilir ve alınır.
        /// </summary>
        public static bool ArayuzVar => Hazir && SteamUtils.IsOverlayEnabled;

        /// <summary>Bu oyunda gelen bir Steam daveti.</summary>
        public class IncomingInvite { public Friend kimden; public Lobby lobi; public float zaman; }
        /// <summary>Gelen davetler (en yenisi sonda; 10 dakikadan eskiler düşer).</summary>
        public static readonly List<IncomingInvite> davetler = new List<IncomingInvite>();

        static List<Friend> arkadasOnbellek = new List<Friend>();
        static float arkadasZaman = -99;

        /// <summary>Çevrimiçi Steam arkadaşları (bu oyunu/Spacewar'ı oynayanlar önce). 2 sn'de bir yenilenir.</summary>
        public static List<Friend> CevrimiciArkadaslar()
        {
            if (!Hazir) return arkadasOnbellek;
            if (Time.realtimeSinceStartup - arkadasZaman < 2f) return arkadasOnbellek;
            arkadasZaman = Time.realtimeSinceStartup;
            try
            {
                arkadasOnbellek = SteamFriends.GetFriends().Where(f => f.IsOnline)
                    .OrderByDescending(f => f.IsPlayingThisGame).ThenBy(f => f.Name).ToList();
            }
            catch (Exception e) { Debug.LogWarning("[Steam] Arkadaş listesi: " + e.Message); }
            return arkadasOnbellek;
        }

        /// <summary>Arkadaşın içinde olduğu Steam lobisi (oyundaysa; yoksa null). Katılınca bizim ofisimiz mi diye bakılır.</summary>
        public static Lobby? ArkadasLobisi(Friend f)
        {
            try { return f.IsPlayingThisGame ? f.GameInfo?.Lobby : null; }
            catch { return null; }
        }

        /// <summary>Kurucu: arkadaşa Steam üzerinden davet yollar (Steam arayüzü gerekmez; arkadaşın sohbetine ve oyununa düşer).</summary>
        public static bool ArkadasDavet(Friend f)
        {
            if (!lobi.HasValue || !Hazir) return false;
            bool ok = lobi.Value.InviteFriend(f.Id);
            NetSession.Durum(ok ? $"{f.Name} davet edildi. Oyunu açıp Online moda girince daveti görecek." : $"{f.Name} davet edilemedi.");
            return ok;
        }
        public static string Ad => Hazir ? SteamClient.Name : null;

        /// <summary>Steam'i açar (bir kez dener). Steam çalışmıyor ya da giriş yapılmamışsa false.</summary>
        public static bool Ac()
        {
            if (acildi) return SteamClient.IsValid;
            if (denendi || kapali) return false;
            denendi = true;
            try
            {
                SteamClient.Init(UYGULAMA, false);
                acildi = true;
                SteamNetworkingUtils.InitRelayNetworkAccess();
                SteamFriends.OnGameLobbyJoinRequested += (l, arkadas) => LobiyeKatil(l);
                // Oyun açıkken gelen davet: lobi ekranında "X seni çağırıyor [KATIL]" olarak görünür
                SteamMatchmaking.OnLobbyInvite += (f, l) =>
                {
                    davetler.RemoveAll(d => d.kimden.Id == f.Id || Time.realtimeSinceStartup - d.zaman > 600);
                    davetler.Add(new IncomingInvite { kimden = f, lobi = l, zaman = Time.realtimeSinceStartup });
                    NetSession.Durum($"{f.Name} seni ofisine çağırıyor.");
                };
                var go = new GameObject("SteamNet");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<Pump>();
                durum = $"Steam açık: {SteamClient.Name}";
                Debug.Log("[Steam] " + durum);
                KomutSatirindanKatil();
            }
            catch (Exception e)
            {
                durum = "Steam açılamadı: Steam çalışıyor ve giriş yapılmış olmalı.";
                Debug.LogWarning("[Steam] " + e.Message);
            }
            return acildi;
        }

        /// <summary>Steam geri çağrılarını her kare çalıştırır, oyun kapanırken Steam'i kapatır.</summary>
        class Pump : MonoBehaviour
        {
            void Update() { if (SteamClient.IsValid) SteamClient.RunCallbacks(); }
            void OnApplicationQuit() => Kapat();
        }

        public static void Kapat()
        {
            LobidenCik();
            if (acildi) { try { SteamClient.Shutdown(); } catch { } }
            acildi = false;
        }

        // ===================== Kurucu =====================

        /// <summary>Arkadaşlara açık Steam lobisi kurar ve ofisi Steam üzerinden açar.</summary>
        public static async void OfisKur()
        {
            if (NetSession.Acik) return;
            if (!Ac()) { NetSession.Durum(durum); return; }
            NetSession.Durum("Steam lobisi kuruluyor...");
            Lobby? sonuc = null;
            try { sonuc = await SteamMatchmaking.CreateLobbyAsync(NetSession.AZAMI); }
            catch (Exception e) { Debug.LogWarning("[Steam] " + e.Message); }
            if (!sonuc.HasValue) { NetSession.Durum("Steam lobisi kurulamadı."); return; }
            var l = sonuc.Value;
            l.SetFriendsOnly();
            l.SetJoinable(true);
            l.SetData("oyun", OYUN_ANAHTARI);
            l.SetData("protokol", NetSession.PROTOKOL.ToString());
            lobi = l;
            if (!NetSession.KurucuOl(steamIle: true)) { LobidenCik(); return; }
            NetSession.Durum("Steam ofisi kuruldu. Arkadaşlarını sağdaki listeden davet et.");
        }

        /// <summary>Steam arayüzünde arkadaş davet penceresini açar (yalnız Steam arayüzü çalışıyorsa; bkz. ArayuzVar).</summary>
        public static void Davet()
        {
            if (!lobi.HasValue || !Hazir) return;
            if (ArayuzVar) SteamFriends.OpenGameInviteOverlay(lobi.Value.Id);
            else NetSession.Durum("Steam arayüzü bu oyunda açılmıyor: arkadaşını aşağıdaki listeden davet et.");
        }

        // ===================== Katılımcı =====================

        /// <summary>Davet kabul edildi ya da oyun "+connect_lobby" ile açıldı: lobiye gir, sahibine bağlan.</summary>
        public static async void LobiyeKatil(Lobby l)
        {
            if (NetSession.Acik) { NetSession.Durum("Önce bulunduğun ofisten ayrıl, sonra daveti yeniden kabul et."); return; }
            // Tek oyunculu mesai sürerken davet ekranı açılmaz
            if (Game.O != null && !Game.O.agVardiya && Game.O.oyun.durum == "oyun") return;
            NetLobby.Hazirla();
            Hud.Goster("online");
            NetSession.Durum("Steam lobisine giriliyor...");
            RoomEnter giris;
            try { giris = await l.Join(); }
            catch (Exception e) { NetSession.Durum("Lobiye girilemedi: " + e.Message); return; }
            if (giris != RoomEnter.Success) { NetSession.Durum("Lobiye girilemedi: " + giris); return; }
            if (l.GetData("oyun") != OYUN_ANAHTARI) { l.Leave(); NetSession.Durum("Bu bir Borsacı Paniği ofisi değil."); return; }
            if (l.GetData("protokol") != NetSession.PROTOKOL.ToString()) { l.Leave(); NetSession.Durum("Oyun sürümleri farklı. İkiniz de son sürümü kurun."); return; }
            lobi = l;
            if (!NetSession.KatilSteam(l.Owner.Id)) LobidenCik();
        }

        public static void LobidenCik()
        {
            if (lobi.HasValue) { try { lobi.Value.Leave(); } catch { } }
            lobi = null;
        }

        /// <summary>Steam, oyunu bir davetten açtıysa komut satırında "+connect_lobby &lt;numara&gt;" olur.</summary>
        static void KomutSatirindanKatil()
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "+connect_lobby");
            if (i >= 0 && i + 1 < a.Length && ulong.TryParse(a[i + 1], out ulong id)) LobiyeKatil(new Lobby(id));
        }
    }
}
