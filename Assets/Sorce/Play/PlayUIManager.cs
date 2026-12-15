using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayUIManager : MonoBehaviour
{
    [Header("タイマーUI")]
    [SerializeField] private TextMeshProUGUI timmer1_;
    [SerializeField] private TextMeshProUGUI timmer2_;

    [Header("タイマーラベル")]
    [SerializeField] private TextMeshProUGUI label1_;
    [SerializeField] private TextMeshProUGUI label2_;

    [Header("タイトル")]
    [SerializeField] private TextMeshProUGUI title1_;
    [SerializeField] private TextMeshProUGUI title2_;

    [Header("タイトルを閉じるまでの時間")]
    [SerializeField] private float closeTime = 1.0f;

    private float timer = 0.0f;

    private void OnEnable()
    {
        GameEventManager.Instance.OnUpdateTimer += UpdateTimerUI;
    }

    private void OnDisable()
    {
        GameEventManager.Instance.OnUpdateTimer -= UpdateTimerUI;
    }

    private void Start()
    {
        if (title1_ != null) title1_.text = "";
        if (title2_ != null) title2_.text = "";
    }

    private void Update()
    {
        if (timer <= 0.0f) return;

        timer -= Time.deltaTime;
        if (timer < 0.0f)
        {
            if (title1_ != null) title1_.text = "";
            if (title2_ != null) title2_.text = "";

            timer = 0.0f;
        }
    }

    public void SetPhaseLabel(string label)
    {
        if (label1_ != null) label1_.text = label;
        if (label2_ != null) label2_.text = label;
    }

    public void SetPhaseTitle(string title)
    {
        if (title1_ != null) title1_.text = title;
        if (title2_ != null) title2_.text = title;

        timer = closeTime;
    }

    private void UpdateTimerUI(int seconds)
    {
        if (timmer1_ != null) timmer1_.text = seconds.ToString();
        if (timmer2_ != null) timmer2_.text = seconds.ToString();
    }
}
