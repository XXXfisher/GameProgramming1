using System.Collections;
using UnityEngine;

public class ProceduralWalking : MonoBehaviour
{
    public Transform leftFootTarget;
    public Transform rightFootTarget;

    public float stepLength = 0.5f;
    public float stepHeight = 0.3f;
    public float stepSpeed = 8.0f;
    public float stepOvershoot = 0.3f;

    private Vector3 leftFootPos;
    private Vector3 rightFootPos;

    public LayerMask groundLayer;

    private Vector3 lastBodyPos;
    private Vector3 bodyVelocity;
    private bool isLeftFootStepping = false;
    private bool isRightFootStepping = false;

    void Start()
    {
        leftFootPos = GetGroundPos(leftFootTarget.position);
        rightFootPos = GetGroundPos(rightFootTarget.position);

        lastBodyPos = transform.position;

        leftFootTarget.position = leftFootPos;
        rightFootTarget.position = rightFootPos;
    }

    void Update()
    {
        bodyVelocity = (transform.position - lastBodyPos) / Time.deltaTime;

        lastBodyPos = transform.position;

        Vector3 leftIdealPos = GetGroundPos(transform.position + (-transform.right * 0.1f) + (bodyVelocity * 0.1f));
        Vector3 rightIdealPos = GetGroundPos(transform.position + (transform.right * 0.1f) + (bodyVelocity * 0.1f));

        if (!isLeftFootStepping && !isRightFootStepping && Vector3.Distance(leftIdealPos, leftFootPos) > stepLength)
        {
            isLeftFootStepping = true;
            leftFootPos = leftIdealPos + (bodyVelocity.normalized * stepOvershoot);
            StartCoroutine(MoveFoot(leftFootPos, true));
        }
        else if (!isRightFootStepping && !isLeftFootStepping && Vector3.Distance(rightIdealPos, rightFootPos) > stepLength)
        {
            isRightFootStepping = true;
            rightFootPos = rightIdealPos + (bodyVelocity.normalized * stepOvershoot);
            StartCoroutine(MoveFoot(rightFootPos, false));
        }
    }

    Vector3 GetGroundPos(Vector3 origin)
    {
        RaycastHit hit;
        if (Physics.Raycast(origin + Vector3.up * 0.5f, Vector3.down, out hit, 10.0f, groundLayer))
        {
            return hit.point;
        }
        return origin;

 
    }

    IEnumerator MoveFoot(Vector3 targetPos, bool isLeftFoot)
    {
        if (isLeftFoot) isLeftFootStepping = true; else isRightFootStepping = true;

        Vector3 startPos = isLeftFoot ? leftFootTarget.position : rightFootTarget.position;
        float t = 0f;

        while (t < 1)

        {
            float fraction = Mathf.Clamp01(t);

            t += Time.deltaTime * stepSpeed;

            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);

            currentPos.y += Mathf.Sin(t * Mathf.PI) * stepHeight;

            if (isLeftFoot)
                leftFootTarget.position = currentPos;
            else
                rightFootTarget.position = currentPos;
            yield return null;
        }
        if (isLeftFoot)
        {
            leftFootTarget.position = targetPos;
            isLeftFootStepping = false;
        }

        else
        {
            rightFootTarget.position = targetPos;
            isRightFootStepping = false;
        }
    }
}
  
