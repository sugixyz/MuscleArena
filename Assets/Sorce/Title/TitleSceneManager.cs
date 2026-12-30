using UnityEngine;
using UnityEngine.InputSystem;

public class TitleSceneManager : MonoBehaviour
{
    [Header("任意のキーでスタートを許可するかどうか")]
    [SerializeField] private bool allowAnyKeyStart = true;

    private bool isTransitioning = false;
    private bool isTutorialShow = false;
    private TitleUIManager uiManager_;

    public void RegisterUIManager(TitleUIManager uiManager)
    {
        uiManager_ = uiManager;
    }

    private void Start()
    {
        SetTutorialsActive(false);
    }

    private void Update()
    {
        if (isTransitioning) return;
        if (!allowAnyKeyStart) return;

        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            OnStaretButtonPressed();
            return;
        }

        if (Gamepad.current != null &&
            (Gamepad.current.buttonSouth.wasPressedThisFrame ||
             Gamepad.current.startButton.wasPressedThisFrame))
        {
            OnStaretButtonPressed();
            return;
        }
    }

    public void OnStaretButtonPressed()
    {
        if (isTransitioning) return;

        if (!isTutorialShow)
        {
            SetTutorialsActive(true);
            isTutorialShow = true;
            return;
        }

        isTransitioning = true;
        GameFlowManager.Instance.NextPhase();
    }

    private void SetTutorialsActive(bool active)
    {
        if (uiManager_ != null)
        {
            uiManager_.SetTutorialsActive(active);
        }
    }
}