using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator_;

    [Header("再生速度の初期値")]
    [SerializeField] private float moveSpeed_ = 1.0f;
    [SerializeField] private float attackSpeed_ = 1.0f;
    [SerializeField] private float jumpSpeed_ = 1.0f;
    [SerializeField] private float trainingSpeed_ = 1.0f;

    [Header("ジャンプ判定のY速度閾値")]
    [SerializeField] private float jumpVelocityThreshold_ = 0.1f;

    private static readonly int HashIdle = Animator.StringToHash("Idle");
    private static readonly int HashWalk = Animator.StringToHash("Walk");
    private static readonly int HashFrontRun = Animator.StringToHash("FrontRun");
    private static readonly int HashBackRun = Animator.StringToHash("BackRun");
    private static readonly int HashLeftRun = Animator.StringToHash("LeftRun");
    private static readonly int HashRightRun = Animator.StringToHash("RightRun");
    private static readonly int HashAttack = Animator.StringToHash("Attack");
    private static readonly int HashJump = Animator.StringToHash("Jump");
    private static readonly int HashJumpUp = Animator.StringToHash("JumpUp");
    private static readonly int HashJumpDown = Animator.StringToHash("JumpDown");
    private static readonly int HashTraining = Animator.StringToHash("Training");

    private static readonly int HashMoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int HashAttackSpeed = Animator.StringToHash("AttackSpeed");
    private static readonly int HashJumpSpeed = Animator.StringToHash("JumpSpeed");
    private static readonly int HashTrainingSpeed = Animator.StringToHash("TrainingSpeed");

    private bool isActionLocked_ = false;
    private int currentMoveHash_ = HashIdle;
    private bool wasAirborne_ = false;

    private void Awake()
    {
        if(animator_ == null)
        {
            animator_ = GetComponent<Animator>();
        }

        currentMoveHash_ = HashIdle;
        ApplyAllSpeeds();
    }

    public void UpdateMove(Vector2 move,bool isJumping, bool isRun)
    {
        if (animator_ == null) return;
        if(isActionLocked_) return;

        //入力のデッドゾーン
        bool hasInput = Mathf.Abs(move.x) > 0.01f || Mathf.Abs(move.y) > 0.01f;

        int targetHash;

        if(isJumping)
        {
            //targetHash = HashJump;
            return;
        }
        else if (!hasInput)
        {
            targetHash = HashIdle;
        }
        else if (!isRun)
        {
            targetHash = HashWalk;
        }
        else
        {
            if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
            {
                if (move.x > 0)
                {
                    targetHash = HashRightRun;
                }
                else
                {
                    targetHash = HashLeftRun;
                }
            }
            else
            {
                if (move.y > 0)
                {
                    targetHash = HashFrontRun;
                }
                else
                {
                    targetHash = HashBackRun;
                }
            }
        }

        if(currentMoveHash_ != targetHash)
        {
            //animator_.CrossFade(targetHash, moveCrosFade_, 0);
            animator_.Play(targetHash, 0, 0);
            currentMoveHash_ = targetHash;
        }
    }

    public void TriggerAttack()
    {
        if (animator_ == null) return;
        isActionLocked_ = true;
        animator_.SetTrigger(HashAttack);
    }

    public void TriggerJumpUp()
    {
        if (animator_ == null) return;
        isActionLocked_ = true;
        animator_.SetTrigger(HashJumpUp);
    }

    public void TriggerJumpDown()
    {
        if (animator_ == null) return;
        if (isActionLocked_) return;
        isActionLocked_ = true;
        animator_.SetTrigger(HashJumpDown);
    }

    public void TriggerTraining()
    {
        if (animator_ == null) return;
        if (isActionLocked_) return;
        isActionLocked_ = true;
        animator_.SetTrigger(HashTraining);
    }

    public void FinishAction()
    {
        isActionLocked_ = false;
        currentMoveHash_ = HashIdle;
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
