using UnityEngine;

namespace BorsaciPanigi
{
    /// <summary>
    /// Müfettişin yürüyüşü (pakette yürüme klibi yok, animatör de yok): kemikler her karede koddan döndürülür.
    /// Hız karakterin aldığı yoldan ölçülür; adım döngüsü yürünen yolla ilerler, durunca bacaklar toplanır.
    /// Fener açıksa sağ el onu göğüs hizasında öne tutar (fener ele bağlı); kapalıysa iki kol da sallanır.
    /// Kemikler editörde avatardan bağlanır (SceneBuilder.Fixes.cs, MufettisYuruyusu).
    /// </summary>
    [DisallowMultipleComponent]
    public class InspectorWalk : MonoBehaviour
    {
        public static readonly HumanBodyBones[] Sira =
        {
            HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest,
            HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot,
            HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand,
        };
        const int Kalca = 0, Omurga = 1, Gogus = 2, SolBacak = 3, SagBacak = 6, SolKol = 9, SagKol = 12;

        [Tooltip("Sira dizisindeki kemikler (eksik olan atlanır)")] public Transform[] kemik;
        [Tooltip("Elde tutulan fener; oyun açıp kapatır, açıkken sağ el onu tutar")] public Transform fener;
        [Tooltip("Bir tam adım döngüsünde (sol + sağ adım) alınan yol (m)")] public float adimBoyu = 1.6f;
        [Tooltip("Bu hızda (m/sn) adımlar tam açılır")] public float tamHiz = 1.3f;
        [Tooltip("Bacağın öne/arkaya en fazla açısı (derece)")] public float bacakAci = 24f;
        [Tooltip("Kolun öne/arkaya en fazla açısı (derece)")] public float kolAci = 20f;

        Quaternion[] dinlenme;
        Vector3 kalcaDinlenme, oncekiKonum, tutamak;
        float faz, hiz, fenerAgirlik;

        void Awake()
        {
            if (kemik == null || kemik.Length != Sira.Length) { enabled = false; return; }
            // Editörde kurulan duruş (kollar yanda) dinlenme pozu: her kare buradan başlanır
            dinlenme = new Quaternion[kemik.Length];
            for (int i = 0; i < kemik.Length; i++) if (kemik[i] != null) dinlenme[i] = kemik[i].localRotation;
            if (kemik[Kalca] != null) kalcaDinlenme = kemik[Kalca].localPosition;
            if (fener != null)
            {
                var govde = fener.Find("Body") ?? fener.Find("Govde");
                tutamak = fener.InverseTransformPoint(govde != null ? govde.position : fener.position);
            }
            oncekiKonum = transform.position;
        }

