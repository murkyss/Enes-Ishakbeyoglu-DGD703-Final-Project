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
        [Tooltip("Kolların girmemesi gereken masa hacmi (karakterin yerel uzayında, payıyla); boşsa denetlenmez")] public Bounds masaYerel;

        Transform solUst, solAlt, solEl, sagUst, sagAlt, sagEl;
        float faz, solAci = float.NaN, sagAci = float.NaN;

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
            Kol(solUst, solAlt, solEl, tr.TransformPoint(solYerel) + solB, -tr.right, ref solAci);
            Kol(sagUst, sagAlt, sagEl, tr.TransformPoint(sagYerel) + sagB, tr.right, ref sagAci);

            void Kol(Transform a, Transform b, Transform c, Vector3 hedef, Vector3 yan, ref float aci)
            {
                var istenen = (-tr.up * 1.0f + yan * 0.55f - tr.forward * 0.25f).normalized;
                if (a != null && b != null && c != null && masaYerel.size != Vector3.zero)
                    istenen = DirsekSec(a.position, hedef, (b.position - a.position).magnitude, (c.position - b.position).magnitude, istenen, ref aci) - a.position;
                IkiKemik(a, b, c, hedef, istenen);
            }
        }

        /// <summary>
        /// Omuz (A) ile el hedefi (H) arasındaki eksen çevresinde dirseğin gidebileceği çember taranır:
        /// kolun masaya girmediği, istenen yöne en yakın (ve önceki karedekinden az sapan) dirsek konumu döner.
        /// Omuzlar masa hizasındayken dirsek aşağı sarkıp ön kol masanın içinden geçmesin diye.
        /// </summary>
        Vector3 DirsekSec(Vector3 A, Vector3 H, float lab, float lbc, Vector3 istenen, ref float onceki)
        {
            var ah = H - A;
            float lat = Mathf.Clamp(ah.magnitude, 0.01f, lab + lbc - 0.001f);
            var yon = ah.normalized;
            var u = Vector3.ProjectOnPlane(istenen, yon);
            if (u.sqrMagnitude < 1e-6f) u = Vector3.ProjectOnPlane(Vector3.down, yon);
            u.Normalize();
            var v = Vector3.Cross(yon, u);
            float cosA = Mathf.Clamp((lab * lab + lat * lat - lbc * lbc) / (2 * lab * lat), -1f, 1f);
            float ileri = cosA * lab, yaricap = Mathf.Sqrt(1 - cosA * cosA) * lab;
            var son = A + yon * lat;
            const int N = 36;
            float enIyi = float.MaxValue, secilen = 0;
            for (int i = 0; i < N; i++)
            {
                float t = (i - N / 2) * (Mathf.PI * 2 / N);   // 0: istenen yön
                var dirsek = A + yon * ileri + (u * Mathf.Cos(t) + v * Mathf.Sin(t)) * yaricap;
                int giren = 0;
                for (int j = 1; j <= 6; j++)
                {
                    if (Icinde(Vector3.Lerp(A, dirsek, j / 6f))) giren++;
                    if (Icinde(Vector3.Lerp(dirsek, son, j / 6f))) giren++;
                }
                float puan = giren * 10 + Mathf.Abs(t) + (float.IsNaN(onceki) ? 0 : Mathf.Abs(Mathf.DeltaAngle(t * Mathf.Rad2Deg, onceki * Mathf.Rad2Deg)) * Mathf.Deg2Rad * 0.5f);
                if (puan < enIyi) { enIyi = puan; secilen = t; }
            }
            onceki = secilen;
            return A + yon * ileri + (u * Mathf.Cos(secilen) + v * Mathf.Sin(secilen)) * yaricap;

            bool Icinde(Vector3 p) => masaYerel.Contains(transform.InverseTransformPoint(p));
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
