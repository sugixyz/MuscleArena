using UnityEngine;

public class Hitbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        Health health = other.GetComponent<Health>();
        if (health != null && player != null)
        {
            health.TakeDamage(player.battleStatus_.attackPower);

            Debug.Log("攻撃判定ヒット");
        }
    }
}
