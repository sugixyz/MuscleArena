using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShutterTransition : MonoBehaviour
{
    [Header("シャッター対象")]
    [SerializeField] private RectTransform shutterRect1_;
    [SerializeField] private RectTransform shutterRect2_;

    [Header("Y座標（画面の高さに合わせて調整）")]
    [SerializeField] private float openY_ = 1080.0f;   // 画面上に引っ込んでいる位置
    [SerializeField] private float closedY_ = 0.0f;     // 画面を覆い尽くす位置

    [Header("アニメーション時間・待機")]
    [SerializeField] private float dropDuration_ = 0.55f;   // EaseOutBounceで落ちる時間
    [SerializeField] private float holdDuration_ = 0.10f;   // 閉じたまま保つ時間
    [SerializeField] private float returnDuration_ = 0.35f; // 等速で戻る時間

    [SerializeField] private bool dontDestroyOnLoad_ = true;

    private bool isTransitioning_;

    public static ShutterTransition Instance { get; private set; }

    private void Awake()
    {
        if (!dontDestroyOnLoad_) return;

        if (Instance != null && Instance != this)
        {
            Destroy(transform.root.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);

        SetY(openY_);
    }

    // シーン切り替え用
    public void TransitionToScene(string sceneName)
    {
        if (isTransitioning_) return;
        StartCoroutine(SceneRoutine(sceneName));
    }

    // フェーズ切り替えなど（閉じた瞬間に処理をはさむ用）
    public void TransitionAction(Action onClosed)
    {
        if (isTransitioning_) return;
        StartCoroutine(ActionRoutine(onClosed));
    }

    private IEnumerator SceneRoutine(string sceneName)
    {
        isTransitioning_ = true;

        yield return DropRoutine();

        if (holdDuration_ > 0.0f)
        {
            yield return new WaitForSecondsRealtime(holdDuration_);
        }

        yield return SceneManager.LoadSceneAsync(sceneName);

        yield return ReturnRoutine();

        isTransitioning_ = false;
    }

    private IEnumerator ActionRoutine(Action onClosed)
    {
        isTransitioning_ = true;

        yield return DropRoutine();

        onClosed?.Invoke();

        if (holdDuration_ > 0.0f)
        {
            yield return new WaitForSecondsRealtime(holdDuration_);
        }

        yield return ReturnRoutine();

        isTransitioning_ = false;
    }

    // EaseOutBounce で落下
    private IEnumerator DropRoutine()
    {
        if (shutterRect1_ == null) yield break;
        if (shutterRect2_ == null) yield break;

        SetY(openY_);

        if (dropDuration_ <= 0.0f)
        {
            SetY(closedY_);
            yield break;
        }

        float elapsed = 0.0f;
        while (elapsed < dropDuration_)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / dropDuration_);
            float easedT = EaseOutBounce(t);

            float y = Mathf.LerpUnclamped(openY_, closedY_, easedT);
            SetY(y);
            yield return null;
        }

        SetY(closedY_);
    }

    // 等速で元の位置へ戻す
    private IEnumerator ReturnRoutine()
    {
        if (shutterRect1_ == null) yield break;
        if (shutterRect2_ == null) yield break;

        SetY(closedY_);

        if (returnDuration_ <= 0.0f)
        {
            SetY(openY_);
            yield break;
        }

        float elapsed = 0.0f;
        while (elapsed < returnDuration_)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration_);

            // t がそのまま線形（等速）で進むので Lerp で等速補間になる
            float y = Mathf.Lerp(closedY_, openY_, t);
            SetY(y);
            yield return null;
        }

        SetY(openY_);
    }

    private void SetY(float y)
    {
        if (shutterRect1_ == null) return;
        if (shutterRect2_ == null) return;

        Vector2 pos = shutterRect1_.anchoredPosition;
        pos.y = y;
        shutterRect1_.anchoredPosition = pos;

        pos = shutterRect2_.anchoredPosition;
        pos.y = y;
        shutterRect2_.anchoredPosition = pos;
    }

    private static float EaseOutBounce(float x)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;

        if (x < 1.0f / d1)
        {
            return n1 * x * x;
        }
        else if (x < 2.0f / d1)
        {
            x -= 1.5f / d1;
            return n1 * x * x + 0.75f;
        }
        else if (x < 2.5f / d1)
        {
            x -= 2.25f / d1;
            return n1 * x * x + 0.9375f;
        }
        else
        {
            x -= 2.625f / d1;
            return n1 * x * x + 0.984375f;
        }
    }
}