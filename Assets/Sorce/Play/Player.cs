using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("各コントローラー")]
    [SerializeField] private PlayerGymController gymController_;
    [SerializeField] private PlayerBattleController battleController_;
    [Header("移動速度")]
    [SerializeField] private float MOVE_SPEED = 1.0f;
    [Header("回転速度")]
    [SerializeField] private float ROTATE_SPEED = 10.0f;
    [Header("回転感度")]
    [SerializeField] private float STICK_SENSITIVITY = 180.0f;  //度/秒
    [SerializeField] private float MOUSE_SENSITIVITY = 0.15f;   //度/px
    [Header("ジャンプ力")]
    [SerializeField] private float JUMP_FORCE = 6.0f;

    //プレイヤーID
    public int playerId_;
    //トレーニングデータ
    public TrainingParamData trainingData_;
    //現在使える筋トレ器具
    public TrainingTool trainingTool_ { get; private set; }
    //戦闘データ
    public BatteryStatus battleStatus_;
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

    private void Start()
    {
        SwitchMode(PlayerMode.GYM);

        rb_ = GetComponent<Rigidbody>();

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
    }

    private void OnTriggerEnter(Collider other)
    {
        TrainingTool tool = other.gameObject.GetComponent<TrainingTool>();
        if (tool == null) return;

        trainingTool_ = tool;
    }

    private void OnTriggerExit(Collider other)
    {
        trainingTool_ = null;
    }

    private void MoveInGym(PlayerInputData input)
    {
        Vector2 move = input.move;
        //もし入力ベクトルが0ベクトルなら抜ける
        if (move == Vector2.zero)
        {
            rb_.linearVelocity = Vector3.zero;
            return;
        }

        //水平面基準の前方ベクトル
        Vector3 forward = Vector3.forward;
        forward.y = 0.0f;
        forward.Normalize();

        //す平面基準の右方向ベクトルを作る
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
        vel = moveDirection * MOVE_SPEED;
        vel.y = rb_.linearVelocity.y;
        rb_.linearVelocity = vel;
    }

    private void Rotate(PlayerInputData input)
    {
        Vector2 raw = input.rotate;
        if (raw.sqrMagnitude < 0.0001f) return;

        Vector2 deltaAngle = Vector2.zero;
        if(controlScheme_ == "Keyboard&Mouse")
        {
            deltaAngle = raw * MOUSE_SENSITIVITY;
        }
        else
        {
            deltaAngle = raw * STICK_SENSITIVITY * Time.deltaTime;
        }

        transform.Rotate(Vector3.up, deltaAngle.x, Space.World);
    }

    private void Training(PlayerInputData input)
    {
        //もしインタラクトが1回も押されていなければ抜ける
        if (input.interact <= 0) return;
        //もし使用できる筋トレ器具がなければ抜ける
        if (trainingTool_ == null)
        {
            input.interact = 0;
            return;
        }

        input.interact--;
        var data = trainingData_;
        trainingTool_.ExecuteTraining(ref data);
        trainingData_ = data;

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

        input.isAttack = false;
    }

    private void Jump(PlayerInputData input)
    {
        //もしジャンプが押されていなければ抜ける
        if (!input.isJump) return;

        Debug.Log("ジャンプ実行");

        input.isJump = false;
        Vector3 vel = rb_.linearVelocity;
        vel.y = JUMP_FORCE;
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

        //コントロールスキームの変更
        controlScheme_ = "Battle";
        playerinput_.SwitchCurrentActionMap(controlScheme_);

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

}
