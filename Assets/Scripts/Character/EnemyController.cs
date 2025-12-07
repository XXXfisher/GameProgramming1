using Player;
using UnityEngine;
using UnityEngine.AI;

namespace Character
{
    public class EnemyController : MonoBehaviour
    {

        private NavMeshAgent agent;

        private Transform playerTransform;

        public float attackRange = 2.0f;
        public float attackDamage = 5.0f;

        public bool isOnCooldown;
        public float attackCooldown = 2.0f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        // Update is called once per frame
        void Update()
        {
            if (playerTransform != null)
            {
                agent.SetDestination(playerTransform.position);

                if ((playerTransform.position - transform.position).magnitude <= attackRange
                    && !isOnCooldown)
                {
                    Attack();
                }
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
            }
        }



        /*
         *
         *
         */
        private void Attack()
        {
            isOnCooldown = true;
            GameObject.FindGameObjectWithTag("Player")
                .GetComponent<HealthController>()
                .TakeDamage(attackDamage);
            Invoke("ResetAttackCooldown", attackCooldown);
        }

        private void ResetAttackCooldown()
        {
            isOnCooldown = false;
        }
    }
}

