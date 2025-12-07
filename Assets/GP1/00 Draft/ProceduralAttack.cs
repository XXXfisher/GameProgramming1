using System.Collections;
using UnityEngine;

public class ProceduralAttack : MonoBehaviour
{
    [Header("References")]
    public ProceduralWalking walkingScript; //override arm swinging

    public Transform rightHandTarget;

    [Header("Attack Settings")]
    public Transform attackStartPos;
    public Transform attackEndPos;
    public float attackDuration = 0.3f;
    public float windUpTime = 0.1f; 
    public AnimationCurve attackCurve;

    private bool isAttacking = false;
    private bool isHoldingCharge = false;

    [Header("Weapon")]
    public Collider damageCollider; // weapons that can deal damage

    public void StartAttack()
    {
        if (!isAttacking)
        {
            isHoldingCharge = true;
            StartCoroutine(ChargeAndSlash());
        }
    }

    public void ReleaseAttack()
    {
        isHoldingCharge = false;
    }

    IEnumerator ChargeAndSlash()
    {
        isAttacking = true;

        walkingScript.enableArmSwing = false;

        Vector3 initialPos = rightHandTarget.position;
        Quaternion initialRot = rightHandTarget.rotation;

        float timer = 0f;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            float t = timer / windUpTime;

            rightHandTarget.position = Vector3.Lerp(initialPos, attackStartPos.position, t);
            rightHandTarget.rotation = Quaternion.Slerp(initialRot, attackStartPos.rotation, t);
            yield return null;
        }

        while (isHoldingCharge)
        {

            rightHandTarget.position = attackStartPos.position;
            rightHandTarget.rotation = attackStartPos.rotation;

            yield return null; 
        }

        if(damageCollider != null) // can take damage
        {
            damageCollider.enabled = true;
        }


        timer = 0f;
        while (timer < attackDuration)
        {
            timer += Time.deltaTime;
            float t = timer / attackDuration;

            float curveT = attackCurve.Evaluate(t);

            rightHandTarget.position = Vector3.Lerp(attackStartPos.position, attackEndPos.position, curveT);
            rightHandTarget.rotation = Quaternion.Slerp(attackStartPos.rotation, attackEndPos.rotation, curveT);
            yield return null;
        }

        if(damageCollider != null)// can't take damage
        {
            damageCollider.enabled = false;
        }

        walkingScript.enableArmSwing = true;
        isAttacking = false;
    }
}