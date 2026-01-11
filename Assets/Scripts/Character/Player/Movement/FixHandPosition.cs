using UnityEngine;

public class FixHandPosition : MonoBehaviour
{
    void LateUpdate()
    {
        transform.localPosition = Vector3.zero;
    }
}
