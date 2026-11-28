using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [SerializeField] private PhaseTimer phaseTimer_;

    [Header("ジムシーンの継続時間")]
    [SerializeField] private float GYM_PHASE_DURATION = 60.0f;
    [Header("戦闘シーンの継続時間")]
    [SerializeField] private float BATTLE_PHASE_DURATION = 60.0f;

    private GamePhase currentPhase_ = GamePhase.TITLE;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (phaseTimer_ != null)
        {
            phaseTimer_.OnTimerFinished += HandleTimerFinished;
        }
    }

    private void OnDisable()
    {
        if(phaseTimer_ != null)
        {
            phaseTimer_.OnTimerFinished -= HandleTimerFinished;
        }
    }

    private void HandleTimerFinished()
    {
        NextPhase();
    }

    public void NextPhase()
    {
        switch(currentPhase_)
        {
            case GamePhase.TITLE:
                SceneManager.LoadScene("PlayScene");
                currentPhase_ = GamePhase.GYM;
                phaseTimer_.StartTimer(GYM_PHASE_DURATION);
                break;
            case GamePhase.GYM:
                //currentPhase_ = GamePhase.BATTLE;
                //phaseTimer_.StartTimer(BATTLE_PHASE_DURATION);
                //break;
            case GamePhase.BATTLE:
                SceneManager.LoadScene("ResultScene");
                currentPhase_ = GamePhase.RESULT;
                break;
            case GamePhase.RESULT:
                SceneManager.LoadScene("TitleScene");
                currentPhase_ = GamePhase.TITLE;
                break;
        }
    }
}
