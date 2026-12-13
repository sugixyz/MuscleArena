using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("基礎体力")]
    [SerializeField] private int BASE_HP = 100;

    public int maxHp { get; private set; }
    public int currentHp { get; private set; }

    private void Awake()
    {
        maxHp = BASE_HP;
        ResetHealth();
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

    }

    public void Heal(int amount)
    {
        currentHp += amount;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
    }

    public bool IsDead()
    {
        if (currentHp <= 0) return true;
        else return false;
    }

    public void ResetHealth()
    {
        currentHp = maxHp;
    }

    public void SetMaxHp(int _maxHp)
    {
        maxHp = _maxHp;
        ResetHealth();
    }

    public float GetHpRate()
    {
        return currentHp / maxHp;
    }
}
