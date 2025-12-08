using System.Collections;
using Character.Player.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using Character.NPC;

namespace Character.Player.Attack
{
    public class PlayerProceduralAttack : MonoBehaviour
    {
        [Header("References")]
        public ProceduralWalking walkingScript;
        public Transform rightHandTarget;
        public StaminaController staminaController;

        [Header("Weapon System (Socket)")]
        public Transform weaponSocket;      
        public GameObject weaponPrefab;  
        private Collider currentWeaponCollider; 

        [Header("Attack Settings")]
        public Transform attackStartPos;
        public Transform attackEndPos;
        public float attackDuration = 0.3f;
        public float windUpTime = 0.1f;
        public float attackStaminaCost = 20f;

        public AnimationCurve attackCurve;

        private bool isAttacking = false;

        void Start()
        {
            if (staminaController == null)
            {
                staminaController = GetComponent<StaminaController>();
            }

            if (weaponPrefab != null && weaponSocket != null)
            {
                GameObject spawnedWeapon = Instantiate(weaponPrefab, weaponSocket);

                spawnedWeapon.transform.localPosition = Vector3.zero;
                spawnedWeapon.transform.localRotation = Quaternion.identity;

                currentWeaponCollider = spawnedWeapon.GetComponent<Collider>(); // Try to get collider from the root and enable when attacking

                if (currentWeaponCollider == null)
                {
                    currentWeaponCollider = spawnedWeapon.GetComponentInChildren<Collider>();
                }

                if (currentWeaponCollider != null)
                    currentWeaponCollider.enabled = false;
            }
        }

        void Update()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !isAttacking)
            {
                if (staminaController != null)
                {
                    if (staminaController.ConsumeStamina(attackStaminaCost))
                        StartCoroutine(ChargeAndSlash());
                }
                else
                {
                    Debug.Log("stamina not enough！");
                }
            }
        }

        IEnumerator ChargeAndSlash()
        {
            isAttacking = true;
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

            // 2. Charge
            while (Mouse.current.leftButton.isPressed)
            {
                rightHandTarget.localPosition = attackStartPos.localPosition;
                rightHandTarget.localRotation = attackStartPos.localRotation;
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

            // 4. Finish
            if (walkingScript != null) walkingScript.enableArmSwing = true;
            isAttacking = false;
        }


        //public void OnTeleportReset()
        //{
        //    StopAllCoroutines();
        //    isAttacking = false;
        //    if (walkingScript != null) walkingScript.enableArmSwing = true;
        //    if (currentWeaponCollider != null) currentWeaponCollider.enabled = false;
        //}
    }
}