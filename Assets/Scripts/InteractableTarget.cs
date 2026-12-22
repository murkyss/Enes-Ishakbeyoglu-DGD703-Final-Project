using UnityEngine;

namespace BorsaciPanigi
{
    public enum InteractableType { Bilgisayar, Telefon, Terminal, Ogutucu, Sartel, Sebil, Sunucu, Modem, Sandalye }

    /// <summary>
    /// Etkileşim alanı (görünmez tetikleyici kutu). Bakılınca ipucu verir, E / tık ile kullanılır.
    /// Ne yapacağını "tur" belirler; "no" bilgisayar ya da sunucu kabininin sırası.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class InteractableTarget : MonoBehaviour
    {
        public InteractableType tur;
        [Tooltip("Bilgisayar veya sunucu kabini sırası (0'dan başlar)")] public int no = -1;
        [System.NonSerialized] public Interactable sabit;

        void OnDrawGizmos()
        {
            var b = GetComponent<BoxCollider>();
            if (b == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.81f, 0.29f, 0.25f);
            Gizmos.DrawWireCube(b.center, b.size);
        }
    }
}
