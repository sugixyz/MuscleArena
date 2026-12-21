using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;

public class TitleSceneManager : MonoBehaviour
{
    [Header("任意のキーでスタートを許可するかどうか")]
    [SerializeField] private bool allowAnyKeyStart = true;

    [Header("チュートリアル画像")]
    //[SerializeField] private Image tutorialImage_;
    [SerializeField] private GameObject tutorialObject1_;
    [SerializeField] private GameObject tutorialObject2_;

    //画面遷移中かどうかのフラグ
    private bool isTransitioning = false;
    //チュートリアル表示してるかどうかのフラグ
    private bool isTutorialShow = false;

    private void Start()
    {
        if (tutorialObject1_ != null) tutorialObject1_.SetActive(false);
        if (tutorialObject2_ != null) tutorialObject2_.SetActive(false);
    }

    private void Update()
    {
        if (isTransitioning) return;
        if (!allowAnyKeyStart) return;

        //キーボードの任意のキーが押されたら次のシーンに遷移
        if (Keyboard.current != null)
        {
            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                OnStaretButtonPressed();
                return;
            }
        }

        //ゲームパッドの任意のボタンが押されたら次のシーンに遷移
        if(Gamepad.current != null)
        {
            if(Gamepad.current.buttonSouth.wasPressedThisFrame ||
                Gamepad.current.startButton.wasPressedThisFrame)
            {
                OnStaretButtonPressed();
                return;
            }
        }
    }

    public void OnStaretButtonPressed()
    {
        if (isTransitioning) return;

        if (!isTutorialShow)
        {
            if (tutorialObject1_ != null) tutorialObject1_.SetActive(true);
            if (tutorialObject2_ != null) tutorialObject2_.SetActive(true);
            isTutorialShow = true;
            return;
        }

        isTransitioning = true;
        GameFlowManager.Instance.NextPhase();
    }
}
