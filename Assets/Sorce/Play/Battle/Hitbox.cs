using UnityEngine;

public class Hitbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        Health health = other.GetComponentInParent<Health>();
        if (health != null && player != null)
        {
            health.TakeDamage(player.battleStatus_.attackPower);

            Debug.Log("攻撃判定ヒット");
        }
    }
}
