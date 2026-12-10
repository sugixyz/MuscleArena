using UnityEngine;
using UnityEngine.Assemblies;

public class PlayerModelSpawner : MonoBehaviour
{
    [SerializeField] private Transform modelRoot_;
    [SerializeField] private GameObject[] playerModelPrefab_;
    [SerializeField] private Animator targetAnimator_;

    private GameObject currentModelInstance_;

    private void Awake()
    {
        if(targetAnimator_ == null)
        {
            targetAnimator_ = GetComponent<Animator>();
        }
    }

    public void ApplyModel(int playerId)
    {
        if (modelRoot_ == null) return;
        if (playerModelPrefab_ == null) return;
        if(playerModelPrefab_.Length == 0) return;

        //すでにモデルがあるなら削除
        if (currentModelInstance_ != null)
        {
            Destroy(currentModelInstance_);
        }

        if (playerId < 0 || playerId >= playerModelPrefab_.Length)
        {
            Debug.LogError($"Invalid playerId: {playerId}");
            return;
        }
        currentModelInstance_ = Instantiate(playerModelPrefab_[playerId], modelRoot_);
        currentModelInstance_.transform.localPosition = Vector3.zero;
        currentModelInstance_.transform.localRotation = Quaternion.identity;

        //生成されたモデル側のAvatarを親Animatorに反映
        if(targetAnimator_ != null)
        {
            Animator animator = currentModelInstance_.GetComponent<Animator>();
            if(animator != null)
            {
                targetAnimator_.avatar = animator.avatar;
                animator.enabled = false; //モデル側のAnimatorは無効化
            }
        }
    }
}
