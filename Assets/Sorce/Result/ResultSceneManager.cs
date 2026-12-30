using UnityEngine;
using UnityEngine.InputSystem;

public class ResultSceneManager : MonoBehaviour
{
    [Header("任意のキーでタイトルへの移動を許可するかどうか")]
    [SerializeField] private bool allowAnyKeyTitle = true;

    private bool isTransitioning = false;

    private void Update()
    {
        if (isTransitioning) return;
        if (!allowAnyKeyTitle) return;

        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            OnTitleButtonPressed();
            return;
        }

        if (Gamepad.current != null &&
            (Gamepad.current.buttonSouth.wasPressedThisFrame ||
             Gamepad.current.startButton.wasPressedThisFrame))
        {
            OnTitleButtonPressed();
            return;
        }
    }

    public void OnTitleButtonPressed()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        GameFlowManager.Instance.NextPhase();

        Debug.Log("ボタンクリック");
    }
}