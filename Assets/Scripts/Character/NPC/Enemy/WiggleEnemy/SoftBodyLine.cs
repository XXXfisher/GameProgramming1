using UnityEngine;

public class SoftBodyLine : MonoBehaviour
{
    public Transform bottom;
    public Transform mid;
    public Transform tip;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 3;
    }

    void LateUpdate()
    {
        if (bottom == null || mid == null || tip == null) return;

        lr.SetPosition(0, bottom.position);
        lr.SetPosition(1, mid.position);
        lr.SetPosition(2, tip.position);
    }
}
