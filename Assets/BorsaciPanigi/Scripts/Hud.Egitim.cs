using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>İlk bölümün eğitimi: HUD'un üstünde "Stajyer El Kitabı" yapışkan notu ve hedefi gösteren ok.</summary>
    public static partial class Hud
    {
        const int EGITIM_KUTU = 10;

        /// <summary>Eğitim notunu gösterir. ok: "pager", "suphe", "gorev" ya da null.</summary>
        public static void Egitim(int adim, int toplam, string baslik, string metin, string ok, bool yeni)
        {
            if (B == null) return;
            Ac("egt", true);
            Ac("egt.tamam", false);
            Yaz("egt.baslik", "Stajyer el kitabı");
            Yaz("egt.adim", $"{adim + 1}/{toplam}");
            Yaz("egt.h", baslik);
            Yaz("egt.p", metin);
            Yaz("egt.alt", "Tab: el kitabını kapat · mesai saati durdu");
            for (int i = 0; i < EGITIM_KUTU; i++)
            {
                bool var_ = i < toplam;
                Ac($"egt.k{i}", var_); Ac($"egt.k{i}.dolgu", var_ && i < adim); Ac($"egt.k{i}.v", var_ && i < adim);
            }
            EgitimOk(ok);
            if (yeni) ArayuzAnimasyon.EgitimAdim(ok != null);
        }

        /// <summary>Adım tamamlandı: mor TAMAM mührü vurur.</summary>
        public static void EgitimTamam(int adim)
        {
            if (B == null) return;
            Ac("egt.tamam", true);
            Ac($"egt.k{adim}.v", true); Ac($"egt.k{adim}.dolgu", true);
            ArayuzAnimasyon.EgitimTamam(adim);
        }

        /// <summary>Eğitim notu hemen kaybolur (animasyonsuz; yeni oyun başlarken).</summary>
        public static void EgitimGizle() { if (B != null) Ac("egt", false); }

        public static void EgitimKapat()
        {
            if (B == null) return;
            ArayuzAnimasyon.EgitimKapat(() => Ac("egt", false));
        }

        /// <summary>Okun ucu hedefin yanına gelir: pager (sol alt), şüphe dosyaları (sağ üst), görev notu (sol üst).</summary>
        static void EgitimOk(string hedef)
        {
            var ok = B.R("egt.ok");
            if (ok == null) return;
            Ac("egt.ok", hedef != null);
            if (hedef == null) return;
            // ok çizimi sağ üstten sol alta iner; ucu kutunun sol altına yakın
            var hr = B.R(hedef == "pager" ? "hud.pager" : hedef == "suphe" ? "hud.suphe" : "hud.gorev");
            var kok = (RectTransform)ok.parent;
            Vector3[] k = new Vector3[4]; hr.GetWorldCorners(k);
            Vector2 sol = kok.InverseTransformPoint(k[0]), sag = kok.InverseTransformPoint(k[2]);
            var h = Rect.MinMaxRect(Mathf.Min(sol.x, sag.x), Mathf.Min(sol.y, sag.y), Mathf.Max(sol.x, sag.x), Mathf.Max(sol.y, sag.y));
            Vector2 boy = ok.sizeDelta;
            Vector2 merkez; float aci;
            if (hedef == "pager") { merkez = new Vector2(h.xMax + boy.x * 0.25f, h.yMax + boy.y * 0.45f); aci = 0; }
            else if (hedef == "suphe") { merkez = new Vector2(h.xMin - boy.x * 0.2f, h.yMin - boy.y * 0.45f); aci = 180; }
            else { merkez = new Vector2(h.xMax + boy.x * 0.4f, h.center.y - boy.y * 0.1f); aci = -45; }
            // ok, kökün sol üstüne bağlı (yerel koordinat: x sağa, y yukarı, kök sol üstü 0)
            ok.anchoredPosition = merkez - new Vector2(kok.rect.xMin, kok.rect.yMax);
            ok.localEulerAngles = new Vector3(0, 0, aci);
        }
    }
}
