using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("各コントローラー")]
    [SerializeField] private PlayerGymController gymController_;
    [SerializeField] private PlayerBattleController battleController_;
    [Header("移動速度")]
    [SerializeField] private float MOVE_SPEED = 1.0f;
    [Header("回転速度")]
    [SerializeField] private float ROTATE_SPEED = 10.0f;

    //プレイヤーID
    public int playerId_ { get; set; }
    //トレーニングデータ
    public TrainingParamData trainingData_ { get; set; }
    //現在使える筋トレ器具
    public TrainingTool trainingTool_ { get; private set; }
    //現在アクティブなコントローラー
    public PlayerController controller_ { get; private set; }
    //プリレイヤーのリジッドボディ
    private Rigidbody rb_;
    //プレイヤーのモード
    private PlayerMode playerMode_;
    //カメラの座標の参照
    public Transform cameraTransform { get; set; }
    //カメラ
    private Camera tpsCamera_;

    private void Start()
    {
        playerMode_ = PlayerMode.GYM;
        SwitchMode(playerMode_);

        rb_ = GetComponent<Rigidbody>();

        tpsCamera_ = GetComponent<Camera>();
        tpsCamera_.enabled = false;
    }

    private void Update()
    {
        PlayerInputData input = controller_.currentInput_;
        Move(input);

        switch (playerMode_)
        {
            case PlayerMode.GYM:
                Training(input);
                break;
            case PlayerMode.BATTLE:
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //TrainingTool tool = other.gameObject.GetComponentInParent<TrainingTool>();
        TrainingTool tool = other.gameObject.GetComponent<TrainingTool>();
        if (tool == null) return;

        trainingTool_ = tool;
    }

    private void OnTriggerExit(Collider other)
    {
        trainingTool_ = null;
    }

    private void Move(PlayerInputData input)
    {
        Vector2 move = input.move_;
        //もし入力ベクトルが0ベクトルなら抜ける
        if (move == Vector2.zero)
        {
            rb_.linearVelocity = Vector3.zero;
            return;
        }

        //水平面基準の前方ベクトル
        Vector3 forward = cameraTransform.forward;
        forward.y = 0.0f;
        forward.Normalize();

        //す平面基準の右方向ベクトルを作る
        Vector3 right = cameraTransform.right;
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

    private void Training(PlayerInputData input)
    {
        //もしインタラクトが1回も押されていなければ抜ける
        if (input.interact_ <= 0) return;
        //もし使用できる筋トレ器具がなければ抜ける
        if (trainingTool_ == null)
        {
            input.interact_ = 0;
            return;
        }

        input.interact_--;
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
