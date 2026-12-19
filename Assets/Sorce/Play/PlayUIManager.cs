using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("トレーニングの効果")]
    [SerializeField] private GameObject statObject1_;
    [SerializeField] private TextMeshProUGUI stat1_;
    [SerializeField] private GameObject statObject2_;
    [SerializeField] private TextMeshProUGUI stat2_;

    [Header("HPバー")]
    [SerializeField] private GameObject hpObject1_;
    [SerializeField] private Slider hp1_;
    [SerializeField] private GameObject hpObject2_;
    [SerializeField] private Slider hp2_;

    [Header("タイトルを閉じるまでの時間")]
    [SerializeField] private float closeTime = 1.0f;

    private float timer = 0.0f;

    private void OnEnable()
    {
        GameEventManager.Instance.OnUpdateTimer += UpdateTimerUI;
        GameEventManager.Instance.OnUpdateTrainingStat += UpdateTrainingStat;
        GameEventManager.Instance.OnCloseTrainingStat += CloseTrainingStat;
        GameEventManager.Instance.OnSetHpUI += SetHpUI;
        GameEventManager.Instance.OnUpdateHpUI += UpdateHpUI;
    }

    private void OnDisable()
    {
        GameEventManager.Instance.OnUpdateTimer -= UpdateTimerUI;
        GameEventManager.Instance.OnUpdateTrainingStat -= UpdateTrainingStat;
        GameEventManager.Instance.OnCloseTrainingStat -= CloseTrainingStat;
        GameEventManager.Instance.OnSetHpUI -= SetHpUI;
        GameEventManager.Instance.OnUpdateHpUI -= UpdateHpUI;
    }

    private void Start()
    {
        if (title1_ != null) title1_.text = "";
        if (title2_ != null) title2_.text = "";

        if (statObject1_ != null) statObject1_.SetActive(false);
        if (statObject2_ != null) statObject2_.SetActive(false);

        if (hpObject1_ != null) hpObject1_.SetActive(false);
        if (hpObject2_ != null) hpObject2_.SetActive(false);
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

    private void UpdateTrainingStat(string text,int id)
    {
        switch(id)
        {
            case 1:
                if (statObject1_ != null) statObject1_.SetActive(true);
                if (stat1_ != null) stat1_.text = text;
                break;
            case 2:
                if (statObject2_ != null) statObject2_.SetActive(true);
                if (stat2_ != null) stat2_.text = text;
                break;
        }
    }

    public void CloseTrainingStat(int id)
    {
        switch (id)
        {
            case 1:
                if (statObject1_ != null) statObject1_.SetActive(false);
                break;
            case 2:
                if (statObject2_ != null) statObject2_.SetActive(false);
                break;
        }
    }

    private void SetHpUI(float currentHp,float maxHp,int id)
    {
        switch(id)
        {
            case 1:
                if (hp1_ == null) return;
                if (hpObject1_ != null) hpObject1_.SetActive(true);
                hp1_.minValue = 0.0f;
                hp1_.maxValue = maxHp;
                hp1_.value = currentHp;
                break;
            case 2:
                if (hp2_ == null) return;
                if (hpObject2_ != null) hpObject2_.SetActive(true);
                hp2_.minValue = 0.0f;
                hp2_.maxValue = maxHp;
                hp2_.value = currentHp;
                break;
        }
    }

    private void UpdateHpUI(float currentHp,int id)
    {
        switch(id)
        {
            case 1:
                if (hp1_ == null) return;
                hp1_.value = currentHp;
                break;
            case 2:
                if (hp2_ == null) return;
                hp2_.value = currentHp;
                break;
        }
    }
}
