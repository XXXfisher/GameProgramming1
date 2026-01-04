using Character.Player.Attack;
using UnityEngine;
using UnityEngine.AI;

namespace Character.NPC.Enemy
{
    public class EnemyControllerIK : MonoBehaviour
    {
        private NavMeshAgent agent;

        private Transform playerTransform;

        public float attackRange = 2.0f;
        public float attackDamage = 5.0f;

        public bool isOnCooldown;
        public float attackCooldown = 2.0f;

        [Header("References")]
        public EnemyProceduralAttack attackScript; 
        public Transform player;                 



        private float cooldownTimer = 0f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            agent = GetComponent<NavMeshAgent>();

            if (attackScript == null)
            {
                attackScript = GetComponent<EnemyProceduralAttack>();
            }
        }

        // Update is called once per frame
        void Update()
        {
            cooldownTimer += Time.deltaTime;

            if (playerTransform != null)
            {
                agent.SetDestination(playerTransform.position);
                float distance = Vector3.Distance(transform.position, playerTransform.position);

                if (distance <= attackRange && cooldownTimer >= attackCooldown)
                {
                    PerformAttack();
                }
            }
        }

        void PerformAttack()
        {
            FaceTarget();

            if (attackScript != null)
            {
                attackScript.TriggerAttack();

                cooldownTimer = 0f;
            }
        }

        void FaceTarget()
        {
            if (playerTransform == null) return;

            Vector3 direction = (playerTransform.position - transform.position).normalized;
            direction.y = 0; 

            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
            }
        }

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

                if (agent.enabled) agent.ResetPath();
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
}
