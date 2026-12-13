using System.Collections.Generic;
using UnityEngine;

public class PlaySceneManager : MonoBehaviour
{
    [Header("ジム")]
    [SerializeField] private float GYM_DURATION_ = 60.0f;
    [SerializeField] private GameObject gymObject_;

    [Header("戦闘の継続時間")]
    [SerializeField] private float BATTLE_DURATION_ = 60.0f;
    [SerializeField] private GameObject battleObject_;

    [Header("タイマー")]
    [SerializeField] private PhaseTimer timer_;

    public PlayerMode playerMode_;

    private List<Player> players = new();

    private void OnEnable()
    {
        timer_.OnTimerFinished += TimerFinished;
        GameEventManager.Instance.OnSpawnPlayer += SpawnPlayer;
        GameEventManager.Instance.OnDeathPlayer += FinishGame;
    }

    private void OnDisable()
    {
        timer_.OnTimerFinished -= TimerFinished;
        GameEventManager.Instance.OnSpawnPlayer -= SpawnPlayer;
        GameEventManager.Instance.OnDeathPlayer -= FinishGame;
    }

    void Start()
    {
        playerMode_ = PlayerMode.GYM;

        gymObject_.SetActive(true);
        battleObject_.SetActive(false);

        timer_.StartTimer(GYM_DURATION_);
    }

    private void Update()
    {

    }

    private void SpawnPlayer(Player player)
    {
        players.Add(player);
    }

    public void FinishGame()
    {
        Player p1 = null;
        Player p2 = null;

        foreach (Player player in players)
        {
            if (player.playerId_ == 1)
            {
                p1 = player;
            }
            else if (player.playerId_ == 2)
            {
                p2 = player;
            }
        }

        if (p1 == null && p2 == null)
        {
            Debug.LogWarning("プレイヤーが2体いません");
            return;
        }

        if(p1.health_.GetHpRate() == p2.health_.GetHpRate())
        {
            MatchResultHolder.matchResultData.winner = 0;
        }
        else if (p1.health_.GetHpRate() > p2.health_.GetHpRate())
        {
            MatchResultHolder.matchResultData.winner = 1;
        }
        else
        {
            MatchResultHolder.matchResultData.winner = 2;
        }

        MatchResultHolder.matchResultData.p1TrainingData = p1.trainingData_;
        MatchResultHolder.matchResultData.p2TrainingData = p2.trainingData_;

        GameFlowManager.Instance.NextPhase();
    }

    private void TimerFinished()
    {
        switch (playerMode_)
        {
            case PlayerMode.GYM:
                ChangeBattleMode();
                break;
            case PlayerMode.BATTLE:
                FinishGame();
                break;
        }
    }

    private void ChangeBattleMode()
    {
        foreach(Player player in players)
        {
            if (player == null) continue;

            player.SwitchMode(PlayerMode.BATTLE);
        }

        playerMode_ = PlayerMode.BATTLE;

        gymObject_.SetActive(false);
        battleObject_.SetActive(true);

        timer_.StartTimer(BATTLE_DURATION_);
    }
}
