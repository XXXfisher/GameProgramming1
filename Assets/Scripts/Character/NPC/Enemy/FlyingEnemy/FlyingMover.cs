using UnityEngine;
using UnityEngine.AI;

public class FlyingMover : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float floatHeight = 0.2f;

    private NavMeshAgent agent;
    private float baseOffsetOriginal;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        baseOffsetOriginal = agent.baseOffset;
    }

    void Update()
    {
        if (agent != null)
        {
            float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            agent.baseOffset = baseOffsetOriginal + offset;
        }
    }
}
