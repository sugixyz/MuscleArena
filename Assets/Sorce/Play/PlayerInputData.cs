using UnityEngine;

public class PlayerInputData
{
    public Vector2 move { get; set; } = Vector2.zero;
    public Vector2 rotate { get; set; } = Vector2.zero;
    public int interact {  get; set; } = 0;
    public bool isAttack { get; set; } = false;
    public bool isJump { get; set; } = false;
}
