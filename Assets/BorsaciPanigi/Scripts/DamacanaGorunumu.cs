using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Damacana sebilin üstündeyken ağzı aşağı (ters) durur, elde ya da yerdeyken dik görünür.
    /// Sadece görüntü çocuğunu çevirir; çarpışma kutusu ve fizik aynı kalır.
    /// Ters poz Enes'in sebil üstünde elle ayarladığı duruş, dik pozun yüksekliği tabana göre kendiliğinden bulunur.
    /// </summary>
    [DisallowMultipleComponent]
    public class DamacanaGorunumu : MonoBehaviour
    {
        [Tooltip("Çevrilecek görüntü (boşsa ilk çocuk)")] public Transform gorunum;

        [Header("Sebil üstünde (ters)")]
        public Vector3 tersKonum = new Vector3(0, 0.184f, 0);
        public Vector3 tersDonus = new Vector3(90, 0, 0);

        [Header("Elde / yerde (dik)")]
        public Vector3 dikDonus = new Vector3(270, 0, 0);

        [Tooltip("Görüntünün ölçeği (iki pozda da aynı)")] public float olcek = 98.54f;
        [Tooltip("Sebilin üstünden bu kadar yakınsa ters durur (m)")] public float sebilMesafe = 0.35f;

        Esya esya;
        BoxCollider kutu;
        Vector3 dikKonum;
        bool hazir, ters;

        void Awake()
        {
            esya = GetComponent<Esya>();
            kutu = GetComponent<BoxCollider>();
            if (gorunum == null && transform.childCount > 0) gorunum = transform.GetChild(0);
            Hazirla();
        }

        /// <summary>Dik pozda görüntünün tabanı çarpışma kutusunun tabanına otursun.</summary>
        void Hazirla()
        {
            if (gorunum == null) return;
            gorunum.localScale = Vector3.one * olcek;
            gorunum.localRotation = Quaternion.Euler(dikDonus);
            gorunum.localPosition = Vector3.zero;
            var r = gorunum.GetComponentInChildren<Renderer>();
            float taban = kutu != null ? kutu.center.y - kutu.size.y / 2 : 0;
            if (r != null)
            {
                float altYerel = r.bounds.min.y - transform.position.y;   // kök sadece y ekseninde döner
                dikKonum = new Vector3(0, taban - altYerel, 0);
            }
            hazir = true;
            Uygula(SebildeMi(), true);
        }

        bool SebildeMi()
        {
            var o = Oyun.O;
            if (o == null || o.sebilUstu == null) return false;
            if (o.oyun.elde == esya) return false;
            var d = transform.position - o.sebilUstu.position;
            return new Vector2(d.x, d.z).magnitude < sebilMesafe && d.y > -0.1f && d.y < 0.8f;
        }

        void LateUpdate()
        {
            if (!hazir) return;
            bool s = SebildeMi();
            if (s != ters) Uygula(s, false);
        }

        void Uygula(bool sebilde, bool zorla)
        {
            if (gorunum == null || (!zorla && sebilde == ters)) return;
            ters = sebilde;
            gorunum.localScale = Vector3.one * olcek;
            gorunum.localRotation = Quaternion.Euler(sebilde ? tersDonus : dikDonus);
            gorunum.localPosition = sebilde ? tersKonum : dikKonum;
        }
    }
}
