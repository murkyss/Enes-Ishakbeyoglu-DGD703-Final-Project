using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BorsaciPanigi
{
    /// <summary>
    /// Main menu juice made with DOTween: the title breathes slowly and every menu row punches when clicked.
    /// Uses unscaled time because the menu runs with Time.timeScale = 0.
    /// </summary>
    public static class MainMenuJuice
    {
        const float BreatheScale = 1.02f;
        const float BreatheSeconds = 2.2f;
        const float PunchStrength = 0.18f;
        const float PunchSeconds = 0.35f;

        static ArayuzBaglanti ui;
        static RectTransform title;
        static Tween breathe;

        public static void Init(ArayuzBaglanti baglanti)
        {
            ui = baglanti;
            DOTween.SetTweensCapacity(500, 50);
            StartTitleBreathing();
        }

        static void StartTitleBreathing()
        {
            breathe?.Kill();
            title = FindTitle();
            if (title == null) return;
            title.localScale = Vector3.one;
            breathe = title.DOScale(BreatheScale, BreatheSeconds)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetTarget(title);
        }

        /// <summary>The title is baked into the folder image, so the whole folder breathes.</summary>
        static RectTransform FindTitle()
        {
            return ui != null && ui.Var("ana.klasor") ? ui.R("ana.klasor") : null;
        }

        /// <summary>Punch the clicked row (0-4): its label and the highlight behind it.</summary>
        public static void PunchRow(int row)
        {
            if (ui == null) return;
            foreach (var name in new[] { $"ana.s{row + 1}.ad", $"ana.s{row + 1}.fosfor" })
            {
                if (!ui.Var(name)) continue;
                var r = ui.R(name);
                r.DOKill(true);
                r.DOPunchScale(Vector3.one * PunchStrength, PunchSeconds, 8, 0.6f).SetUpdate(true);
            }
        }
    }
}
