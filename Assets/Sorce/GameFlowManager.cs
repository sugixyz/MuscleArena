using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    public GamePhase currentPhase_ { get; private set; } = GamePhase.TITLE;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (Instance == null) Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void NextPhase()
    {
        switch(currentPhase_)
        {
            case GamePhase.TITLE:
                SceneManager.LoadScene("PlayScene");
                currentPhase_ = GamePhase.PLAY;
                break;
            case GamePhase.PLAY:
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
