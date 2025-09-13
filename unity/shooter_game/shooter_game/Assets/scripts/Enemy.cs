using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class EnemyController : MonoBehaviour
{
    [Header("General Movement")]
    [SerializeField] Transform target;
    [SerializeField] float chaseRange = 15f;
    [SerializeField] float patrolSpeed = 1.8f;
    [SerializeField] float chaseSpeed = 3f;
    [SerializeField] float stopDistance = 5f;
    [SerializeField] float idleTolerance = 0.5f;  // extra buffer around stopDistance
    [SerializeField] string waypointTag = "Waypoint";

    [Header("Vision")]
    [SerializeField] LayerMask visionObstructionMask;
    [SerializeField] Transform eyePosition;

    [Header("Patrol/Chase Timing")]
    [SerializeField] float postChaseCooldown = 5f;
    [SerializeField] float waitDuration = 2f;

    [Header("Shooting Settings")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 1f;
    [SerializeField] float projectileSpeed = 20f;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;


    private Transform[] waypoints;
    private int waypointIndex;
    private NavMeshAgent agent;
    private Animator animator;

    private bool isChasing;
    private bool wasChasing;
    private bool wasStoppedChase;

    private bool isWaiting;
    private float waitTimer;
    private float timeSinceLastChase;
    private float fireCooldown;

    private Kansloos kansloos;

    public Canvas Canvas;
    public TMP_Text resultText;

    void Start()
    {
        kansloos = FindObjectOfType<Kansloos>();

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;

        // Gather waypoints
        var objs = GameObject.FindGameObjectsWithTag(waypointTag);
        waypoints = new Transform[objs.Length];
        for (int i = 0; i < objs.Length; i++)
            waypoints[i] = objs[i].transform;

        agent.speed = patrolSpeed;
        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[waypointIndex].position);
    }

    void FixedUpdate()
    {
        isChasing = false;
        EnemyTargetFind();

        bool atStopDistance = false;

        // --- CHASE & RETREAT ---
        if (isChasing && target != null)
        {
            float dist = Vector3.Distance(transform.position, target.position);
            Vector3 toTarget = (target.position - transform.position).normalized;

            // If too close, retreat
            if (dist < stopDistance - idleTolerance)
            {
                agent.isStopped = false;
                agent.speed = chaseSpeed;
                Vector3 retreatPoint = target.position - toTarget * stopDistance;
                agent.SetDestination(retreatPoint);
            }
            // If too far, chase
            else if (dist > stopDistance + idleTolerance)
            {
                agent.isStopped = false;
                agent.speed = chaseSpeed;
                Vector3 chasePoint = target.position - toTarget * stopDistance;
                agent.SetDestination(chasePoint);
            }
            // Otherwise hold position
            else
            {
                atStopDistance = true;
                agent.isStopped = true;
            }
        }
        else
        {
            agent.isStopped = false;
        }

        // --- ANIMATIONS ---
        if (atStopDistance && !wasStoppedChase)
        {
            animator.ResetTrigger("running");
            animator.SetTrigger("idle");
        }
        else if (isChasing && !atStopDistance && !wasChasing)
        {
            animator.ResetTrigger("idle");
            animator.SetTrigger("running");
        }
        else if (isChasing && !atStopDistance && wasStoppedChase)
        {
            animator.ResetTrigger("idle");
            animator.SetTrigger("running");
        }

        wasStoppedChase = atStopDistance;
        wasChasing = isChasing;

        // --- PATROL WAITING ---
        HandlePatrolWaiting();

        // --- LOOK & SHOOT tijdens chase ---
        if (isChasing)
        {
            LookAtTarget();
            HandleShooting();  // <-- nu altijd schieten tijdens jagen, ook als hij beweegt
        }
        else
        {
            fireCooldown = 0f; // reset firing cooldown when not in firing state
        }
    }



    private void HandlePatrolWaiting()
    {
        if (!isChasing)
        {
            timeSinceLastChase += Time.deltaTime;

            if (timeSinceLastChase >= postChaseCooldown)
            {
                if (!isWaiting && !agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    isWaiting = true;
                    waitTimer = 0f;
                    animator.SetTrigger("idle");
                }

                if (isWaiting)
                {
                    waitTimer += Time.deltaTime;
                    if (waitTimer >= waitDuration)
                    {
                        animator.SetTrigger("walk");
                        agent.speed = patrolSpeed;
                        isWaiting = false;
                        waypointIndex = (waypointIndex + 1) % waypoints.Length;
                        agent.SetDestination(waypoints[waypointIndex].position);
                    }
                }
            }
        }
        else
        {
            timeSinceLastChase = 0f;
        }
    }

    private void EnemyTargetFind()
    {
        if (target == null) return;
        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        if (distanceToTarget > chaseRange) return;

        Vector3 dir = (target.position - eyePosition.position).normalized;
        float rayDist = Vector3.Distance(eyePosition.position, target.position);

        if (Physics.Raycast(eyePosition.position, dir, out var hit, rayDist, ~0))
        {
            if (hit.transform == target)
            {
                isChasing = true;
                isWaiting = false;
                agent.speed = chaseSpeed;
            }
        }
    }

    private void LookAtTarget()
    {
        Vector3 lookDir = (target.position - transform.position);
        lookDir.y = 0;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(lookDir);
        }
    }

    private void HandleShooting()
    {
        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;
            return;
        }

        if (projectilePrefab == null || firePoint == null || target == null)
            return;

        // Spawn projectile
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Vector3 dir = (target.position - firePoint.position).normalized;
        var rb = proj.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = dir * projectileSpeed;
        proj.transform.forward = dir;

        fireCooldown = 1f / fireRate;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            Die();
            kansloos.RegisterKill();
        }
    }

    private void Die()
    {
        Destroy(gameObject);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        if (eyePosition != null && target != null)
            Debug.DrawLine(eyePosition.position, target.position, Color.red);
    }

}
