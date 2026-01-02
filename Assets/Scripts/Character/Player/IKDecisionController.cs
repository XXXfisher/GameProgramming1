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
        public Transform spellTarget;

        [Range(0, 1)] public float swingWeight;
        [Range(0, 1)] public float blockWeight;
        [Range(0, 1)] public float attackWeight;
        [Range(0, 1)] public float spellWeight;
    }

    public HandIK rightHand;
    public HandIK leftHand;

    public enum IKMode { Swing, Block, Attack, Spell }

    void LateUpdate()
    {
        UpdateHand(rightHand);
        UpdateHand(leftHand);
    }

    void UpdateHand(HandIK hand)
    {
        Debug.Log($"L spell={leftHand.spellWeight} block={leftHand.blockWeight} swing={leftHand.swingWeight}");

        if (hand.finalTarget == null) return;

        float total = hand.swingWeight + hand.blockWeight + hand.attackWeight + hand.spellWeight;
        if (total < 0.001f) return;

        float sw = hand.swingWeight / total;
        float bw = hand.blockWeight / total;
        float aw = hand.attackWeight / total;
        float pw = hand.spellWeight / total;

        hand.finalTarget.localPosition =
            hand.swingTarget.localPosition * sw +
            hand.blockTarget.localPosition * bw +
            hand.attackTarget.localPosition * aw +
            hand.spellTarget.localPosition * pw; 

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

        hand.finalTarget.localRotation = Quaternion.Slerp(
            hand.finalTarget.localRotation,
            hand.spellTarget.localRotation,
            pw
        );
    }
}
