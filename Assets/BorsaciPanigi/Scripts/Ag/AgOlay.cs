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
    public static class AgOlay
    {
        public const string MSJ = "bp.olay";
        public const ulong HERKES = ulong.MaxValue;

        enum Tur : byte { Ses, Altyazi, Bildir, Goruldu, Spk, Konus, Efekt }

        /// <summary>Şu an işlenen eylemin sahibi (HERKES: simülasyonun kendisi).</summary>
        public static ulong eylemSahibi = HERKES;
        static int yerel;

        /// <summary>Kurucu vardiyada ve simülasyon sürüyor: olaylar yayılır.</summary>
        public static bool Yayinla => yerel == 0 && Ag.Kurucu && Oyun.O != null && Oyun.O.agVardiya && Oyun.O.oyun.durum == "oyun";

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
        static void Kur() => Ag.Dinle(MSJ, Geldi);

        // ===================== Kancalar (true: burada da çalışsın) =====================

        public static bool Ses(string ad, float hacim) => Yolla(Tur.Ses, false, w => { w.WriteValueSafe(ad); w.WriteValueSafe(hacim); });

        public static bool Altyazi(string metin, string kim, float sure) =>
            Yolla(Tur.Altyazi, true, w => { w.WriteValueSafe(metin ?? ""); w.WriteValueSafe(kim ?? ""); w.WriteValueSafe(sure); });

        public static bool Bildir(string yazi, bool kirmizi) => Yolla(Tur.Bildir, false, w => { w.WriteValueSafe(yazi ?? ""); w.WriteValueSafe(kirmizi); });

        /// <summary>Müfettişin kırmızı flaşı: yalnız yakalanan oyuncuda (eylem sahibi).</summary>
        public static bool Goruldu()
        {
            bool burada = Yolla(Tur.Goruldu, true, w => { });
            if (burada) yerelGoruldu++;
            return burada;
        }

        /// <summary>Test için: bu bilgisayarda çıkan kırmızı flaş sayısı.</summary>
        public static int yerelGoruldu;

        public static bool Spk(string ad, string aciklama, int sira, int azami) =>
            Yolla(Tur.Spk, false, w => { w.WriteValueSafe(ad ?? ""); w.WriteValueSafe(aciklama ?? ""); w.WriteValueSafe(sira); w.WriteValueSafe(azami); });

        public static bool Konus(string metin, float hiz) => Yolla(Tur.Konus, false, w => { w.WriteValueSafe(metin ?? ""); w.WriteValueSafe(hiz); });

        /// <summary>Görsel efekt (öğütücü konfetisi, damacana sıçraması...): Oyun.AgEfekt çizer.</summary>
        public static bool Efekt(byte tur, int deger) => Yolla(Tur.Efekt, false, w => { w.WriteValueSafe(tur); w.WriteValueSafe(deger); });

        static bool Yolla(Tur t, bool kisisel, Action<FastBufferWriter> yaz)
        {
            if (!Yayinla) return true;
            ulong hedef = kisisel ? eylemSahibi : HERKES;
            if (hedef == Ag.BenimId) return true;   // kurucunun kendi eylemi: yalnız kendisi görür
            using var w = new FastBufferWriter(128, Allocator.Temp, 8192);
            w.WriteValueSafe((byte)t);
            yaz(w);
            if (hedef == HERKES) { Ag.HerkeseYolla(MSJ, w, NetworkDelivery.ReliableSequenced); return true; }
            Ag.Yolla(hedef, MSJ, w, NetworkDelivery.ReliableSequenced);
            return false;
        }

        // ===================== İstemci: gelen olayı oynat =====================

        /// <summary>Test için: istemcinin aldığı olay sayısı ve son bildirim.</summary>
        public static int alinan;
        public static string sonBildir = "";

        static void Geldi(ulong gonderen, FastBufferReader r)
        {
            if (Ag.Kurucu || Oyun.O == null || !Oyun.O.agVardiya) return;
            r.ReadValueSafe(out byte t);
            alinan++;
            switch ((Tur)t)
            {
                case Tur.Ses:
                    r.ReadValueSafe(out string ad); r.ReadValueSafe(out float h);
                    BorsaciPanigi.Ses.Oynat(ad, h);
                    break;
                case Tur.Altyazi:
                    r.ReadValueSafe(out string metin); r.ReadValueSafe(out string kim); r.ReadValueSafe(out float sure);
                    Hud.Altyazi(metin, kim, sure);
                    break;
                case Tur.Bildir:
                    r.ReadValueSafe(out string yazi); r.ReadValueSafe(out bool kirmizi);
                    sonBildir = yazi;
                    Hud.Bildir(yazi, kirmizi);
                    break;
                case Tur.Goruldu:
                    Hud.Goruldu();
                    break;
                case Tur.Spk:
                    r.ReadValueSafe(out string sad); r.ReadValueSafe(out string acik); r.ReadValueSafe(out int sira); r.ReadValueSafe(out int azami);
                    Hud.SpkTedbiri(sad, acik, sira, azami);
                    break;
                case Tur.Konus:
                    r.ReadValueSafe(out string km); r.ReadValueSafe(out float hiz);
                    Konusma.Konus(km, hiz);
                    break;
                case Tur.Efekt:
                    r.ReadValueSafe(out byte et); r.ReadValueSafe(out int deger);
                    Oyun.O.AgEfekt(et, deger);
                    break;
            }
        }
    }
}
