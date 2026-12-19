using Unity.VisualScripting;
using UnityEditor.MemoryProfiler;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("各コントローラー")]
    [SerializeField] private PlayerGymController gymController_;
    [SerializeField] private PlayerBattleController battleController_;

    [Header("回転速度")]
    [SerializeField] private float ROTATE_SPEED = 10.0f;
    [Header("回転感度")]
    [SerializeField] private float STICK_SENSITIVITY = 180.0f;  //度/秒
    [SerializeField] private float MOUSE_SENSITIVITY = 0.15f;   //度/px

    [Header("基礎移動速度")]
    [SerializeField] private float MOVE_SPEED = 1.0f;
    [Header("基礎ジャンプ力")]
    [SerializeField] private float JUMP_FORCE = 6.0f;
    [Header("基礎攻撃力")]
    [SerializeField] private int ATTACK_POWER = 10;
    [Header("基礎攻撃速度")]
    [SerializeField] private float ATTACK_SPEED = 1.0f;

    [Header("各戦闘ステータスの最低値")]
    [SerializeField] private BattleStatus MIN_BATTLE_STATUS;

    [Header("攻撃用のコライダー")]
    [SerializeField] private GameObject hitbox_;


    //プレイヤーID
    public int playerId_;
    //トレーニングデータ
    public TrainingParamData trainingData_ = new();
    //現在使える筋トレ器具
    public TrainingTool trainingTool_ { get; private set; }
    //戦闘データ
    public BattleStatus battleStatus_ = new();
    //現在アクティブなコントローラー
    public PlayerController controller_ { get; private set; }
    //プリレイヤーのリジッドボディ
    private Rigidbody rb_;
    //プレイヤーのモード
    private PlayerMode playerMode_;
    //プレイヤーインプット
    public PlayerInput playerinput_;
    //プレイヤーのスキーム
    public string controlScheme_;
    //地面に触れているかどうか
    private bool isGrounded_ = true;
    private float pendingYawDelta_;
    //体力
    public Health health_ { get; private set; }
    //プレイヤーのカメラ
    public TpsCameraController cameraController_;
    //攻撃中かどうかのフラグ
    private bool isAttacking_ = false;
    //筋トレ中かどうかのフラグ
    private bool isTraining_ = false;
    //アニメーションコントローラー
    private PlayerAnimationController animationController_;

    private void Start()
    {
        SwitchMode(PlayerMode.GYM);

        rb_ = GetComponent<Rigidbody>();
        health_ = GetComponent<Health>();

        animationController_ = GetComponent<PlayerAnimationController>();

        GameEventManager.Instance.OnSpawnPlayer.Invoke(this);
    }

    private void Update()
    {
        PlayerInputData input = controller_.currentInput_;

        switch (playerMode_)
        {
            case PlayerMode.GYM:
                MoveInGym(input);
                Training(input);
                break;
            case PlayerMode.BATTLE:
                MoveInBattle(input);
                Rotate(input);
                Attack(input);
                Jump(input);
                break;
        }

        if (health_.IsDead())
        {
            GameEventManager.Instance.OnDeathPlayer.Invoke();
        }
    }

    private void FixedUpdate()
    {
        if (Mathf.Abs(pendingYawDelta_) > 0.0001f)
        {
            Quaternion targetRot = rb_.rotation * Quaternion.Euler(0.0f, pendingYawDelta_, 0.0f);
            rb_.MoveRotation(targetRot);
            pendingYawDelta_ = 0.0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TrainingTool tool = other.gameObject.GetComponent<TrainingTool>();
        if (tool == null) return;

        trainingTool_ = tool;
        string text = trainingTool_.GetTrainingText();
        GameEventManager.Instance.OnUpdateTrainingStat(text, this.playerId_);
    }

    private void OnTriggerExit(Collider other)
    {
        trainingTool_ = null;
        GameEventManager.Instance.OnCloseTrainingStat(this.playerId_);
    }

    private void OnCollisionStay(Collision collision)
    {
        //法線の向きが上方向に近い場合は地面に触れているとみなす
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                if(!isGrounded_)
                {
                    animationController_.TriggerJumpDown();
                }
                isGrounded_ = true;
                return;
            }
        }

        isGrounded_ = false;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded_ = false;
    }

    private void MoveInGym(PlayerInputData input)
    {
        Vector2 move = input.move;
        //もし入力ベクトルが0ベクトルなら抜ける
        if (move == Vector2.zero)
        {
            rb_.linearVelocity = Vector3.zero;
            animationController_.UpdateMove(Vector2.zero, !isGrounded_, false);
            return;
        }

        isTraining_ = false;

        //水平面基準の前方ベクトル
        Vector3 forward = Vector3.forward;
        forward.y = 0.0f;
        forward.Normalize();

        //水平面基準の右方向ベクトルを作る
        Vector3 right = Vector3.right;
        right.y = 0.0f;
        right.Normalize();

        //方向ベクトルを作る
        Vector3 moveDirection = (right * move.x + forward * move.y);

        //入力方向を向くクォータニオン作成
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

        //現在の向きから目標へスムーズに回転
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, ROTATE_SPEED * Time.deltaTime);

        //Rigidbodyに速度を設定
        rb_.linearVelocity = moveDirection * MOVE_SPEED;

        animationController_.UpdateMove(new Vector2(1, 1), !isGrounded_, false);
    }

    private void MoveInBattle(PlayerInputData input)
    {
        Vector2 move = input.move;
        //もし入力ベクトルが0ベクトルなら抜ける
        Vector3 vel = Vector3.zero;
        if (move == Vector2.zero)
        {
            vel.y = rb_.linearVelocity.y;
            rb_.linearVelocity = vel;
            animationController_.UpdateMove(Vector2.zero, !isGrounded_, false);
            return;
        }

        //水平面基準の前方ベクトル
        Vector3 forward = transform.forward;
        forward.y = 0.0f;
        forward.Normalize();

        //す平面基準の右方向ベクトルを作る
        Vector3 right = transform.right;
        right.y = 0.0f;
        right.Normalize();

        //方向ベクトルを作る
        Vector3 moveDirection = (right * move.x + forward * move.y);

        //Rigidbodyに速度を設定
        vel = moveDirection * MOVE_SPEED * battleStatus_.moveSpeed;
        vel.y = rb_.linearVelocity.y;
        rb_.linearVelocity = vel;

        animationController_.UpdateMove(move, !isGrounded_, true);
        animationController_.SetMoveSpeed(battleStatus_.moveSpeed);
    }

    private void Rotate(PlayerInputData input)
    {
        Vector2 raw = input.rotate;
        if (raw.sqrMagnitude < 0.0001f) return;

        Vector2 deltaAngle = Vector2.zero;
        if (controlScheme_ == "Keyboard&Mouse")
        {
            deltaAngle = raw * MOUSE_SENSITIVITY;
        }
        else
        {
            deltaAngle = raw * STICK_SENSITIVITY * Time.deltaTime;
        }

        pendingYawDelta_ += deltaAngle.x;

        cameraController_.AddPitch(-deltaAngle.y);
    }

    private void Training(PlayerInputData input)
    {
        //もし使用できる筋トレ器具がなければ抜ける
        if (trainingTool_ == null)
        {
            input.interact = 0;
            return;
        }
        //もしインタラクトが1回も押されていなければ抜ける
        if (input.interact <= 0)
        {
            //isTraining_ = false;
            return;
        }

        input.interact--;
        TrainingParamData data = trainingData_;
        trainingTool_.ExecuteTraining(ref data);
        trainingData_ = data;

        if(!isTraining_)
        {
            animationController_.TriggerTraining(trainingTool_.name_);
            isTraining_ = true;
        }

        Debug.Log("筋トレ!!");
        Debug.Log($"攻撃力：{trainingData_.attackPowerCount}");
        Debug.Log($"攻撃速度：{trainingData_.attackSpeedCount}");
        Debug.Log($"移動速度：{trainingData_.moveSpeedCount}");
        Debug.Log($"ジャンプ力：{trainingData_.jumpForceCount}");
        Debug.Log($"HP：{trainingData_.hpCount}");
    }

    private void Attack(PlayerInputData input)
    {

        //もし攻撃が押されていなければ抜ける
        if (!input.isAttack) return;

        //もし攻撃中なら抜ける
        if (isAttacking_) return;

        //ToDo：アニメーションを攻撃速度に応じて速度を変更して再生
        //ToDo：アニメーションのフレームで攻撃判定
        //ToDo：アニメーションの終了でフラグを戻す
        animationController_.TriggerAttack();
        animationController_.SetAttackSpeed(ATTACK_SPEED * battleStatus_.attackSpeed);

        isAttacking_ = true;
        input.isAttack = false;
    }

    private void Jump(PlayerInputData input)
    {
        //もしジャンプが押されていなければ抜ける
        if (!input.isJump) return;
        //もし地面に触れていなければ抜ける
        if (!isGrounded_)
        {
            input.isJump = false;
            return;
        }
        if (isAttacking_) return;

        Debug.Log("ジャンプ実行");
        animationController_.TriggerJumpUp();

        input.isJump = false;
        Vector3 vel = rb_.linearVelocity;
        vel.y = JUMP_FORCE * battleStatus_.jumpForce;
        rb_.linearVelocity = vel;
    }

    private void ChangeGymMode()
    {
        //ジム用のコントローラーの有効化
        gymController_.enabled = true;
        battleController_.enabled = false;
        controller_ = gymController_;

        playerMode_ = PlayerMode.GYM;
        return;
    }

    private void ChangeBattleMode()
    {
        //戦闘用のコントローラーの有効化
        gymController_.enabled = false;
        battleController_.enabled = true;
        controller_ = battleController_;

        //アクションマップの切り替え
        playerinput_.SwitchCurrentActionMap("Battle");

        //戦闘用ステータスを計算
        battleStatus_.CalculateBattleStatus(trainingData_);
        AddBaseStatus();
        ClampMinBattleStatus();

        playerMode_ = PlayerMode.BATTLE;
        return;
    }

    public void SwitchMode(PlayerMode mode)
    {
        switch (mode)
        {
            case PlayerMode.GYM:
                ChangeGymMode();
                break;
            case PlayerMode.BATTLE:
                ChangeBattleMode();
                break;
        }
    }

    private void AddBaseStatus()
    {
        battleStatus_.attackPower += ATTACK_POWER;
        //battleStatus_.attackSpeed *= ATTACK_SPEED;
        //battleStatus_.moveSpeed *= MOVE_SPEED;
        //battleStatus_.jumpForce *= JUMP_FORCE;
        battleStatus_.hp += health_.maxHp;
    }

    private void ClampMinBattleStatus()
    {
        //戦闘ステータスを下限値にクランプ
        if (battleStatus_.attackPower < MIN_BATTLE_STATUS.attackPower)
        {
            battleStatus_.attackPower = MIN_BATTLE_STATUS.attackPower;
        }
        if (battleStatus_.attackSpeed < MIN_BATTLE_STATUS.attackSpeed)
        {
            battleStatus_.attackSpeed = MIN_BATTLE_STATUS.attackSpeed;
        }
        if (battleStatus_.moveSpeed < MIN_BATTLE_STATUS.moveSpeed)
        {
            battleStatus_.moveSpeed = MIN_BATTLE_STATUS.moveSpeed;
        }
        if (battleStatus_.jumpForce < MIN_BATTLE_STATUS.jumpForce)
        {
            battleStatus_.jumpForce = MIN_BATTLE_STATUS.jumpForce;
        }
        if (battleStatus_.hp < MIN_BATTLE_STATUS.hp)
        {
            battleStatus_.hp = MIN_BATTLE_STATUS.hp;
        }

        health_.SetMaxHp(battleStatus_.hp);

        Debug.Log($"{battleStatus_.attackPower}");
        Debug.Log($"{battleStatus_.attackSpeed}");
        Debug.Log($"{battleStatus_.moveSpeed}");
        Debug.Log($"{battleStatus_.jumpForce}");
        Debug.Log($"{battleStatus_.hp}");
    }

    public void FinishAttack()
    {
        isAttacking_ = false;
        DisableAttackHitbox();

        animationController_.FinishAction();

        Debug.Log("攻撃終了");
    }

    public void EnableAttackHitbox()
    {
        if (hitbox_ != null)
        {
            hitbox_.SetActive(true);
            Debug.Log("攻撃判定ON");
        }
    }

    public void DisableAttackHitbox()
    {
        if (hitbox_ != null)
        {
            hitbox_.SetActive(false);
            Debug.Log("攻撃判定OFF");
        }
    }

    public void FinishTraining()
    {
        isTraining_ = false;
        animationController_.FinishAction();
    }
}