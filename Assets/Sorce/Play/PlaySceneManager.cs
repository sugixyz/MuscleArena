using UnityEngine;

public class PlaySceneManager : MonoBehaviour
{
    [Header("ジムの継続時間")]
    [SerializeField] private float GYM_DURATION_ = 60.0f;
    [Header("戦闘の継続時間")]
    [SerializeField] private float BATTLE_DURATION_ = 60.0f;

    public PlayerMode playerMode_;

    [Header("タイマー")]
    [SerializeField] private PhaseTimer timer_;

    private void OnEnable()
    {
        timer_.OnTimerFinished += TimerFinished;
    }

    private void OnDisable()
    {
        timer_.OnTimerFinished -= TimerFinished;
    }

    void Start()
    {
        playerMode_ = PlayerMode.GYM;
        timer_.StartTimer(GYM_DURATION_);
    }



    private void TimerFinished()
    {
        switch (playerMode_)
        {
            case PlayerMode.GYM:
                playerMode_ = PlayerMode.BATTLE;
                timer_.StartTimer(BATTLE_DURATION_);
                break;
            case PlayerMode.BATTLE:
                GameFlowManager.Instance.NextPhase();
                break;
        }
    }
}
