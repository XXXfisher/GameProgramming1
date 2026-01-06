using Character.Player.Movement;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class MeleeAttacker : MonoBehaviour, IEnemyAttacker
{
    public bool IsAttacking { get; private set; }

    [Header("References")]
    public E_ProceduralWalking walkingScript;
    public Transform rightHandTarget;
    public E_IKDecisionController ikDecision;

    [Header("Weapon System (Socket)")]
    public Transform weaponSocket;
    public GameObject weaponPrefab;
    private Collider currentWeaponCollider;

    [Header("Attack Hand Settings")]
    public Transform attackStartPos;
    public Transform attackEndPos;
    public float attackDuration = 0.3f;
    public float windUpTime = 0.1f;
    public float recoverTime = 0.25f;

    [Header("Spine Settings")]
    public MultiAimConstraint spineAim;
    public MultiPositionConstraint spinePos;

    public AnimationCurve attackCurve;

    void Start()
    {
        if (weaponPrefab != null && weaponSocket != null)
        {
            GameObject spawnedWeapon = Instantiate(weaponPrefab, weaponSocket);

            spawnedWeapon.transform.localPosition = Vector3.zero;
            spawnedWeapon.transform.localRotation = Quaternion.identity;

            currentWeaponCollider = spawnedWeapon.GetComponent<Collider>();
            if (currentWeaponCollider == null)
                currentWeaponCollider = spawnedWeapon.GetComponentInChildren<Collider>();

            if (currentWeaponCollider != null)
                currentWeaponCollider.enabled = false;
        }
    }

    public void AttackTo(Transform target)
    {
        if (!IsAttacking) StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        IsAttacking = true;

        if (ikDecision != null)
        {
            ikDecision.SetRight(E_IKDecisionController.IKState.Attack);
            ikDecision.SetLeft(E_IKDecisionController.IKState.Attack);
        }

        if (walkingScript != null) walkingScript.enableArmSwing = false;

        Vector3 initialPos = rightHandTarget.localPosition;
        Quaternion initialRot = rightHandTarget.localRotation;

        // 1. Wind Up 
        float timer = 0f;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            float t = timer / windUpTime;

            rightHandTarget.localPosition = Vector3.Lerp(initialPos, attackStartPos.localPosition, t);
            rightHandTarget.localRotation = Quaternion.Slerp(initialRot, attackStartPos.localRotation, t);
            yield return null;
        }

        // Spine lean
        float spineTimer = 0f;
        float spineLeanTime = 0.1f;
        while (spineTimer < spineLeanTime)
        {
            spineTimer += Time.deltaTime;
            float t = spineTimer / spineLeanTime;
            spineAim.weight = Mathf.Lerp(0f, 1f, t);
            spinePos.weight = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        // 2. Charge
        float chargeTime = Random.Range(0.2f, 0.5f);// adjust charge time here!!!
        float chargeTimer = 0f;

        while (chargeTimer < chargeTime)
        {
            chargeTimer += Time.deltaTime;

            rightHandTarget.localPosition = attackStartPos.localPosition;
            rightHandTarget.localRotation = attackStartPos.localRotation;

            float shakeIntensity = 0.01f;
            float shakeSpeed = 20f;
            float x = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f;
            rightHandTarget.localPosition += new Vector3(x, y, 0f) * shakeIntensity;

            yield return null;
        }




        // 3. Slash 
        if (currentWeaponCollider != null) currentWeaponCollider.enabled = true;

        timer = 0f;
        while (timer < attackDuration)
        {
            timer += Time.deltaTime;
            float t = timer / attackDuration;
            float curveT = (attackCurve != null && attackCurve.length > 0) ? attackCurve.Evaluate(t) : t;

            rightHandTarget.localPosition = Vector3.Lerp(attackStartPos.localPosition, attackEndPos.localPosition, curveT);
            rightHandTarget.localRotation = Quaternion.Slerp(attackStartPos.localRotation, attackEndPos.localRotation, curveT);
            yield return null;
        }

        if (currentWeaponCollider != null) currentWeaponCollider.enabled = false;

        // 4. Recover
        timer = 0f;
        while (timer < recoverTime)
        {
            timer += Time.deltaTime;
            float t = timer / recoverTime;

            rightHandTarget.localPosition = Vector3.Lerp(attackEndPos.localPosition, initialPos, t);
            rightHandTarget.localRotation = Quaternion.Slerp(attackEndPos.localRotation, initialRot, t);

            yield return null;
        }

        spineTimer = 0f;
        while (spineTimer < spineLeanTime)
        {
            spineTimer += Time.deltaTime;
            float t = spineTimer / spineLeanTime;
            spineAim.weight = Mathf.Lerp(1f, 0f, t);
            spinePos.weight = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }


        // 5. Finish
        if (walkingScript != null) walkingScript.enableArmSwing = true;
        if (ikDecision != null)
        {
            ikDecision.SetRight(E_IKDecisionController.IKState.Swing);
            ikDecision.SetLeft(E_IKDecisionController.IKState.Swing);
        }
        IsAttacking = false;
    }
}
