using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBattleController : PlayerController
{
    public void OnMove(InputAction.CallbackContext context)
    {
        inputData_.move = context.ReadValue<Vector2>();

        Debug.Log("ˆÚ“®");
    }

    public void OnRotate(InputAction.CallbackContext context)
    {
        inputData_.rotate = context.ReadValue<Vector2>();

        Debug.Log("‰ñ“]");
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            inputData_.isAttack = true;

            Debug.Log("UŒ‚");
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            inputData_.isJump = true;

            Debug.Log("ƒWƒƒƒ“ƒv");
        }
    }
}
