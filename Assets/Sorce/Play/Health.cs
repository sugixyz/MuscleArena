using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("基礎体力")]
    [SerializeField] private int BASE_HP = 100;

    public int maxHp { get; private set; }
    public int currentHp { get; private set; }

    private Player owner;

    private void Awake()
    {
        maxHp = BASE_HP;
        currentHp = maxHp;

        owner = GetComponent<Player>();

        if (owner == null)
        {
            Debug.Log("プレイヤーを取得できませんでした");
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

        int playerId = owner.playerId_;
        GameEventManager.Instance.OnUpdateHpUI(currentHp, playerId);
    }

    public void Heal(int amount)
    {
        currentHp += amount;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

        int playerId = owner.playerId_;
        GameEventManager.Instance.OnUpdateHpUI(currentHp, playerId);
    }

    public bool IsDead()
    {
        if (currentHp <= 0) return true;
        else return false;
    }

    public void ResetHealth()
    {
        currentHp = maxHp;

        int playerId = owner.playerId_;
        GameEventManager.Instance.OnSetHpUI(maxHp, currentHp, playerId);
    }

    public void SetMaxHp(int _maxHp)
    {
        maxHp = _maxHp;
        ResetHealth();
    }

    public float GetHpRate()
    {
        return currentHp / (maxHp * 1.0f);
    }
}
