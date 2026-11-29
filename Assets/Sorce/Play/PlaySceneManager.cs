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
    }

    private void OnDisable()
    {
        timer_.OnTimerFinished -= TimerFinished;
        GameEventManager.Instance.OnSpawnPlayer -= SpawnPlayer;
    }

    void Start()
    {
        playerMode_ = PlayerMode.GYM;

        gymObject_.SetActive(true);
        battleObject_.SetActive(false);

        timer_.StartTimer(GYM_DURATION_);
    }

    private void SpawnPlayer(Player player)
    {
        players.Add(player);
    }

    private void TimerFinished()
    {
        switch (playerMode_)
        {
            case PlayerMode.GYM:
                ChangeBattleMode();
                break;
            case PlayerMode.BATTLE:
                GameFlowManager.Instance.NextPhase();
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
