using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("References")]
    public Transform player;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Ranges")]
    public float chaseRange = 20f;
    public float stopDistance = 10f;

    [Header("Burst Shooting")]
    public int burstCount = 3;
    public float timeBetweenBursts = 2f;
    public float timeBetweenShots = 0.2f;
    public float projectileSpeed = 20f;

    [Header("Movement")]
    public float strafeDistance = 3f;
    public float moveCooldown = 2f;

    private NavMeshAgent agent;
    private float nextMoveTime;
    private float nextBurstTime;
    private bool isShooting = false;

    public TMP_Text deathMessageText;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            if (distanceToPlayer > stopDistance)
            {
                // Chase
                agent.SetDestination(player.position);
            }
            else
            {
                // In attack range
                HandleCombatMovement();

                Vector3 lookDir = (player.position - transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(new Vector3(lookDir.x, 0, lookDir.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

                if (!isShooting && Time.time >= nextBurstTime)
                {
                    StartCoroutine(BurstShoot());
                    nextBurstTime = Time.time + timeBetweenBursts;
                }
            }
        }
        else
        {
            // Out of range
            agent.ResetPath();
        }
    }

    void HandleCombatMovement()
    {
        if (Time.time < nextMoveTime) return;

        Vector3 strafeDir = Random.value > 0.5f ? transform.right : -transform.right;
        Vector3 strafeTarget = transform.position + strafeDir * strafeDistance;

        if (NavMesh.SamplePosition(strafeTarget, out NavMeshHit strafeHit, 2f, NavMesh.AllAreas))
        {
            agent.SetDestination(strafeHit.position);
        }
        else
        {
            Vector3 offsetDir = Quaternion.Euler(0, Random.Range(-90f, 90f), 0) * (player.position - transform.position).normalized;
            Vector3 aroundTarget = transform.position + offsetDir * strafeDistance;

            if (NavMesh.SamplePosition(aroundTarget, out NavMeshHit moveHit, 2f, NavMesh.AllAreas))
            {
                agent.SetDestination(moveHit.position);
            }
        }

        nextMoveTime = Time.time + moveCooldown;
    }

    IEnumerator BurstShoot()
    {
        isShooting = true;

        for (int i = 0; i < burstCount; i++)
        {
            Shoot();
            yield return new WaitForSeconds(timeBetweenShots);
        }

        isShooting = false;
    }

    void Shoot()
    {
        if (projectilePrefab && firePoint && player)
        {
            Vector3 directionToPlayer = (player.position + Vector3.up * 1.0f - firePoint.position);
            Vector3 forward = transform.forward;

            float maxShootingAngle = 90f;
            float angle = Vector3.Angle(forward, directionToPlayer);

            if (angle > maxShootingAngle)
            {
                return;
            }

            Vector3 shootDirection = directionToPlayer.normalized;

            GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.linearVelocity = shootDirection * projectileSpeed;
            }
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        QuitMenu1 quitMenu = FindFirstObjectByType<QuitMenu1>();
        if (quitMenu != null)
        {
            quitMenu.ShowDeathMenu("You Win!");
        }
        else
        {
            Debug.LogWarning("QuitMenu1 niet gevonden in de scene!");
        }

        // Enemy verwijderen
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}
