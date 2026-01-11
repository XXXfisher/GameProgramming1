using System;
using UnityEngine;
using UnityEngine.AI;

namespace Character.NPC
{
    public class NPCMovementController : MonoBehaviour
    {
        public Transform target;

        public bool shouldUpdateRoute = false;

        private NavMeshAgent navMeshAgent;

        private bool shouldMove = false;
        
        private void Start()
        {
            if (target == null)
            {
                throw new Exception("NPC Movement controller target not set");

            }
            navMeshAgent = GetComponent<NavMeshAgent>();

        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                shouldMove = true;
            }
        }

        private void Update()
        {
            if (shouldMove)
            {
                if (navMeshAgent.destination == Vector3.zero)
                {
                    navMeshAgent.SetDestination(target.position);
                }

                if (shouldUpdateRoute)
                {
                    navMeshAgent.SetDestination(target.position);

                }
            }
        }

    }
}