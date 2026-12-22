using System;
using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;
using Unity.Netcode;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Steam taşıyıcısı (yol haritası 8. adım): Netcode for GameObjects trafiğini Steam Datagram Relay (SDR) üzerinden taşır.
    /// Oyuncuların IP adresleri görünmez, port açmak gerekmez; kurucuya Steam kimliğiyle bağlanılır.
    /// Topluluk paketindeki FacepunchTransport'tan uyarlandı (Unity multiplayer-community-contributions, MIT; Nico Thomas,
    /// Floris van Onna; Facepunch.Steamworks: Garry Newman). Farkı: Steam'i bu sınıf açıp kapatmaz (AgSteam yönetir; lobi
    /// bağlantıdan önce de lazım), Facepunch.Steamworks 2.5.2 ile derlenir.
    /// </summary>
    public class SteamTransport : NetworkTransport, IConnectionManager, ISocketManager
    {
        /// <summary>İstemci: bağlanılacak kurucunun Steam kimliği (lobinin sahibi).</summary>
        [NonSerialized] public ulong hedefSteamId;

        ConnectionManager baglanti;   // istemci → kurucu
        SocketManager soket;          // kurucu ← istemciler
        readonly Dictionary<ulong, Connection> istemciler = new Dictionary<ulong, Connection>();
        byte[] tampon = new byte[4096];

        public override ulong ServerClientId => 0;

        public override void Initialize(NetworkManager networkManager = null) => istemciler.Clear();

        public override bool StartServer()
        {
            if (!SteamNet.Hazir) { Debug.LogWarning("[Steam] Steam açık değil, kurucu başlatılamadı."); return false; }
            soket = SteamNetworkingSockets.CreateRelaySocket<SocketManager>();
            soket.Interface = this;
            return true;
        }

        public override bool StartClient()
        {
            if (!SteamNet.Hazir || hedefSteamId == 0) { Debug.LogWarning("[Steam] Steam açık değil ya da kurucu belli değil."); return false; }
            baglanti = SteamNetworkingSockets.ConnectRelay<ConnectionManager>(hedefSteamId);
            baglanti.Interface = this;
            return true;
        }

        public override void Send(ulong clientId, ArraySegment<byte> data, NetworkDelivery delivery)
        {
            var tur = delivery == NetworkDelivery.Unreliable || delivery == NetworkDelivery.UnreliableSequenced ? SendType.Unreliable : SendType.Reliable;
            if (clientId == ServerClientId) baglanti?.Connection.SendMessage(data.Array, data.Offset, data.Count, tur);
            else if (istemciler.TryGetValue(clientId, out var c)) c.SendMessage(data.Array, data.Offset, data.Count, tur);
        }

        public override NetworkEvent PollEvent(out ulong clientId, out ArraySegment<byte> payload, out float receiveTime)
        {
            // Gelen mesajlar Receive içinde InvokeOnTransportEvent ile NGO'ya verilir
            baglanti?.Receive();
            soket?.Receive();
            clientId = 0;
            receiveTime = Time.realtimeSinceStartup;
            payload = default;
            return NetworkEvent.Nothing;
        }

        public override void DisconnectLocalClient() => baglanti?.Connection.Close();

        public override void DisconnectRemoteClient(ulong clientId)
        {
            if (!istemciler.TryGetValue(clientId, out var c)) return;
            c.Flush();
            c.Close();
            istemciler.Remove(clientId);
        }

        public override ulong GetCurrentRtt(ulong clientId) => 0;

        public override void Shutdown()
        {
            try
            {
                baglanti?.Close();
                soket?.Close();
            }
            catch (Exception e) { Debug.LogWarning("[Steam] Kapatırken: " + e.Message); }
            baglanti = null; soket = null;
            istemciler.Clear();
        }

        void Kopyala(IntPtr veri, int boy)
        {
            if (tampon.Length < boy) tampon = new byte[Math.Max(tampon.Length * 2, boy)];
            System.Runtime.InteropServices.Marshal.Copy(veri, tampon, 0, boy);
        }

        // ---- İstemci (ConnectionManager) ----
        void IConnectionManager.OnConnecting(ConnectionInfo info) { }
        void IConnectionManager.OnConnected(ConnectionInfo info) => InvokeOnTransportEvent(NetworkEvent.Connect, ServerClientId, default, Time.realtimeSinceStartup);
        void IConnectionManager.OnDisconnected(ConnectionInfo info) => InvokeOnTransportEvent(NetworkEvent.Disconnect, ServerClientId, default, Time.realtimeSinceStartup);

        void IConnectionManager.OnMessage(IntPtr data, int size, long messageNum, long recvTime, int channel)
        {
            Kopyala(data, size);
            InvokeOnTransportEvent(NetworkEvent.Data, ServerClientId, new ArraySegment<byte>(tampon, 0, size), Time.realtimeSinceStartup);
        }

        // ---- Kurucu (SocketManager) ----
        void ISocketManager.OnConnecting(Connection connection, ConnectionInfo info) => connection.Accept();

        void ISocketManager.OnConnected(Connection connection, ConnectionInfo info)
        {
            if (istemciler.ContainsKey(connection.Id)) return;
            istemciler.Add(connection.Id, connection);
            InvokeOnTransportEvent(NetworkEvent.Connect, connection.Id, default, Time.realtimeSinceStartup);
        }

        void ISocketManager.OnDisconnected(Connection connection, ConnectionInfo info)
        {
            if (istemciler.Remove(connection.Id))
                InvokeOnTransportEvent(NetworkEvent.Disconnect, connection.Id, default, Time.realtimeSinceStartup);
        }

        void ISocketManager.OnMessage(Connection connection, NetIdentity identity, IntPtr data, int size, long messageNum, long recvTime, int channel)
        {
            Kopyala(data, size);
            InvokeOnTransportEvent(NetworkEvent.Data, connection.Id, new ArraySegment<byte>(tampon, 0, size), Time.realtimeSinceStartup);
        }
    }
}
