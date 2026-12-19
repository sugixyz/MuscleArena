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


    [Header("ジムシーンのスポーン位置")]
    [SerializeField] private Vector3[] gymSpawnPoints;
    [Header("戦闘シーンのスポーン位置")]
    [SerializeField] private Vector3[] battleSpawnPoints;
    [Header("戦闘シーンのプレイヤーのY軸向き")]
    [SerializeField] private float[] battleRotateY;

    [Header("タイマー")]
    [SerializeField] private PhaseTimer timer_;

    [Header("プレイシーンUIの参照")]
    [SerializeField] private PlayUIManager playUIManager_;

    public PlayerMode playerMode_;

    private List<Player> players = new();

    private void OnEnable()
    {
        timer_.OnTimerFinished += TimerFinished;
        GameEventManager.Instance.OnSpawnPlayer += SpawnPlayer;
        GameEventManager.Instance.OnDeathPlayer += FinishGame;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        timer_.OnTimerFinished -= TimerFinished;
        GameEventManager.Instance.OnSpawnPlayer -= SpawnPlayer;
        GameEventManager.Instance.OnDeathPlayer -= FinishGame;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Start()
    {
        playerMode_ = PlayerMode.GYM;

        gymObject_.SetActive(true);
        battleObject_.SetActive(false);

        timer_.StartTimer(GYM_DURATION_);

        playUIManager_.SetPhaseLabel("トレーニング時間");
        playUIManager_.SetPhaseTitle("トレーニング開始");
    }

    private void Update()
    {

    }

    private void SpawnPlayer(Player player)
    {
        players.Add(player);
        // プレイヤーのスポーン位置を決定
        Vector3 spawnPosition = gymSpawnPoints[player.playerId_ - 1];
        player.transform.position = spawnPosition;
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
            MatchResultHolder.winner = 0;
        }
        else if (p1.health_.GetHpRate() > p2.health_.GetHpRate())
        {
            MatchResultHolder.winner = 1;
        }
        else
        {
            MatchResultHolder.winner = 2;
        }

        MatchResultHolder.p1TrainingData = p1.trainingData_;
        MatchResultHolder.p2TrainingData = p2.trainingData_;

        GameFlowManager.Instance.NextPhase();
    }

    private void TimerFinished()
    {
        switch (playerMode_)
        {
            case PlayerMode.GYM:
                ShutterTransition.Instance.TransitionAction(ChangeBattleMode);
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

            Vector3 spawnPosition = battleSpawnPoints[player.playerId_ - 1];
            float rotateY = battleRotateY[player.playerId_ - 1];
            Quaternion rotY = Quaternion.AngleAxis(rotateY, Vector3.up);

            player.transform.position = spawnPosition;
            player.transform.localRotation = rotY;
        }

        playerMode_ = PlayerMode.BATTLE;

        gymObject_.SetActive(false);
        battleObject_.SetActive(true);

        timer_.StartTimer(BATTLE_DURATION_);

        playUIManager_.SetPhaseLabel("戦闘残り時間");
        playUIManager_.SetPhaseTitle("戦闘開始");
        playUIManager_.CloseTrainingStat(1);
        playUIManager_.CloseTrainingStat(2);
    }
}
