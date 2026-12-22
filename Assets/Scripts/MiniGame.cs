using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>Bilgisayardaki sahte haber minigame'leri; her bilgisayar açılışında biri rastgele gelir.</summary>
    public enum MiniGameType : byte { Daktilo, Zamanlama, Moderator }

    /// <summary>Bir karelik minigame girdisi: yazılan harfler, "yayınla" basışı (boşluk / E / tık), rakam tuşu (1-5, yoksa -1).</summary>
    public struct MiniGameInput
    {
        public string harfler;
        public bool bas;
        public int rakam;
    }

    /// <summary>
    /// Sahte haber minigame'i (yalnız oynayan oyuncunun bilgisayarında döner; online'da sonuç kurucuya gider, Game.Manipulation.cs).
    /// zorluk 0..1: bölüm ilerledikçe artar. Bitince kalite 0..1: haberin etkisi buna göre (0'a yakınsa haber tutmaz).
    /// </summary>
    public abstract class MiniGame
    {
        public MiniGameType tur;
        public float zorluk, t;
        public bool bitti;
        public float kalite;
        /// <summary>Bilgisayar ekranında yayınlanan manşet (daktiloda yazım hatalarıyla).</summary>
        public string manset;
        /// <summary>Bitiş nedeni (oyuncuya altyazı): "", "süre doldu", "çok yazım hatası"...</summary>
        public string sonuc = "";

        public abstract void Guncelle(float dt, MiniGameInput g);

        /// <summary>Kalan sürenin oranı (çubuk için, 0..1).</summary>
        public abstract float SureOran { get; }

        protected void Bitir(float k, string neden = "")
        {
            if (bitti) return;
            bitti = true;
            kalite = Mathf.Clamp01(k);
            sonuc = neden;
        }

        public static MiniGame Yeni(MiniGameType tur, float zorluk, string manset, int tohum)
        {
            var r = new System.Random(tohum);
            MiniGame m = tur switch
            {
                MiniGameType.Daktilo => new Typewriter(manset, zorluk, r),
                MiniGameType.Zamanlama => new Timing(zorluk, r),
                _ => new Moderator(manset, zorluk, r),
            };
            m.tur = tur; m.zorluk = zorluk;
            m.manset ??= manset;
            return m;
        }

        static readonly CultureInfo TR = new CultureInfo("tr-TR");
        public static string Buyuk(string s) => (s ?? "").ToUpper(TR);

        /// <summary>Türkçe harfler İngilizce klavyedeki karşılıklarıyla da kabul edilir (Ç = C, İ = I...).</summary>
        public static char Sade(char c)
        {
            c = char.ToUpper(c, TR);
            switch (c)
            {
                case 'Ç': return 'C';
                case 'Ş': return 'S';
                case 'Ğ': return 'G';
                case 'İ': case 'I': case 'ı': return 'I';
                case 'Ö': return 'O';
                case 'Ü': return 'U';
                default: return c;
            }
        }

        public static bool Yazilir(char c) => char.IsLetterOrDigit(c);
    }

    /// <summary>
    /// Manşet daktilosu: manşetin sıradaki harfi yanar, klavyede ona basılır. Yanlış tuş manşete yazım hatası olarak girer
    /// ("CEO KAÇTU!!!"), haber yine yayılır ama etkisi düşer; hata sınırı aşılırsa haber tutmaz.
    /// </summary>
    public class Typewriter : MiniGame
    {
        public readonly string metin;
        public readonly char[] gorunen;
        public readonly List<int> harfler = new List<int>();
        public readonly HashSet<int> hatali = new HashSet<int>();
        public int sira, hata;
        public readonly int hataSiniri;
        readonly float sure;

        public Typewriter(string manset, float zorluk, System.Random r)
        {
            // Kolayda manşetin ilk kelimeleri (8 harfe kadar), zorlaştıkça tamamı
            var kelimeler = Buyuk(manset).Split(' ');
            int azami = Mathf.RoundToInt(Mathf.Lerp(8, 18, zorluk));
            var sb = new StringBuilder();
            int say = 0;
            foreach (var k in kelimeler)
            {
                int n = 0;
                foreach (var c in k) if (Yazilir(c)) n++;
                if (sb.Length > 0 && say + n > azami) break;
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(k);
                say += n;
            }
            metin = sb.ToString();
            gorunen = metin.ToCharArray();
            for (int i = 0; i < metin.Length; i++) if (Yazilir(metin[i])) harfler.Add(i);
            hataSiniri = zorluk < 0.5f ? 3 : 2;
            sure = 2.5f + harfler.Count * Mathf.Lerp(0.85f, 0.55f, zorluk);
            manset = metin;
        }

        public override float SureOran => Mathf.Clamp01(1 - t / sure);
        /// <summary>Sıradaki harfin metindeki yeri (bittiyse -1).</summary>
        public int Siradaki => sira < harfler.Count ? harfler[sira] : -1;

        public override void Guncelle(float dt, MiniGameInput g)
        {
            if (bitti) return;
            t += dt;
            foreach (var c in g.harfler ?? "")
            {
                if (bitti || !Yazilir(c)) continue;
                int i = harfler[sira];
                if (Sade(c) != Sade(metin[i]))
                {
                    hata++;
                    hatali.Add(i);
                    gorunen[i] = Buyuk(c.ToString())[0];
                }
                sira++;
                if (hata > hataSiniri) { Bitir(0, "çok yazım hatası, haber tutmadı"); return; }
                if (sira >= harfler.Count)
                {
                    manset = new string(gorunen);
                    Bitir((1 - hata * 0.25f) * (0.85f + 0.15f * SureOran));
                    return;
                }
            }
            if (t >= sure)
            {
                float ilerleme = (float)sira / Mathf.Max(1, harfler.Count);
                manset = new string(gorunen, 0, Mathf.Min(gorunen.Length, Siradaki < 0 ? gorunen.Length : Siradaki)).Trim() + "...";
                Bitir(ilerleme < 0.5f ? 0 : ilerleme * 0.5f * (1 - hata * 0.25f), "süre doldu");
            }
        }
    }

    /// <summary>
    /// Zamanlama: haber üç gazeteye sırayla gönderilir; gidip gelen imleci yeşil bölgede durdur (boşluk / E / tık).
    /// Bölgenin ortasına ne kadar yakınsa o kadar iyi. Zorlaştıkça bölge daralır, imleç hızlanır.
    /// </summary>
    public class Timing : MiniGame
    {
        public static readonly string[] GAZETELER = { "SABAH POSTASI", "AKŞAM EKSPRES", "BORSA GÜNDEM" };
        public int tur_;
        public float imlec, bolge, genislik, tt;
        public readonly float[] puan = { -1, -1, -1 };
        /// <summary>Basıştan sonra kısa duraklama (sonuç görünsün).</summary>
        public float bekle;
        readonly float hiz;
        readonly System.Random r;
        const float TUR_SURE = 4f;

        public Timing(float zorluk, System.Random r)
        {
            this.r = r;
            genislik = Mathf.Lerp(0.24f, 0.13f, zorluk);
            hiz = Mathf.Lerp(0.85f, 1.5f, zorluk);
            YeniTur();
        }

        void YeniTur()
        {
            bolge = 0.2f + (float)r.NextDouble() * 0.6f;
            tt = (float)r.NextDouble();
        }

        public override float SureOran => bekle > 0 ? 1 : Mathf.Clamp01(1 - tt / TUR_SURE);

        public override void Guncelle(float dt, MiniGameInput g)
        {
            if (bitti) return;
            t += dt;
            if (bekle > 0)
            {
                bekle -= dt;
                if (bekle <= 0)
                {
                    tur_++;
                    if (tur_ >= puan.Length) { float top = 0; foreach (var p in puan) top += p; Bitir(top / puan.Length); return; }
                    YeniTur(); tt = 0;
                }
                return;
            }
            tt += dt;
            imlec = Mathf.PingPong(tt * hiz * 2, 1);
            if (g.bas || tt >= TUR_SURE)
            {
                float uzak = Mathf.Abs(imlec - bolge) / (genislik / 2);
                puan[tur_] = g.bas && uzak <= 1 ? Mathf.Lerp(1, 0.45f, uzak) : 0;
                bekle = 0.45f;
            }
        }
    }

    /// <summary>
    /// Moderatör kovalamaca: haber forumda birkaç başlıkla yayılır, moderatör başlıkları siler; silineni rakam tuşuyla hemen
    /// yeniden yapıştır. Süre boyunca yayında kalan başlık oranı kaliteyi belirler. Zorlaştıkça başlık çoğalır, moderatör hızlanır.
    /// </summary>
    public class Moderator : MiniGame
    {
        public readonly string[] basliklar;
        public readonly bool[] canli;
        public readonly float[] isik;
        public int sonSilinen = -1;
        float sonraki, toplam;
        readonly float sure, aralik;
        readonly System.Random r;

        public Moderator(string manset, float zorluk, System.Random r)
        {
            this.r = r;
            int n = zorluk < 0.5f ? 3 : 4;
            basliklar = new string[n];
            string m = Buyuk(manset);
            string[] ek = { "", " (İÇERİDEN)", " !!!", " ACİL" };
            for (int i = 0; i < n; i++) basliklar[i] = m + ek[i % ek.Length];
            canli = new bool[n];
            isik = new float[n];
            for (int i = 0; i < n; i++) canli[i] = true;
            sure = Mathf.Lerp(7f, 9f, zorluk);
            aralik = Mathf.Lerp(1.25f, 0.7f, zorluk);
            sonraki = 0.8f;
        }

        public override float SureOran => Mathf.Clamp01(1 - t / sure);

        public float Oran
        {
            get { int c = 0; foreach (var x in canli) if (x) c++; return (float)c / canli.Length; }
        }

        public override void Guncelle(float dt, MiniGameInput g)
        {
            if (bitti) return;
            t += dt;
            for (int i = 0; i < isik.Length; i++) isik[i] = Mathf.Max(0, isik[i] - dt * 3);
            if (g.rakam >= 1 && g.rakam <= canli.Length && !canli[g.rakam - 1]) { canli[g.rakam - 1] = true; isik[g.rakam - 1] = 1; }
            sonraki -= dt;
            if (sonraki <= 0)
            {
                sonraki = aralik * (0.75f + (float)r.NextDouble() * 0.5f);
                var adaylar = new List<int>();
                for (int i = 0; i < canli.Length; i++) if (canli[i]) adaylar.Add(i);
                if (adaylar.Count > 0) { sonSilinen = adaylar[r.Next(adaylar.Count)]; canli[sonSilinen] = false; }
            }
            toplam += Oran * dt;
            if (t >= sure) Bitir((toplam / t - 0.4f) / 0.55f);
        }
    }

    // ===================== Kırmızı hat: yatırımcı aramaları =====================

    public enum Answer : byte { Sakinlestir, Pompala, Dolandir }

    /// <summary>Arayan yatırımcı: hangi cevabı bekler, hangisinde paniğe kapılır.</summary>
    public class Caller
    {
        public string kim, soz;
        public Answer iyi, kotu;
    }

    /// <summary>Kırmızı telefondaki yatırımcı aramaları. Doğru cevap arayana göre değişir: okumak önemli.</summary>
    public static class InvestorHotline
    {
        /// <summary>Hat açıkken Mali Polis'in beklediği en uzun süre (sn); dolarsa "Alo? Alo?": en zayıf etki.</summary>
        public const float SURE = 8f;

        public static readonly Caller[] ARAYANLAR =
        {
            new Caller { kim = "Emekli öğretmen Nuri Bey", soz = "Evladım, bütün ikramiyem {kod}'da! Ne oluyor, söyle bana!", iyi = Answer.Sakinlestir, kotu = Answer.Pompala },
            new Caller { kim = "Altın günü grubu: Saadet Hanım", soz = "Kızların hepsi {kod} aldı! Şimdi ne diyeceğim ben onlara?", iyi = Answer.Sakinlestir, kotu = Answer.Pompala },
            new Caller { kim = "Spekülatör Tolga", soz = "Bu dip mi? Yükleneyim mi, kaçayım mı? Çabuk söyle!", iyi = Answer.Pompala, kotu = Answer.Sakinlestir },
            new Caller { kim = "TV gurusu Kâhin Kemal", soz = "Canlı yayındayım! {kod} için seyircilere ne diyeyim?", iyi = Answer.Pompala, kotu = Answer.Dolandir },
            new Caller { kim = "Ekonomi muhabiri", soz = "Ofisinize Mali Polis geldiği doğru mu? Bir açıklama alabilir miyim?", iyi = Answer.Dolandir, kotu = Answer.Pompala },
            new Caller { kim = "SPK'dan bir memur", soz = "Rutin bir arama... {kod} işlemlerinizde olağandışı bir durum var mı?", iyi = Answer.Dolandir, kotu = Answer.Sakinlestir },
        };

        static readonly string[][] CEVAPLAR =
        {
            new[] { "Geçici bir düzeltme efendim, panik yok.", "Uzun vadede herkes kazanır, merak etmeyin.", "Her şey kontrol altında, çayınızı için." },
            new[] { "Yarın büyük haber geliyor, sakın satmayın!", "Bu dip! Herkes alıyor, kaçırmayın!", "Hedef 500 dolar! Bende kalsın bu bilgi." },
            new[] { "Hat çok kötü... sizi duyamıyorum... cızzz...", "Ben stajyerim, yetkili toplantıda.", "Yanlış numara efendim, burası pastane." },
        };

        public static readonly string[] CEVAP_AD = { "sakinleştir", "pompala", "lafı dolandır" };

        public static string Soz(int arayan, string kod) => ARAYANLAR[arayan].soz.Replace("{kod}", kod ?? "");
        public static string CevapMetni(Answer c, int cesit) => CEVAPLAR[(int)c][Mathf.Abs(cesit) % CEVAPLAR[(int)c].Length];

        /// <summary>Seçilen cevap (null: süre doldu) bu arayan için ne kadar iyi: 2 iyi, 1 orta, 0 kötü, -1 cevapsız.</summary>
        public static int Derece(int arayan, Answer? c)
        {
            if (c == null) return -1;
            var a = ARAYANLAR[arayan];
            return c == a.iyi ? 2 : c == a.kotu ? 0 : 1;
        }
    }
}
