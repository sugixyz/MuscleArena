using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PlayerResultSlot
{
    [Range(1, 2)] public int playerId = 1;
    public Canvas canvas;
    public Camera renderCamera;
    public Button titleButton;
    public TMP_Text winnerText;
    public RadarChartUI p1Chart;
    public RadarChartUI p2Chart;
}

public class ResultUIManager : MonoBehaviour
{
    [Header("1P / 2P スロット")]
    [SerializeField] private PlayerResultSlot[] slots_ = new PlayerResultSlot[2];

    [Header("ResultSceneManagerの参照")]
    [SerializeField] private ResultSceneManager resultSceneManager;

    [Header("チャート管理用の参照")]
    [SerializeField] private ResultChartPresenter chartPresenter_;

    private void Awake()
    {
        foreach (var slot in slots_)
        {
            if (slot == null) continue;

            if (slot.canvas != null &&
                slot.renderCamera != null &&
                slot.canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                slot.canvas.worldCamera = slot.renderCamera;
            }

            if (slot.titleButton != null && resultSceneManager != null)
            {
                slot.titleButton.onClick.AddListener(resultSceneManager.OnTitleButtonPressed);
            }
        }
    }

    private void Start()
    {
        ShowWinner();
        ShowCharts();
    }

    private void ShowWinner()
    {
        string label = MatchResultHolder.winner switch
        {
            1 => "1P",
            2 => "2P",
            _ => "引き分け"
        };

        foreach (var slot in slots_)
        {
            if (slot != null && slot.winnerText != null)
            {
                slot.winnerText.text = label;
            }
        }
    }

    private void ShowCharts()
    {
        if (chartPresenter_ == null) return;

        foreach (var slot in slots_)
        {
            if (slot == null) continue;
            chartPresenter_.RefreshPair(slot.p1Chart, slot.p2Chart);
        }
    }
}