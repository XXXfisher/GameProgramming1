using UnityEngine;
using UnityEngine.AI;

public class WiggleMover : MonoBehaviour, IEnemyMover
{
    private NavMeshAgent navAgent;

    [Header("Chain IK Targets")]
    public Transform midHint;     // 中段
    public Transform tipTarget;   // 末端（tip）

    [Header("Motion Settings")]
    public float liftHeight = 0.4f;      // 抬起高度
    public float forwardDistance = 0.6f; // 前伸距离
    public float cycleSpeed = 2f;        // 动作速度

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
        // 计算移动速度
        velocity = (transform.position - lastPos) / Time.deltaTime;
        lastPos = transform.position;

        // 如果不动，就不执行动作
        if (velocity.magnitude < 0.05f)
            return;

        AnimateLiftAndDrop();
    }

    void AnimateLiftAndDrop()
    {
        float t = Mathf.PingPong(Time.time * cycleSpeed, 1f);

        // -------------------------
        // 1. midHint 抬起（前半段）
        // -------------------------
        float midLift = Mathf.Sin(t * Mathf.PI); // 0 → 1 → 0
        midHint.localPosition = midInitial + Vector3.up * liftHeight * midLift;

        // -------------------------
        // 2. tipTarget 延迟抬起（后半段）
        // -------------------------
        float tipT = Mathf.Clamp01((t - 0.3f) * 1.5f); // 延迟 0.3 秒
        float tipLift = Mathf.Sin(tipT * Mathf.PI);

        // tip 前伸 + 抬起
        Vector3 forward = transform.InverseTransformDirection(velocity.normalized);
        tipTarget.localPosition =
            tipInitial +
            forward * forwardDistance * tipT +   // 前伸
            Vector3.up * liftHeight * tipLift;   // 抬起

        // -------------------------
        // 3. tip 落地（Raycast）
        // -------------------------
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
