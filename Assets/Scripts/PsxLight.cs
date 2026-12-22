using System;
using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// PSX shader'ının nokta ışığı. Sahnede taşınabilir; menzil Scene penceresinde küre olarak görünür.
    /// Oyun sırasında Game.cs "carpan" ile açıp kapatır (elektrik kesintisi, titreme, alarm).
    /// </summary>
    [ExecuteAlways]
    public class PsxLight : MonoBehaviour
    {
        public Color renk = new Color(0.95f, 0.88f, 0.62f);
        public float guc = 0.95f;
        public float menzil = 7.5f;
        [Tooltip("Editörde sönük dursun (alarm, flaş, TV gibi sadece oyunda yanan ışıklar)")]
        public bool sadeceOyunda;
        [NonSerialized] public float carpan = 1;

        public Vector4 Renk()
        {
            float k = guc * (Application.isPlaying ? carpan : sadeceOyunda ? 0 : 1);
            return new Vector4(renk.r * k, renk.g * k, renk.b * k, menzil);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(renk.r, renk.g, renk.b, 0.35f);
            Gizmos.DrawWireSphere(transform.position, menzil);
        }

        void OnDrawGizmos()
        {
            Gizmos.color = renk;
            Gizmos.DrawSphere(transform.position, 0.08f);
        }
    }
}
