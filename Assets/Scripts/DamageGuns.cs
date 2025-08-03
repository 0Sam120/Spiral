using Unity.Cinemachine;
using UnityEngine;

public class DamageGuns : MonoBehaviour
{
    private Transform firePoint;
    public CinemachineCamera cinemachineCamera;

    public float damage;
    public float range;
    public float soundRange;
    

    void Awake()
    {
        firePoint = cinemachineCamera.transform;
    }

    public void Shoot()
    {
        Collider[] enemyColliders;
        enemyColliders = Physics.OverlapSphere(firePoint.position, soundRange);
        foreach (Collider enemyCollider in enemyColliders)
        {
            EnemyAwareness enemy = enemyCollider.GetComponent<EnemyAwareness>();
            if (enemy != null)
            {
                Debug.Log("Gunshot alerted the enemy");
                enemy.isAggro = true;
            }
        }

        Ray gunRay = new Ray(firePoint.position, firePoint.forward);
        if(Physics.Raycast(gunRay, out RaycastHit hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);
            EnemyController enemy = hit.collider.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage((int)damage);
            }
        }
        else
        {
            Debug.Log("Missed");
        }
    }
}
