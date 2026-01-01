using UnityEngine;

public class TransformWatcher : MonoBehaviour
{
    Vector3 lastPos;
    Quaternion lastRot;

    void LateUpdate()
    {
        if (transform.position != lastPos || transform.rotation != lastRot)
        {
            Debug.LogError($"[TransformWatcher] {name} changed!\n" + StackTraceUtility.ExtractStackTrace());
            lastPos = transform.position;
            lastRot = transform.rotation;
        }
    }
}
