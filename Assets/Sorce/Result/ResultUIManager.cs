using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ResultUIManager : MonoBehaviour
{
    [Header("それぞれの遷移ボタン")]
    [SerializeField] private Button p1startButton;
    [SerializeField] private Button p2startButton;

    [Header("勝者表示用テキスト")]
    [SerializeField] private TextMeshProUGUI p1Winner;
    [SerializeField] private TextMeshProUGUI p2Winner;

    [Header("ResultSceneManagerの参照")]
    [SerializeField] private ResultSceneManager resultSceneManager;

    private void Awake()
    {
        p1startButton.onClick.AddListener(resultSceneManager.OnTitleButtonPressed);
        p2startButton.onClick.AddListener(resultSceneManager.OnTitleButtonPressed);
    }

    private void Start()
    {
        ShowWinner();
    }

    private void Update()
    {
    }

    private void ShowWinner()
    {
        int winner = MatchResultHolder.winner;

        switch(winner)
        {
            case 0:
                p1Winner.text = "引き分け";
                p2Winner.text = "引き分け";
                break;
            case 1:
                p1Winner.text = "1P";
                p2Winner.text = "1P";
                break;
            case 2:
                p1Winner.text = "2P";
                p2Winner.text = "2P";
                break;
        }
    }
}
