using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Odanın ilk yerleşimi (HTML sürümündeki KONUM). Sadece "Sahneyi Kur" aracı ve test kullanır;
    /// oyun çalışırken her şey sahnedeki nesnelerin konumundan okunur.
    /// HTML sağ elli (kamera -Z'ye bakar), Unity sol elli: V(x, y, z) = (x, y, -z).
    /// </summary>
    public static class UILayout
    {
        public static readonly Vector2[] MASALAR = { new Vector2(-4.2f, -1.0f), new Vector2(-1.2f, -1.0f), new Vector2(-4.2f, 2.0f), new Vector2(-1.2f, 2.0f) };
        public static readonly int[] BILGISAYAR_MASALARI = { 0, 1, 2 };
        public const int TELEFON_MASASI = 3;
        public static readonly Vector2 TERMINAL = new Vector2(3.6f, -4.45f);
        public static readonly Vector2 OGUTUCU = new Vector2(6.3f, -4.4f);
        public static readonly Vector2 DOLAP = new Vector2(6.55f, -2.6f);
        public static readonly Vector2 SEBIL = new Vector2(7.65f, 4.4f);
        public static readonly float[] RAFLAR = { -3.6f, -2.4f, -1.2f, 0.0f };
        public static readonly Vector3 SARTEL = new Vector3(9.0f, 1.45f, -4.9f);
        public static readonly Vector3 TV = new Vector3(-6.62f, 2.25f, -2.0f);
        public static readonly Vector2[] DOSYA_NOKTALARI = { new Vector2(-6.45f, -4.45f), new Vector2(-6.45f, 3.4f), new Vector2(4.9f, 4.5f), new Vector2(1.6f, -4.5f), new Vector2(6.4f, 1.6f), new Vector2(-2.6f, 4.5f) };
        public static readonly Vector2 BASLANGIC = new Vector2(1.2f, 3.4f);
        public static readonly Vector2[] TAVAN_ISIKLARI = { new Vector2(-4.5f, -2.5f), new Vector2(-4.5f, 2.5f), new Vector2(1.5f, -2.5f), new Vector2(1.5f, 2.5f), new Vector2(9.0f, -1.5f) };

        /// <summary>HTML koordinatından Unity koordinatına.</summary>
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, -z);
        public static Vector3 V(Vector3 h) => new Vector3(h.x, h.y, -h.z);
        /// <summary>Unity konumunun HTML karşılığı.</summary>
        public static Vector3 H(Vector3 u) => new Vector3(u.x, u.y, -u.z);
    }
}
