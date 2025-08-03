using UnityEngine;
using UnityEngine.AI;

public class EnemyAwareness : MonoBehaviour
{

    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;
    public Vector3 walkPoint;
    public GameObject projectile;
    public Animator animator;

    public int hitscanDamage;
    public int meleeDamage;
    public float walkPointRange;
    public float timeBetweenAttacks;
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange, playerInMeleeRange;
    public bool isAggro;
    public bool isHitscan;
    public bool rangedCapable;

    bool walkPointSet;
    bool alreadyAttacked;

    public void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        isAggro = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
        playerInMeleeRange = Physics.CheckSphere(transform.position, 5f, whatIsPlayer);

        if(!isAggro && !playerInAttackRange) Patroling();
        if(isAggro && !playerInAttackRange) Pursuing();
        if(isAggro && playerInAttackRange) Attacking();
    }

    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if(distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }

    private void Pursuing()
    {
        agent.SetDestination(player.position);
    }

    private void Attacking()
    {
        if(!alreadyAttacked)
        {
            animator.Play("Attack");

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    public void Shooting()
    {
        if (rangedCapable)
        {
            agent.SetDestination(transform.position);

            if (isHitscan)
            {
                Ray gunRay = new Ray(transform.position, transform.forward);
                if (Physics.Raycast(gunRay, out RaycastHit hit, attackRange))
                {
                    Debug.Log("Hit: " + hit.collider.name);
                    PlayerStats player = hit.collider.GetComponent<PlayerStats>();
                    if (player != null)
                    {
                        player.TakeDamage(hitscanDamage);
                    }
                }
                else
                {
                    Debug.Log("Missed");
                }
            }
            else
            {
                Vector3 spawnPosition = transform.position + transform.forward * 1f + transform.up * 1f;
                Rigidbody rb = Instantiate(projectile, spawnPosition, Quaternion.identity).GetComponent<Rigidbody>();
                rb.AddForce(transform.forward * 8f, ForceMode.Impulse);
            }
        }
        else if (playerInMeleeRange)
        {
            PlayerStats playerStats = player.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(meleeDamage); // Example damage value
                Debug.Log("Melee attack executed");
            }
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;
        }
    }
}
