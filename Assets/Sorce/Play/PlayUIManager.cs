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

    public void OnEnable()
    {
        GameEventManager.Instance.OnUpdateTimer += UpdateTimerUI;
    }

    public void OnDisable()
    {
        GameEventManager.Instance.OnUpdateTimer -= UpdateTimerUI;
    }

    public void SetPhaseLabel(string label)
    {
        if (label1_ != null) label1_.text = label;
        if (label2_ != null) label2_.text = label;
    }

    private void UpdateTimerUI(int seconds)
    {
        if (timmer1_ != null) timmer1_.text = seconds.ToString();
        if (timmer2_ != null) timmer2_.text = seconds.ToString();
    }
}
