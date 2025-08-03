using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    EnemyAwareness enemyAwareness;


    void Awake()
    {
        enemyAwareness = GetComponentInParent<EnemyAwareness>();
    }

    public void Shoot()
    {
        enemyAwareness.Shooting();
    }
}
