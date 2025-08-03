using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Animator spriteAnim;
    private AngleToPlayer angleToPlayer;

    private int hp;

    public int maxHP;

    private void Awake()
    {
        hp = maxHP;
        spriteAnim = GetComponentInChildren<Animator>();
        angleToPlayer = GetComponent<AngleToPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        spriteAnim.SetFloat("spriteRot", angleToPlayer.lastIndex);
    }

    public void TakeDamage(int damage)
    {
        spriteAnim.Play("hit");
        hp -= damage;
        Debug.Log("Enemy took damage: " + damage + ", remaining HP: " + hp);
        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        spriteAnim.Play("die");
        Destroy(GetComponent<EnemyAwareness>()); // Remove enemy awareness component
        Destroy(gameObject, 0.5f); // Destroy after 1 second to allow the death animation to play
    }
}
