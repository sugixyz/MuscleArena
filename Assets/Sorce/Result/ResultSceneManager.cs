using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ResultSceneManager : MonoBehaviour
{
    [Header("任意のキーでタイトルへの移動を許可するかどうか")]
    [SerializeField] private bool allowAnyKeyTitle = true;

    //画面遷移中かどうかのフラグ
    private bool isTransitioning = false;

    private void Update()
    {
        if (isTransitioning) return;
        if (!allowAnyKeyTitle) return;

        //キーボードの任意のキーが押されたら次のシーンに遷移
        if (Keyboard.current != null)
        {
            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                OnTitleButtonPressed();
                return;
            }
        }

        //ゲームパッドの任意のボタンが押されたら次のシーンに遷移
        if (Gamepad.current != null)
        {
            if (Gamepad.current.buttonSouth.wasPressedThisFrame ||
                Gamepad.current.startButton.wasPressedThisFrame)
            {
                OnTitleButtonPressed();
                return;
            }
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
