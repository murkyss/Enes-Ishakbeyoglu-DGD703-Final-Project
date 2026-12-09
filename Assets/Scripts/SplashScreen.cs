using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Splash screen: logo pops in, the loading bar fills, the bar punches, then the main menu scene loads.
/// Any key or click skips the wait.
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [SerializeField] RectTransform logo;
    [SerializeField] CanvasGroup logoGroup;
    [SerializeField] Image barFill;
    [SerializeField] RectTransform barRoot;
    [SerializeField] Text statusText;
    [SerializeField] CanvasGroup root;
    [SerializeField] string nextScene = "BorsaciPanigi";
    [SerializeField] float fillSeconds = 2.2f;

    AsyncOperation loading;
    bool leaving;

    void Start()
    {
        Time.timeScale = 1f;
        barFill.fillAmount = 0f;
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.one * 0.7f;
        statusText.text = "MESAİ BAŞLIYOR...";

        // Preload the next scene while the bar fills; activation waits until the animation ends.
        loading = SceneManager.LoadSceneAsync(nextScene);
        loading.allowSceneActivation = false;

        var seq = DOTween.Sequence();
        seq.Append(logoGroup.DOFade(1f, 0.5f));
        seq.Join(logo.DOScale(1f, 0.7f).SetEase(Ease.OutBack));
        seq.Append(barFill.DOFillAmount(1f, fillSeconds).SetEase(Ease.InOutSine));
        seq.AppendCallback(() => statusText.text = "HAZIR");
        seq.Append(barRoot.DOPunchScale(new Vector3(0.12f, 0.5f, 0f), 0.4f, 8, 0.6f));
        seq.AppendInterval(0.25f);
        seq.OnComplete(Leave);
    }

    void Update()
    {
        if (!leaving && (Input.anyKeyDown)) { DOTween.KillAll(); barFill.fillAmount = 1f; Leave(); }
    }

    void Leave()
    {
        if (leaving) return;
        leaving = true;
        root.DOFade(0f, 0.3f).OnComplete(() => loading.allowSceneActivation = true);
    }
}
