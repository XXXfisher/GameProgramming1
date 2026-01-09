using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolRadius = 5f;
    public float patrolWaitTime = 1.5f;
    private float patrolTimer;
    private Vector3 patrolCenter;


    [Header("Attack Settings")]
    public float attackRange = 2.0f;
    public float attackCooldown = 3.0f;

    [Header("PopUp Settings")]
    public Animator animator;
    public string popUpTrigger;
    private bool hasPoppedUp = false;

    private NavMeshAgent agent;
    private Transform playerTransform;

    private IEnemyMover mover;
    private IEnemyAttacker attacker;
    private float lastAttackTime;
    private bool isFrozen = false;
    private Coroutine freezeCoroutine;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mover = GetComponent<IEnemyMover>();
        attacker = GetComponent<IEnemyAttacker>();

        patrolCenter = transform.position;// Use spawn point as patrol center
        SetRandomPatrolDestination();
    }

    void Update()
    {
        if (isFrozen) return;// Skip all logic while frozen

        // If currently attacking, only rotate toward player
        if (attacker != null && attacker.IsAttacking)
        {
            //mover.Stop();
            if (playerTransform != null)  FaceTarget(playerTransform.position); 
            return;
        }

        // Player detected
        if (playerTransform != null)
        {
            float dist = Vector3.Distance(transform.position, playerTransform.position);

            FaceTarget(playerTransform.position);

            // Player within attack range
            if (dist <= attackRange)
            {
                //mover.Stop();
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    attacker.AttackTo(playerTransform);
                    lastAttackTime = Time.time;
                }
                mover.MoveTo(playerTransform.position);
           
            }
        }
        else
        {
            HandlePatrol();
        }
    }

    /*
    * 
    * Patrol logic
    */
    void HandlePatrol()
    {
        agent.isStopped = false;

        if (!agent.pathPending &&
            agent.velocity.sqrMagnitude < 0.05f)
        {
            patrolTimer += Time.deltaTime;
            if (patrolTimer >= patrolWaitTime)
            {
                SetRandomPatrolDestination();
                patrolTimer = 0;
            }
        }
    }


    /*
     * 
     * Set a random valid destination within patrol radius
     */
    void SetRandomPatrolDestination()
    {
        const int maxAttempts = 20;
        float minMoveDistance = 0.5f; 

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
            Vector3 randomPos = patrolCenter + new Vector3(randomCircle.x, 0, randomCircle.y);

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPos, out hit, 0.8f, NavMesh.AllAreas))
            {
                if (Vector3.Distance(transform.position, hit.position) < minMoveDistance)
                    continue;

                mover?.MoveTo(hit.position);
                agent?.SetDestination(hit.position);
                return;
            }
        }

        mover?.MoveTo(patrolCenter);
    }


    void FaceTarget(Vector3 targetPosition)
    {
        if (playerTransform == null) return;
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }


    // perception
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerTransform = other.transform;

        if (!hasPoppedUp)
        {
            hasPoppedUp = true;

            if (animator != null)
            {
                animator.SetTrigger(popUpTrigger);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = null;
            if (agent.enabled) agent.ResetPath();
        }
    }

    /*
     * Freeze the enemy for a duration
     */
    public void Freeze(float duration)
    {
        if (freezeCoroutine != null)
            StopCoroutine(freezeCoroutine);

        freezeCoroutine = StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;

        agent.isStopped = true;
        mover?.Stop();

        yield return new WaitForSeconds(duration);

        agent.isStopped = false;
        isFrozen = false;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(patrolCenter, patrolRadius);
    }

}


