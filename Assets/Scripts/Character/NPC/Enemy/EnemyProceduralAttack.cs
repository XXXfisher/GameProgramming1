using System.Collections;
using Character.Player.Movement;
using UnityEngine;

namespace Character.Player.Attack
{
    public class EnemyProceduralAttack : MonoBehaviour
    {
        [Header("References")]
        public ProceduralWalking walkingScript;
        public Transform rightHandTarget;

        [Header("Weapon System (Socket)")]
        public Transform weaponSocket;      
        public GameObject weaponPrefab;     
        private Collider currentWeaponCollider;

        [Header("Attack Settings")]
        public Transform attackStartPos;
        public Transform attackEndPos;
        public float attackDuration = 0.5f; 
        public float windUpTime = 0.3f;

        public AnimationCurve attackCurve;

        private bool isAttacking = false;

        void Start()
        {
          
            if (rightHandTarget != null && rightHandTarget.root != transform.root)
            {
                Debug.LogError($"{name} used wrong hand ref...");
              
            }

            // initiate weapon
            if (weaponPrefab != null && weaponSocket != null)
            {
                GameObject spawnedWeapon = Instantiate(weaponPrefab, weaponSocket);
                spawnedWeapon.transform.localPosition = Vector3.zero;
                spawnedWeapon.transform.localRotation = Quaternion.identity;
                currentWeaponCollider = spawnedWeapon.GetComponent<Collider>();
                if (currentWeaponCollider != null) currentWeaponCollider.enabled = false;
            }
        }

        public void TriggerAttack()
        {
            if (!isAttacking)
            {
                StartCoroutine(EnemySlashRoutine());
            }
        }

        IEnumerator EnemySlashRoutine()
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


            // 2. Slash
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

            // 3. Finish
            if (walkingScript != null) walkingScript.enableArmSwing = true;
            isAttacking = false;
        }
    }
}