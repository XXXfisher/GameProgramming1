using UnityEngine;
using UnityEngine.AI;

public class WiggleMover : MonoBehaviour, IEnemyMover
{
    private NavMeshAgent navAgent;

    [Header("Chain IK Targets")]
    public Transform midHint;     
    public Transform tipTarget;   

    [Header("Motion Settings")]
    public float liftHeight = 0.4f;      
    public float forwardDistance = 0.6f; 
    public float cycleSpeed = 2f;        

    private Vector3 midInitial;
    private Vector3 tipInitial;

    private Vector3 lastPos;
    private Vector3 velocity;

    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (midHint != null)
            midInitial = midHint.localPosition;

        if (tipTarget != null)
            tipInitial = tipTarget.localPosition;
    }

    void Update()
    {
        velocity = (transform.position - lastPos) / Time.deltaTime;
        lastPos = transform.position;

        if (velocity.magnitude < 0.05f)
            return;

        AnimateLiftAndDrop();
    }

    void AnimateLiftAndDrop()
    {
        float t = Mathf.PingPong(Time.time * cycleSpeed, 1f);

        float midLift = Mathf.Sin(t * Mathf.PI); 
        midHint.localPosition = midInitial + Vector3.up * liftHeight * midLift;

        float tipT = Mathf.Clamp01((t - 0.3f) * 1.5f); 
        float tipLift = Mathf.Sin(tipT * Mathf.PI);

        Vector3 forward = transform.InverseTransformDirection(velocity.normalized);
        tipTarget.localPosition =
            tipInitial +
            forward * forwardDistance * tipT +   
            Vector3.up * liftHeight * tipLift;  

        RaycastHit hit;
        Vector3 worldTip = tipTarget.position;

        if (Physics.Raycast(worldTip + Vector3.up * 1f, Vector3.down, out hit, 3f))
        {
            worldTip.y = hit.point.y;
            tipTarget.position = worldTip;
        }
    }

    // IEnemyMover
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
}
