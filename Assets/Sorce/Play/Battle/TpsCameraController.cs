using UnityEngine;

public class TpsCameraController   : MonoBehaviour
{
    [Header("ターゲットからのオフセット")]
    [SerializeField] private Vector3 offset_ = new(0.0f, 3.0f, -5.0f);
    [Header("ターゲットからの視線オフセット")]
    [SerializeField] private Vector3 lookAtOffset_ = new(0.0f, 1.0f, 0.0f);
    [Header("追跡スピード")]
    [SerializeField] private float smoothSpeed_ = 12.0f;

    //追跡対象
    private Transform followTarget_;

    public void SetTarget(Transform target)
    {
        followTarget_ = target;
    }

    private void LateUpdate()
    {
        if (followTarget_ == null) return;

        //ターゲットの後ろに移動
        Quaternion yaw = Quaternion.Euler(0.0f, followTarget_.eulerAngles.y, 0.0f);
        Vector3 desiredPos = followTarget_.position + yaw * offset_;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed_ * Time.deltaTime
         );

        transform.LookAt(followTarget_.position + lookAtOffset_);
    }
}
