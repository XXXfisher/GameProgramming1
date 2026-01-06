using UnityEngine;
using UnityEngine.AI;
using Character.Player.Movement;

public class HumanoidMover : MonoBehaviour, IEnemyMover
{
    private NavMeshAgent agent;
    public E_ProceduralWalking walkingScript;

    void Awake() => agent = GetComponentInParent<NavMeshAgent>();

    public void MoveTo(Vector3 destination)
    {
        if (!agent.enabled) return;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (agent.enabled) agent.isStopped = true;
    }
}