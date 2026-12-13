using UnityEngine;
using UnityEngine.UI;

public class ResultUIManager : MonoBehaviour
{
    [Header("それぞれの遷移ボタン")]
    [SerializeField] private Button p1startButton;
    [SerializeField] private Button p2startButton;

    [Header("ResultSceneManagerの参照")]
    [SerializeField] private ResultSceneManager resultSceneManager;

    private void Awake()
    {
        p1startButton.onClick.AddListener(resultSceneManager.OnTitleButtonPressed);
        p2startButton.onClick.AddListener(resultSceneManager.OnTitleButtonPressed);
    }

    private void Update()
    {
    }
}
