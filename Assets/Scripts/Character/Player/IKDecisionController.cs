using UnityEngine;

public class IKDecisionController : MonoBehaviour
{
    [System.Serializable]
    public class HandIK
    {
        public Transform finalTarget;
        public Transform swingTarget;
        public Transform blockTarget;
        public Transform attackTarget;

        [Range(0, 1)] public float swingWeight;
        [Range(0, 1)] public float blockWeight;
        [Range(0, 1)] public float attackWeight;
    }

    public HandIK rightHand;
    public HandIK leftHand;



    void LateUpdate()
    {
        UpdateHand(rightHand);
        UpdateHand(leftHand);
    }

    void UpdateHand(HandIK hand)
    {
        if (hand.finalTarget == null) return;

        float total = hand.swingWeight + hand.blockWeight + hand.attackWeight;
        if (total < 0.001f) return;

        float sw = hand.swingWeight / total;
        float bw = hand.blockWeight / total;
        float aw = hand.attackWeight / total;

        hand.finalTarget.localPosition =
            hand.swingTarget.localPosition * sw +
            hand.blockTarget.localPosition * bw +
            hand.attackTarget.localPosition * aw;

        Quaternion blendSB = Quaternion.Slerp(
            hand.swingTarget.localRotation,
            hand.blockTarget.localRotation,
            bw
        );

        hand.finalTarget.localRotation = Quaternion.Slerp(
            blendSB,
            hand.attackTarget.localRotation,
            aw
        );
    }

    public enum IKState { Swing, Block, Attack }

    public void SetRight(IKState s) => SetHand(rightHand, s);
    public void SetLeft(IKState s) => SetHand(leftHand, s);

    private void SetHand(HandIK hand, IKState s)
    {
        if (hand == null) return;
        hand.swingWeight = (s == IKState.Swing) ? 1f : 0f;
        hand.blockWeight = (s == IKState.Block) ? 1f : 0f;
        hand.attackWeight = (s == IKState.Attack) ? 1f : 0f;
    }

}
