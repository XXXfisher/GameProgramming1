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
        
        private void Start()
        {
            if (target != null)
            {
                navMeshAgent = GetComponent<NavMeshAgent>();
                navMeshAgent.SetDestination(target.position);
            }
            else
            {
                throw new Exception("NPC Movement controller target not set");
            }
        }

        private void Update()
        {
            if (shouldUpdateRoute)
            {
                navMeshAgent.SetDestination(target.position);
                
            }
        }

    }
}