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

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!isRunning_) return;
        if (hasFinished_) return;


        remainingTime_ -= Time.deltaTime;
        if(remainingTime_ <= 0.0f)
        {
            remainingTime_ = 0.0f;
            isRunning_ = false;
            hasFinished_ = true;
            OnTimerFinished?.Invoke();
        }
    }

    public void StartTimer(float seconds)
    {
        remainingTime_ = Mathf.Max(0.0f, seconds);
        hasFinished_ = false;
        isRunning_ = true;
    }

    public void StopTimer()
    {
        isRunning_ = false;
    }
}
