﻿using UnityEngine;

public class ArmSwing : MonoBehaviour
{
    public Transform leftHandIKTarget;
    public Transform rightHandIKTarget;

    public Transform leftPosBack;
    public Transform leftPosFront;

    public Transform rightPosFront;
    public Transform rightPosBack;

    public AnimationCurve swingCurve;

    //[Range(0,1)]
    public float swingSpeed = 1f;
    //public float T;

    private float T = 0f;

    void Update()
    {
        T += Time.deltaTime * swingSpeed;

        float baseT = Mathf.PingPong(T, 1f);

        float tLeft = swingCurve.Evaluate(baseT);
        float tRight = swingCurve.Evaluate(1f - baseT);

        if (leftHandIKTarget != null && leftPosBack != null && leftPosFront != null)
        {
            leftHandIKTarget.position = Vector3.Lerp(leftPosBack.position, leftPosFront.position, tLeft);
            leftHandIKTarget.rotation = Quaternion.Slerp(leftPosBack.rotation, leftPosFront.rotation, tLeft);
        }

        if (rightHandIKTarget != null && rightPosBack != null && rightPosFront != null)
        {
            rightHandIKTarget.position = Vector3.Lerp(rightPosBack.position, rightPosFront.position, tRight);
            rightHandIKTarget.rotation = Quaternion.Slerp(rightPosBack.rotation, rightPosFront.rotation, tRight);
        }
    }
}

//public void To0(float speed = 1f)
//{
//    swingSpeed = -speed;
//}

//public void To1(float speed = 1f)
//{
//    swingSpeed = +speed;
//}
