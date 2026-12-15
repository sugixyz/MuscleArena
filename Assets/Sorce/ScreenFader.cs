using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage_;
    [SerializeField] private float fadeDuration_ = 0.35f;
    [SerializeField] private bool dontDestroyOnLoad_ = true;

    private bool isFading_;

    private void Awake()
    {
        if (dontDestroyOnLoad_)
        {
            DontDestroyOnLoad(gameObject);
        }

        SetAlpha(0.0f);
        if (fadeImage_ != null)
        {
            fadeImage_.raycastTarget = false;
        }
    }

    // シーン切り替え用
    public void FadeToScene(string sceneName)
    {
        if (isFading_) return;
        StartCoroutine(SceneFadeRoutine(sceneName));
    }

    // フェーズ切り替えなど（暗転中に処理をはさむ用）
    public void FadeAction(Action onMidFade)
    {
        if (isFading_) return;
        StartCoroutine(ActionFadeRoutine(onMidFade));
    }

    private IEnumerator SceneFadeRoutine(string sceneName)
    {
        isFading_ = true;
        if (fadeImage_ != null) fadeImage_.raycastTarget = true;

        yield return FadeAlpha(0.0f, 1.0f, fadeDuration_);

        yield return SceneManager.LoadSceneAsync(sceneName);

        yield return FadeAlpha(1.0f, 0.0f, fadeDuration_);

        if (fadeImage_ != null) fadeImage_.raycastTarget = false;
        isFading_ = false;
    }

    private IEnumerator ActionFadeRoutine(Action onMidFade)
    {
        isFading_ = true;
        if (fadeImage_ != null) fadeImage_.raycastTarget = true;

        yield return FadeAlpha(0.0f, 1.0f, fadeDuration_);

        yield return FadeAlpha(1.0f, 0.0f, fadeDuration_);

        onMidFade?.Invoke();

        if (fadeImage_ != null) fadeImage_.raycastTarget = false;
        isFading_ = false;
    }

    private IEnumerator FadeAlpha(float from, float to, float duration)
    {
        if (fadeImage_ == null) yield break;

        if (duration <= 0.0f)
        {
            SetAlpha(to);
            yield break;
        }

        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            SetAlpha(Mathf.Lerp(from, to, t));
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        if (fadeImage_ == null) return;
        Color c = fadeImage_.color;
        c.a = alpha;
        fadeImage_.color = c;
    }
}