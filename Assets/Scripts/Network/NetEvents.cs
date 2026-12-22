using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Olay yayını (yol haritası 3. adım): kurucuda simülasyon sürerken çalan sesler, altyazılar, bildirimler, SPK yazısı,
    /// müfettişin kırmızı flaşı ve görsel efektler istemcilere de gider. Ses ve Hud fonksiyonları başında buraya sorar:
    /// dönen değer "bu olay burada da çalışsın mı" demektir.
    ///
    /// Kişisel olaylar: bir oyuncunun kendi eylemine verilen cevap altyazıları ("Elektrik yok. Önce şartel.") yalnız ona gider.
    /// Eylem işlenirken <see cref="eylemSahibi"/> o oyuncudur; zamanlayıcıyla sonradan gelenler yine herkese gider.
    /// Menü ve arayüz animasyonu sesleri <see cref="Yerelde"/> içinde çalar, yayılmaz.
    /// </summary>
    public static class NetEvents
    {
        public const string MSJ = "bp.olay";
        public const ulong HERKES = ulong.MaxValue;

        enum EventKind : byte { Ses, Altyazi, Bildir, Goruldu, Spk, Konus, Efekt }

        /// <summary>Şu an işlenen eylemin sahibi (HERKES: simülasyonun kendisi).</summary>
        public static ulong eylemSahibi = HERKES;
        static int yerel;

        /// <summary>Kurucu vardiyada ve simülasyon sürüyor: olaylar yayılır.</summary>
        public static bool Yayinla => yerel == 0 && NetSession.Kurucu && Game.O != null && Game.O.agVardiya && Game.O.oyun.durum == "oyun";

        /// <summary>İçindeki olaylar yalnız bu bilgisayarda çalışır (menü sesleri, oyun sonu, oyuna giriş).</summary>
        public static void Yerelde(Action a)
        {
            yerel++;
            try { a(); }
            finally { yerel--; }
        }

        /// <summary>Bir oyuncunun eylemini işle: cevap altyazıları yalnız ona gider.</summary>
        public static void Eylem(ulong sahip, Action a)
        {
            var once = eylemSahibi;
            eylemSahibi = sahip;
            try { a(); }
            finally { eylemSahibi = once; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Kur() => NetSession.Dinle(MSJ, Geldi);

        // ===================== Kancalar (true: burada da çalışsın) =====================

        public static bool Ses(string ad, float hacim) => Yolla(EventKind.Ses, false, w => { w.WriteValueSafe(ad); w.WriteValueSafe(hacim); });

        public static bool Altyazi(string metin, string kim, float sure) =>
            Yolla(EventKind.Altyazi, true, w => { w.WriteValueSafe(metin ?? ""); w.WriteValueSafe(kim ?? ""); w.WriteValueSafe(sure); });

        public static bool Bildir(string yazi, bool kirmizi) => Yolla(EventKind.Bildir, false, w => { w.WriteValueSafe(yazi ?? ""); w.WriteValueSafe(kirmizi); });

        /// <summary>Müfettişin kırmızı flaşı: yalnız yakalanan oyuncuda (eylem sahibi).</summary>
        public static bool Goruldu()
        {
            bool burada = Yolla(EventKind.Goruldu, true, w => { });
            if (burada) yerelGoruldu++;
            return burada;
        }

        /// <summary>Test için: bu bilgisayarda çıkan kırmızı flaş sayısı.</summary>
        public static int yerelGoruldu;

        public static bool Spk(string ad, string aciklama, int sira, int azami) =>
            Yolla(EventKind.Spk, false, w => { w.WriteValueSafe(ad ?? ""); w.WriteValueSafe(aciklama ?? ""); w.WriteValueSafe(sira); w.WriteValueSafe(azami); });

        public static bool Konus(string metin, float hiz) => Yolla(EventKind.Konus, false, w => { w.WriteValueSafe(metin ?? ""); w.WriteValueSafe(hiz); });

        /// <summary>Görsel efekt (öğütücü konfetisi, damacana sıçraması...): Game.AgEfekt çizer.</summary>
        public static bool Efekt(byte tur, int deger) => Yolla(EventKind.Efekt, false, w => { w.WriteValueSafe(tur); w.WriteValueSafe(deger); });

        static bool Yolla(EventKind t, bool kisisel, Action<FastBufferWriter> yaz)
        {
            if (!Yayinla) return true;
            ulong hedef = kisisel ? eylemSahibi : HERKES;
            if (hedef == NetSession.BenimId) return true;   // kurucunun kendi eylemi: yalnız kendisi görür
            using var w = new FastBufferWriter(128, Allocator.Temp, 8192);
            w.WriteValueSafe((byte)t);
            yaz(w);
            if (hedef == HERKES) { NetSession.HerkeseYolla(MSJ, w, NetworkDelivery.ReliableSequenced); return true; }
            NetSession.Yolla(hedef, MSJ, w, NetworkDelivery.ReliableSequenced);
            return false;
        }

        // ===================== İstemci: gelen olayı oynat =====================

        /// <summary>Test için: istemcinin aldığı olay sayısı ve son bildirim.</summary>
        public static int alinan;
        public static string sonBildir = "";

        static void Geldi(ulong gonderen, FastBufferReader r)
        {
            if (NetSession.Kurucu || Game.O == null || !Game.O.agVardiya) return;
            r.ReadValueSafe(out byte t);
            alinan++;
            switch ((EventKind)t)
            {
                case EventKind.Ses:
                    r.ReadValueSafe(out string ad); r.ReadValueSafe(out float h);
                    BorsaciPanigi.GameAudio.Oynat(ad, h);
                    break;
                case EventKind.Altyazi:
                    r.ReadValueSafe(out string metin); r.ReadValueSafe(out string kim); r.ReadValueSafe(out float sure);
                    Hud.Altyazi(metin, kim, sure);
                    break;
                case EventKind.Bildir:
                    r.ReadValueSafe(out string yazi); r.ReadValueSafe(out bool kirmizi);
                    sonBildir = yazi;
                    Hud.Bildir(yazi, kirmizi);
                    break;
                case EventKind.Goruldu:
                    Hud.Goruldu();
                    break;
                case EventKind.Spk:
                    r.ReadValueSafe(out string sad); r.ReadValueSafe(out string acik); r.ReadValueSafe(out int sira); r.ReadValueSafe(out int azami);
                    Hud.SpkTedbiri(sad, acik, sira, azami);
                    break;
                case EventKind.Konus:
                    r.ReadValueSafe(out string km); r.ReadValueSafe(out float hiz);
                    Speech.Konus(km, hiz);
                    break;
                case EventKind.Efekt:
                    r.ReadValueSafe(out byte et); r.ReadValueSafe(out int deger);
                    Game.O.AgEfekt(et, deger);
                    break;
            }
        }
    }
}
