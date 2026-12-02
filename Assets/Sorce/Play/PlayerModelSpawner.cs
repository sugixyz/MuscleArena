using UnityEngine;
using UnityEngine.Assemblies;

public class PlayerModelSpawner : MonoBehaviour
{
    [SerializeField] private Transform modelRoot_;
    [SerializeField] private GameObject[] playerModelPrefab_;

    private GameObject currenModelInstance_;

    public void ApplyModel(int playerId)
    {
        if (modelRoot_ == null) return;
        if (playerModelPrefab_ == null) return;
        if(playerModelPrefab_.Length == 0) return;

        //Ç∑Ç≈Ç…ÉÇÉfÉãÇ™Ç†ÇÈÇ»ÇÁçÌèú
        if (currenModelInstance_ != null)
        {
            Destroy(currenModelInstance_);
        }

        if (playerId < 0 || playerId >= playerModelPrefab_.Length)
        {
            Debug.LogError($"Invalid playerId: {playerId}");
            return;
        }
        currenModelInstance_ = Instantiate(playerModelPrefab_[playerId], modelRoot_);
        currenModelInstance_.transform.localPosition = Vector3.zero;
        currenModelInstance_.transform.localRotation = Quaternion.identity;
    }
}
