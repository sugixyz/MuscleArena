using System;
using UnityEngine;

[Serializable]
public struct ResultChartPair
{
    public RadarChartUI p1Chart;
    public RadarChartUI p2Chart;
}

public class ResultChartPresenter : MonoBehaviour
{
    [Header("各画面のチャートペア（1P画面用・2P画面用など）")]
    [SerializeField] private ResultChartPair[] chartPairs_;

    [Header("増減値 0 が 0.5 になる基準からの片側幅（要素数5）")]
    [SerializeField] private float[] halfSpans_ = new float[5] { 100f, 100f, 100f, 100f, 100f };

    public void Refresh()
    {
        float[] p1Ratios = ToRatios(MatchResultHolder.p1TrainingData);
        float[] p2Ratios = ToRatios(MatchResultHolder.p2TrainingData);

        if (chartPairs_ != null)
        {
            foreach (var pair in chartPairs_)
            {
                ApplyToPair(pair, p1Ratios, p2Ratios);
            }
        }
    }

    public void RefreshPair(RadarChartUI p1Chart, RadarChartUI p2Chart)
    {
        float[] p1Ratios = ToRatios(MatchResultHolder.p1TrainingData);
        float[] p2Ratios = ToRatios(MatchResultHolder.p2TrainingData);
        ApplyToPair(new ResultChartPair { p1Chart = p1Chart, p2Chart = p2Chart }, p1Ratios, p2Ratios);
    }

    private static void ApplyToPair(ResultChartPair pair, float[] p1Ratios, float[] p2Ratios)
    {
        if (pair.p1Chart != null)
        {
            pair.p1Chart.SetRatios(p1Ratios);
        }

        if (pair.p2Chart != null)
        {
            pair.p2Chart.SetRatios(p2Ratios);
        }
    }

    private float[] ToRatios(TrainingParamData data)
    {
        var ratios = new float[5] { 0.5f, 0.5f, 0.5f, 0.5f, 0.5f };

        int[] deltas =
        {
            data.attackPowerCount,
            data.attackSpeedCount,
            data.moveSpeedCount,
            data.jumpForceCount,
            data.hpCount
        };

        for (int i = 0; i < 5; i++)
        {
            float span = (halfSpans_ != null && i < halfSpans_.Length)
                ? Mathf.Max(0.0001f, halfSpans_[i])
                : 1f;

            ratios[i] = 0.5f + deltas[i] / (2f * span);
        }

        return ratios;
    }
}