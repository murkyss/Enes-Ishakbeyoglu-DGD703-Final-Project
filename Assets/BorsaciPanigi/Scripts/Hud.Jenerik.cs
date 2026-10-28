using System;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Emeği geçenler: Mali Polis'in soruşturma dosyası. Satırlar daktilo gibi basılır.</summary>
    public static partial class Hud
    {
        /// <summary>Dosyanın içeriği (isimler ve kaynaklar burada değişir).</summary>
        static readonly string[] JENERIK =
        {
            "<b>ŞÜPHELİLER</b>",
            "Muhammed Furkan AKARSU — Game Designer",
            "Ahmet Batuhan DÜNDAR — Developer",
            "Enes İSHAKBEYOĞLU — Artist",
            "",
            "<b>SUÇ ALETLERİ</b>",
            "Ofis: PSX Style Opulent Office — valsekamerplant (CC0)",
            "Mutfak: PSX Kitchen Pack — Punga",
            "Karakterler ve ofis: Low Poly Office — Polygonal Mind",
            "Faks, telefon, kahve makinesi: Cosmos",
            "Hikâye fotoğrafları: Higgsfield ile üretildi",
            "Yazı tipleri: Google Fonts (SIL Open Font License)",
            "Ses efektleri ve menü müziği: kodla sentezlendi",
            "Motor: Unity 6",
            "",
            "Dosya kapatıldı. Şüpheli: bulunamadı.",
            "<b>TEŞEKKÜRLER STAJYER.</b>",
        };

        static Action jenerikBitti;
        static float jenT;
        static int jenSatir;

        public static bool JenerikOynuyor => Ekran == "jenerik";

        /// <summary>Dosyayı açar; Esc ya da (yazı bitince) Enter/tık ile kapanır ve bitince çağrılır.</summary>
        public static void Jenerik(Action bitince)
        {
            if (B == null) { bitince?.Invoke(); return; }
            jenerikBitti = bitince; jenT = 0; jenSatir = 0;
            var t = B.T("jen.metin"); if (t != null) t.text = "";
            Yaz("jen.ipucu", "Esc · Enter: menüye dön");
            Goster("jenerik");
        }

        static void JenerikYaz(int n)
        {
            jenSatir = Mathf.Clamp(n, 0, JENERIK.Length);
            var t = B.T("jen.metin");
            if (t != null) t.text = string.Join("\n", JENERIK, 0, jenSatir);
        }

        static void JenerikGuncelle(float dt, bool girdi)
        {
            jenT += dt;
            // kâğıt masaya oturduktan sonra satırlar sırayla basılır
            int n = Mathf.Clamp(Mathf.FloorToInt((jenT - 0.7f) / 0.17f) + 1, 0, JENERIK.Length);
            if (n > jenSatir)
            {
                JenerikYaz(n);
                if (JENERIK[n - 1].Length > 0 && Oyun.O != null && !Oyun.O.testModu) Ses.Tok(1.5f);
            }
            if (!girdi) return;
            if (Geri) { JenerikBitir(); return; }
            if (Tamam || Bas(KeyCode.Space)) JenerikIleri();
        }

        static void JenerikIleri()
        {
            if (jenSatir < JENERIK.Length) { JenerikYaz(JENERIK.Length); jenT = 99; }
            else JenerikBitir();
        }

        static void JenerikBitir()
        {
            var f = jenerikBitti; jenerikBitti = null;
            if (f != null) f(); else Goster("ana");
        }
    }
}
