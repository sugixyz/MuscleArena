using UnityEngine;

public class TpsCameraController : MonoBehaviour
{
    [Header("ターゲットからのオフセット")]
    [SerializeField] private Vector3 offset_ = new(0.0f, 3.0f, -5.0f);
    [Header("ターゲットからの視線オフセット")]
    [SerializeField] private Vector3 lookAtOffset_ = new(0.0f, 1.0f, 0.0f);
    [Header("追跡スピード")]
    [SerializeField] private float smoothSpeed_ = 18.0f;

    [Header("上下回転（X軸）設定")]
    [SerializeField] private float pitchSpeed_ = 120.0f;
    [SerializeField] private float minPitch_ = -30.0f;
    [SerializeField] private float maxPitch_ = 60.0f;

    private Transform followTarget_;
    private float pitch_ = 10.0f;

    public void SetTarget(Transform target)
    {
        followTarget_ = target;
    }

    public void AddPitch(float verticalInput)
    {
        pitch_ += verticalInput * pitchSpeed_ * Time.deltaTime;
        pitch_ = Mathf.Clamp(pitch_, minPitch_, maxPitch_);
    }

    private void LateUpdate()
    {
        if (followTarget_ == null) return;

        // ターゲットのY回転に合わせて後ろへ回り込み、上下角度（X軸）を足す
        Quaternion yawRot = Quaternion.Euler(0.0f, followTarget_.eulerAngles.y, 0.0f);
        Quaternion orbitRot = yawRot * Quaternion.Euler(pitch_, 0.0f, 0.0f);

        Vector3 desiredPos = followTarget_.position + orbitRot * offset_;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            1.0f - Mathf.Exp(-smoothSpeed_ * Time.deltaTime)
        );

        transform.LookAt(followTarget_.position + lookAtOffset_);
    }
}