        void OnEnable() => oncekiKonum = transform.position;

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0 || dinlenme == null) return;
            var yol = transform.position - oncekiKonum; yol.y = 0;
            oncekiKonum = transform.position;
            float d = yol.magnitude;
            if (d > 1f) d = 0;   // yeniden yerleştirildi (kapıda belirdi)
            hiz = Mathf.Lerp(hiz, d / dt, 1 - Mathf.Exp(-dt * 10));
            faz = Mathf.Repeat(faz + d / adimBoyu * Mathf.PI * 2, Mathf.PI * 2);
            bool fenerAcik = fener != null && fener.gameObject.activeSelf;
            fenerAgirlik = Mathf.MoveTowards(fenerAgirlik, fenerAcik ? 1 : 0, dt * 4);
            Uygula(faz, Mathf.Clamp01(hiz / tamHiz), fenerAgirlik);
            TutmaUygula(dt);
        }

        // ---------- Eşya tutma (online oyuncu avatarları; Network/Game.NetworkItems.cs her kare doldurur) ----------
        /// <summary>Elde tutulan eşya (yoksa null): kollar ona uzanır.</summary>
        [System.NonSerialized] public Transform tutulan;
        /// <summary>Eşyanın yarı boyutu (kendi ekseninde): iki elle tutarken eller yan yüzlerine konur.</summary>
        [System.NonSerialized] public Vector3 tutulanYari;
        /// <summary>İki elle mi (dosya kutusu, damacana) yoksa sağ elle mi (kupa, anahtar).</summary>
        [System.NonSerialized] public bool ikiEl;
        float tutAgirlik;
        Transform sonTutulan;
        Vector3 sonYari;
        bool sonIkiEl;

        /// <summary>
        /// Yürüyüş pozunun üstüne: elde eşya varsa kollar ona uzanır (iki kemikli IK, KeyboardArms.IkiKemik).
        /// İki elle tutulan eşyada eller yan yüzlerin ortasına, dirsekler aşağı ve dışa; tek elde sağ el eşyanın üstüne.
        /// Eşya bırakılınca kollar 0,15 sn'de yanlara iner.
        /// </summary>
        void TutmaUygula(float dt)
        {
            if (tutulan != null) { sonTutulan = tutulan; sonYari = tutulanYari; sonIkiEl = ikiEl; }
            tutAgirlik = Mathf.MoveTowards(tutAgirlik, tutulan != null ? 1 : 0, dt * 7);
            if (tutAgirlik < 0.001f || sonTutulan == null) return;
            var t = sonTutulan;
            Vector3 sag = transform.right, ileri = transform.forward;
            if (sonIkiEl)
            {
                // Eller yan yüzlerde, ortanın biraz altından kavrar; dirsekler aşağıda, gövdeye yakın
                float yan = sonYari.x + 0.025f;
                var alt = -t.up * (sonYari.y * 0.3f);
                El(SolKol, t.position - t.right * yan + alt, -Vector3.up - sag * 0.3f - ileri * 0.15f);
                El(SagKol, t.position + t.right * yan + alt, -Vector3.up + sag * 0.3f - ileri * 0.15f);
            }
            else El(SagKol, t.position + Vector3.up * (sonYari.y + 0.02f) - ileri * 0.02f, -Vector3.up + sag * 0.8f - ileri * 0.3f);

            void El(int i, Vector3 hedef, Vector3 dirsekYonu)
            {
                Transform omuz = kemik[i], dirsek = kemik[i + 1], el = kemik[i + 2];
                if (omuz == null || dirsek == null || el == null) return;
                KeyboardArms.IkiKemik(omuz, dirsek, el, Vector3.Lerp(el.position, hedef, tutAgirlik), dirsekYonu);
                el.localRotation = dinlenme[i + 2];
            }
        }

        /// <summary>Pozu kurar. faz: adım döngüsü (radyan), w: yürüme ağırlığı (0 duruyor, 1 tam adım), f: fener tutma ağırlığı.</summary>
        public void Uygula(float faz, float w, float f)
        {
            for (int i = 0; i < kemik.Length; i++) if (kemik[i] != null) kemik[i].localRotation = dinlenme[i];
            var k = kemik[Kalca];
            if (k == null) return;
            k.localPosition = kalcaDinlenme;

            var sag = transform.right;
            float s = Mathf.Sin(faz), c = Mathf.Cos(faz);
            // Gövde: adımlar açıldıkça kalça iner, adım yönünde hafif döner; göğüs ters döner, biraz öne eğilir
            k.position += Vector3.up * (-0.045f * s * s * w);
            k.rotation = Quaternion.AngleAxis(-6 * s * w, Vector3.up) * k.rotation;
            Dondur(Omurga, Quaternion.AngleAxis(3 * w, sag));
            Dondur(Gogus, Quaternion.AngleAxis(9 * s * w, Vector3.up));

            // Bacaklar: sol bacak öne açısı = bacakAci·sin(faz); öne savrulurken diz bükülür, basarken ayak düzleşir
            Bacak(SolBacak, s, c);
            Bacak(SagBacak, -s, -c);
            void Bacak(int i, float on, float savrulma)
            {
                var ayak = kemik[i + 2];
                var ayakDonus = ayak != null ? ayak.rotation : Quaternion.identity;
                Dondur(i, Quaternion.AngleAxis(-bacakAci * on * w, sag));
                Dondur(i + 1, Quaternion.AngleAxis((4 + 50 * Mathf.Max(0, savrulma)) * w, sag));
                if (ayak != null) ayak.rotation = Quaternion.AngleAxis(-12 * Mathf.Max(0, on) * w, sag) * ayakDonus;
            }

            // Kollar: karşı bacakla birlikte sallanır, dirsek hafif bükülü
            Kol(SolKol, -s);
            Kol(SagKol, s);
            void Kol(int i, float on)
            {
                Dondur(i, Quaternion.AngleAxis(-kolAci * on * w, sag));
                Dondur(i + 1, Quaternion.AngleAxis(-(12 + 10 * Mathf.Max(0, on)) * w, sag));
            }

            // Fener: sağ el göğüs hizasında öne uzanır, fener elin içinde, ışığı biraz aşağı bakar
            Transform omuz = kemik[SagKol], dirsek = kemik[SagKol + 1], el = kemik[SagKol + 2];
            if (f > 0.001f && omuz != null && dirsek != null && el != null && kemik[Gogus] != null)
            {
                var g = kemik[Gogus].position;
                var tut = g + transform.forward * 0.36f + sag * 0.13f - Vector3.up * 0.12f;
                KeyboardArms.IkiKemik(omuz, dirsek, el, Vector3.Lerp(el.position, tut, f), -Vector3.up + sag * 0.6f - transform.forward * 0.3f);
                el.localRotation = dinlenme[SagKol + 2];
            }
            if (fener != null && fener.gameObject.activeSelf && el != null && dirsek != null)
            {
                var kavrama = el.position + (el.position - dirsek.position).normalized * 0.06f;
                fener.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(8, sag) * transform.forward, Vector3.up);
                fener.position = kavrama - fener.TransformVector(tutamak);
            }

            void Dondur(int i, Quaternion q) { if (kemik[i] != null) kemik[i].rotation = q * kemik[i].rotation; }
        }
    }
}
