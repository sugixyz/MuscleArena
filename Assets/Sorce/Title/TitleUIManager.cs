using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PlayerTitleSlot
{
    [Range(1, 2)] public int playerId = 1;
    public Canvas canvas;
    public Camera renderCamera;
    public Button startButton;
    public GameObject tutorialObject;
}

public class TitleUIManager : MonoBehaviour
{
    [Header("1P / 2P スロット")]
    [SerializeField] private PlayerTitleSlot[] slots_ = new PlayerTitleSlot[2];

    [Header("TitleSceneManagerの参照")]
    [SerializeField] private TitleSceneManager titleSceneManager;

    private void Awake()
    {
        if (titleSceneManager != null)
        {
            titleSceneManager.RegisterUIManager(this);
        }

        foreach (var slot in slots_)
        {
            if (slot == null) continue;

            BindCamera(slot);
            SetSlotTutorialActive(slot, false);

            if (slot.startButton != null && titleSceneManager != null)
            {
                slot.startButton.onClick.AddListener(titleSceneManager.OnStaretButtonPressed);
            }
        }
    }

    public void SetTutorialsActive(bool active)
    {
        foreach (var slot in slots_)
        {
            SetSlotTutorialActive(slot, active);
        }
    }

    private void BindCamera(PlayerTitleSlot slot)
    {
        if (slot.canvas != null &&
            slot.renderCamera != null &&
            slot.canvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            slot.canvas.worldCamera = slot.renderCamera;
        }
    }

    private void SetSlotTutorialActive(PlayerTitleSlot slot, bool active)
    {
        if (slot != null && slot.tutorialObject != null)
        {
            slot.tutorialObject.SetActive(active);
        }
    }
}