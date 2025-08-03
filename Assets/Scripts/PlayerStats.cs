using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHP = 100;
    private int currentHP;

    private void Awake()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        Debug.Log("Player took damage: " + damage + ", Current HP: " + currentHP);
        if (currentHP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(this);
    }
}
