using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyControllerIK : MonoBehaviour
{
    [Header("References")]
    public ProceduralAttack attackScript;
    public NavMeshAgent agent;
    public Transform playerTransform;

    [Header("Attack Settings")]
    public float attackRange = 2.0f; 
    public float attackDamage = 5.0f; 
    public float chargeTime = 0.5f;
    public float attackCooldown = 2.0f;

    public bool isCombatBusy = false;
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.stoppingDistance = attackRange;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTransform != null)
        {
            agent.SetDestination(playerTransform.position);

        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;

            FaceTarget();

            if (!isCombatBusy)
            {
                StartCoroutine(EnemyAttack());
            }
        }
        else
        {
            if (!isCombatBusy)
            {
                agent.isStopped = false;
                agent.SetDestination(playerTransform.position);
            }
        }

    }

    #region Enemy Attack Logic
    IEnumerator EnemyAttack()
    {
        isCombatBusy = true;

        attackScript.StartAttack();

        attackScript.ReleaseAttack();

        yield return new WaitForSeconds(attackCooldown);

        isCombatBusy = false; 
    }

    void FaceTarget()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    #endregion


    /*
     * Detects the player when they enter the enemy's trigger collider. 
     * 
    */
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = other.transform;
            Debug.Log("Enemy has detected the player!");

        }
    }

    /*
     * Stops chasing player when they exit hit detection range
    */
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = null;
            Debug.Log("Enemy has lost sight of the player.");
        }
    }

    /*
     * 
     * 
     */
//    private void Attack()
//    {
//        isOnCooldown = true;
//        GameObject.FindGameObjectWithTag("Player")
//            .GetComponent<HealthController>()
//            .TakeDamage(attackDamage);
//        Invoke("ResetAttackCooldown", attackCooldown);
//    }

//    private void ResetAttackCooldown()
//    {
//        isOnCooldown = false;
//    }
}


