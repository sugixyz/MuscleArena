using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator_;

    [Header("再生速度の初期値")]
    [SerializeField] private float idleSpeed_ = 1.0f;
    [SerializeField] private float moveSpeed_ = 1.0f;
    [SerializeField] private float attackSpeed_ = 1.0f;
    [SerializeField] private float jumpSpeed_ = 1.0f;
    [SerializeField] private float trainingSpeed_ = 1.0f;

    private static readonly int HashMoveX = Animator.StringToHash("MoveX");
    private static readonly int HashMoveY = Animator.StringToHash("MoveY");
    private static readonly int HashWalk = Animator.StringToHash("Walk");
    private static readonly int HashAttack = Animator.StringToHash("Attack");
    private static readonly int HashJump = Animator.StringToHash("Jump");
    private static readonly int HashTraining = Animator.StringToHash("Training");

    private static readonly int HashMoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int HashAttackSpeed = Animator.StringToHash("AttackSpeed");
    private static readonly int HashJumpSpeed = Animator.StringToHash("JumpSpeed");
    private static readonly int HashTrainingSpeed = Animator.StringToHash("TrainingSpeed");

    private void Awake()
    {
        if(animator_ == null)
        {
            animator_ = GetComponent<Animator>();
        }

        ApplyAllSpeeds();
    }

    public void SetMoveInput(float moveX, float moveY)
    {
        if(animator_ == null) return;

        animator_.SetFloat(HashMoveX, moveX);
        animator_.SetFloat(HashMoveY, moveY);
    }

    public void TriggerWalk()
    {
        if (animator_ == null) return;
        animator_.SetTrigger(HashWalk);
    }

    public void TriggerAttack()
    {
        if (animator_ == null) return;
        animator_.SetTrigger(HashAttack);
    }

    public void TriggerJump()
    {
        if (animator_ == null) return;
        animator_.SetTrigger(HashJump);
    }

    public void TriggerTraining()
    {
        if (animator_ == null) return;
        animator_.SetTrigger(HashTraining);
    }

    //個別の速度設定
    public void SetMoveSpeed(float speed) { moveSpeed_ = speed; ApplyAllSpeeds(); }
    public void SetAttackSpeed(float speed) { attackSpeed_ = speed; ApplyAllSpeeds(); }
    public void SetJumpSpeed(float speed) { jumpSpeed_ = speed; ApplyAllSpeeds(); }
    public void SetTrainingSpeed(float speed) { trainingSpeed_ = speed; ApplyAllSpeeds(); }

    public void ApplyAllSpeeds()
    {
        if(animator_ == null) return;

        animator_.SetFloat(HashMoveSpeed, moveSpeed_);
        animator_.SetFloat(HashAttackSpeed, attackSpeed_);
        animator_.SetFloat(HashJumpSpeed, jumpSpeed_);
        animator_.SetFloat(HashTrainingSpeed, trainingSpeed_);
    }
}
