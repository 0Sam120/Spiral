using UnityEngine;

public class ProjectileFiring : MonoBehaviour
{
    public Rigidbody rb;
    public LayerMask whatIsEnemy;

    public int damage;
    public int maxCollisions;
    public float maxLifetime;
    public bool destroyOnCollision;

    int collisionCount;

    private void Update()
    {
        if(collisionCount >= maxCollisions)
        {
            Debug.Log("Max collisions reached, destroying projectile.");
            Destroy(gameObject);
        }

        maxLifetime -= Time.deltaTime;
        if(maxLifetime <= 0)
        {
            Debug.Log("Projectile lifetime exceeded, destroying projectile.");
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player") && destroyOnCollision)
        {
            PlayerStats playerStats = collision.collider.GetComponent<PlayerStats>();
            if(playerStats != null)
            {
                playerStats.TakeDamage(damage);
                Debug.Log("Projectile collided with: " + collision.collider.name);
                Destroy(gameObject);
            }
        }
        
    }
}
