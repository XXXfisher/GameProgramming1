using Cinemachine.Utility;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Wiggle : MonoBehaviour

{
    private NavMeshAgent navAgent;

    [Header("IK Settings")]
    public Transform tip;
    public Transform mid;


    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }


   



    #region IEnemyMover implementation
    /*
     * IEnemyMover implementation
     * 
     */
    public void MoveTo(Vector3 destination)
    {
        if (!navAgent.enabled) return;
        navAgent.isStopped = false;
        navAgent.SetDestination(destination);
    }

    public void Stop()
    {
        if (navAgent.enabled) navAgent.isStopped = true;
    }
    #endregion
}

