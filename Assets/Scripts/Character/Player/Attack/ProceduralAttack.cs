using Character.NPC;
using Character.Player.Movement;
using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

namespace Character.Player.Attack
{
    public class ProceduralAttack : MonoBehaviour
    {
        [Header("References")]
        public ProceduralWalking walkingScript;
        public Transform rightHandTarget;
        public StaminaController staminaController;
        public IKDecisionController ikDecision;

        [Header("Weapon System (Socket)")]
        public WeaponSystem weaponSystem;
        //public Transform weaponSocket;      
        //public GameObject weaponPrefab;  
        //private Collider currentWeaponCollider; 

        [Header("Attack Hand Settings")]
        public Transform attackStartPos;
        public Transform attackEndPos;
        public float attackDuration = 0.3f;
        public float windUpTime = 0.1f;
        public float attackStaminaCost = 20f;
        public float recoverTime = 0.25f;

        [Header("audio")]
        public AudioClip slashSFX;

        public MultiAimConstraint spineAim;
        public MultiPositionConstraint spinePos;

        public AnimationCurve attackCurve;

        private bool isAttacking = false;

        void Start()
        {
            if (staminaController == null)
            {
                staminaController = GetComponent<StaminaController>();
            }

            //if (weaponPrefab != null && weaponSocket != null)
            //{
            //    GameObject spawnedWeapon = Instantiate(weaponPrefab, weaponSocket);

            //    spawnedWeapon.transform.localPosition = Vector3.zero;
            //    spawnedWeapon.transform.localRotation = Quaternion.identity;

            //    currentWeaponCollider = spawnedWeapon.GetComponent<Collider>(); // Try to get collider from the root and enable when attacking

            //    if (currentWeaponCollider == null)
            //    {
            //        currentWeaponCollider = spawnedWeapon.GetComponentInChildren<Collider>();
            //    }

            //    if (currentWeaponCollider != null)
            //        currentWeaponCollider.enabled = false;
            //}
        }

        void Update()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !isAttacking)
            {
                // Check stamina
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

            if (Keyboard.current.tabKey.wasPressedThisFrame) { weaponSystem.NextWeapon(); }
        }

        /*
         *  logic for charge and slash attack
         *  5 steps: WindUp -> Charge(Hold) -> Slash -> Recover
         */
        IEnumerator ChargeAndSlash()
        {
            isAttacking = true;
            if (ikDecision != null)
            {
                ikDecision.SetRight(IKDecisionController.IKState.Attack);
                ikDecision.SetLeft(IKDecisionController.IKState.Attack);
            }

                if (walkingScript != null) walkingScript.enableArmSwing = false;

            Vector3 initialPos = rightHandTarget.localPosition;// Save initial position and rotation for recovery
            Quaternion initialRot = rightHandTarget.localRotation;

            // 1. Wind Up 
            float timer = 0f;
            while (timer < windUpTime)
            {
                timer += Time.deltaTime;
                float t = timer / windUpTime;

                rightHandTarget.localPosition = Vector3.Lerp(initialPos, attackStartPos.localPosition, t);//use Lerp for position and Slerp for rotation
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
            while (Mouse.current.leftButton.isPressed)
            {
                rightHandTarget.localPosition = attackStartPos.localPosition;
                rightHandTarget.localRotation = attackStartPos.localRotation;
                
                float shakeIntensity = 0.01f;
                float shakeSpeed = 20f;
                float x = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f;// Perlin noise for smooth random shake
                float y = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f;
                rightHandTarget.localPosition += new Vector3(x, y, 0f) * shakeIntensity;

                yield return null;
            }


            // 3. Slash 
            if (weaponSystem.CurrentWeaponCollider != null) weaponSystem.CurrentWeaponCollider.enabled = true;// Enable weapon collider during attack

            timer = 0f;
            while (timer < attackDuration)
            {
                timer += Time.deltaTime;
                float t = timer / attackDuration;
                float curveT = (attackCurve != null && attackCurve.length > 0) ? attackCurve.Evaluate(t) : t;

                rightHandTarget.localPosition = Vector3.Lerp(attackStartPos.localPosition, attackEndPos.localPosition, curveT);//use Lerp and animation curve for smooth slash
                rightHandTarget.localRotation = Quaternion.Slerp(attackStartPos.localRotation, attackEndPos.localRotation, curveT);
                yield return null;
            }

            if (weaponSystem.CurrentWeaponCollider != null) weaponSystem.CurrentWeaponCollider.enabled = false;

            if (slashSFX != null)
            {
                AudioManager.Instance.PlaySFX(slashSFX);
            }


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
                ikDecision.SetRight(IKDecisionController.IKState.Swing);
                ikDecision.SetLeft(IKDecisionController.IKState.Swing);// Reset IK state to swing
            }
                isAttacking = false;
        }
    }
}