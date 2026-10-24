using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Masada oturan meslektaşın ellerini klavyenin üstüne koyar (iki kemikli basit IK).
    /// Animatörün yazma klibi gövdeyi ve başı oynatır; eller her karede klavyeye çekilir, tuşa basar gibi hafifçe iner kalkar.
    /// Hedefler karakterin kendi uzayında saklanır, böylece karakter masasıyla birlikte taşınsa da doğru kalır.
    /// Editörde sahne kurulurken de bir kez uygulanır (sabit poz aynı görünsün).
    /// </summary>
    [DisallowMultipleComponent]
    public class KlavyeKollari : MonoBehaviour
    {
        [Tooltip("Sol elin hedefi (karakterin yerel uzayında)")] public Vector3 solYerel;
        [Tooltip("Sağ elin hedefi (karakterin yerel uzayında)")] public Vector3 sagYerel;
        [Tooltip("Tuşa basma hareketinin yüksekliği (m)")] public float basma = 0.012f;

        Transform solUst, solAlt, solEl, sagUst, sagAlt, sagEl;
        float faz;

        void Awake()
        {
            Bul();
            faz = Random.value * 10f;
        }

        public bool Bul()
        {
            var an = GetComponent<Animator>();
            if (an == null || !an.isHuman) return false;
            solUst = an.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            solAlt = an.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            solEl = an.GetBoneTransform(HumanBodyBones.LeftHand);
            sagUst = an.GetBoneTransform(HumanBodyBones.RightUpperArm);
            sagAlt = an.GetBoneTransform(HumanBodyBones.RightLowerArm);
            sagEl = an.GetBoneTransform(HumanBodyBones.RightHand);
            return solEl != null && sagEl != null;
        }

        void LateUpdate() => Uygula(Time.time + faz);

        /// <summary>Elleri hedeflere götürür. t: tuşa basma ritmi için zaman.</summary>
        public void Uygula(float t)
        {
            if (solEl == null && !Bul()) return;
            var tr = transform;
            var solB = Vector3.up * (Mathf.Max(0, Mathf.Sin(t * 11f)) * basma);
            var sagB = Vector3.up * (Mathf.Max(0, Mathf.Sin(t * 13f + 1.7f)) * basma);
            IkiKemik(solUst, solAlt, solEl, tr.TransformPoint(solYerel) + solB, DirsekYonu(-tr.right));
            IkiKemik(sagUst, sagAlt, sagEl, tr.TransformPoint(sagYerel) + sagB, DirsekYonu(tr.right));

            Vector3 DirsekYonu(Vector3 yan) => (-tr.up * 1.0f + yan * 0.55f - tr.forward * 0.25f).normalized;
        }

        /// <summary>Üst kol (a), ön kol (b), el (c): el hedefe ulaşır, dirsek verilen yöne bükülür, elin açısı korunur.</summary>
        public static void IkiKemik(Transform a, Transform b, Transform c, Vector3 hedef, Vector3 dirsekYonu)
        {
            if (a == null || b == null || c == null) return;
            var elDonus = c.rotation;
            Vector3 A = a.position, B = b.position, C = c.position;
            float lab = (B - A).magnitude, lbc = (C - B).magnitude;
            if (lab < 1e-4f || lbc < 1e-4f) return;
            var ah = hedef - A;
            float lat = Mathf.Clamp(ah.magnitude, 0.01f, lab + lbc - 0.001f);
            var yon = ah.normalized;
            var kutup = Vector3.ProjectOnPlane(dirsekYonu, yon);
            if (kutup.sqrMagnitude < 1e-6f) kutup = Vector3.ProjectOnPlane(Vector3.down, yon);
            kutup.Normalize();
            float cosA = Mathf.Clamp((lab * lab + lat * lat - lbc * lbc) / (2 * lab * lat), -1f, 1f);
            float aci = Mathf.Acos(cosA);
            var dirsek = A + (yon * Mathf.Cos(aci) + kutup * Mathf.Sin(aci)) * lab;
            a.rotation = Quaternion.FromToRotation(B - A, dirsek - A) * a.rotation;
            B = b.position; C = c.position;
            b.rotation = Quaternion.FromToRotation(C - B, (A + yon * lat) - B) * b.rotation;
            c.rotation = elDonus;
        }
    }
}
