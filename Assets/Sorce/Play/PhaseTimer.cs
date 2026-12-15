using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;

public class PhaseTimer : MonoBehaviour
{
    public Action OnTimerFinished;

    public float remainingTime_ {  get; private set; }
    public bool isRunning_ {  get; private set; }
    private bool hasFinished_;
    private int prevSeconds_ = 0;

    private void Update()
    {
        if (!isRunning_) return;
        if (hasFinished_) return;

        remainingTime_ -= Time.deltaTime;

        int seconds = Mathf.CeilToInt(remainingTime_);
        if (prevSeconds_ != seconds)
        {
            GameEventManager.Instance.OnUpdateTimer.Invoke(seconds);
            prevSeconds_ = seconds;
        }

        if(remainingTime_ <= 0.0f)
        {
            remainingTime_ = 0.0f;
            isRunning_ = false;
            hasFinished_ = true;
            OnTimerFinished?.Invoke();

            Debug.Log("指定時間経過");
        }
    }

    public void StartTimer(float seconds)
    {
        remainingTime_ = Mathf.Max(0.0f, seconds);
        hasFinished_ = false;
        isRunning_ = true;

        //prevSeconds_ = (int)seconds;

        Debug.Log("タイマースタート");
    }

    public void StopTimer()
    {
        isRunning_ = false;
    }
}
