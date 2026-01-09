using Character.NPC;
using NUnit;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Character.Player.Attack;

namespace Character.Player.Movement
{
    public class ProceduralRoll : MonoBehaviour
    {
        [Header("Roll Settings")]
        public float rollDistance = 5f;
        public float rollDuration = 0.5f;
        public float invulnerableDuration = 0.3f;
        public float rollSpeed = 20f;
        public float rollDrag = 2f;
        public float rollForece = 10f;
        public AnimationCurve rollCurve;
        public float rollStaminaCost = 20f;

        public bool isRolling = false;
        public bool canBeHurt = true;

        [Header("References")]
        public CharacterController controller;
        public Transform rollPivot;
        private Invulnerability inv;
        public StaminaController staminaController;


        [Header("Body Parts")]
        public Transform spine;
        public Transform leftArm;
        public Transform rightArm;
        public Transform leftLeg;
        public Transform rightLeg;

        [Header("Audio")]
        public AudioClip rollSFX;


        void Awake()
        {
            controller = GetComponent<CharacterController>();

            inv = GetComponent<Invulnerability>();

            staminaController = GetComponent<StaminaController>();
        }


        void Update()
        {
            if (isRolling) return;

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {

                if (staminaController != null)
                {
                    if (staminaController.ConsumeStamina(rollStaminaCost))
                        StartCoroutine(Roll());
                }
                else
                {
                    Debug.Log("stamina not enough！");
                }
            }

        }

        /*
         * perform a roll in the input direction:
         * - applies i-frames
         * - computes roll direction
         * - moves character over time according to roll curve
         * - rotates roll pivot 360° using linear interpolation
         */
        IEnumerator Roll()
        {
            // mark as rolling & activate i-frames
            isRolling = true;
            inv.ActivateIFrames(invulnerableDuration);

            if (rollSFX != null)
            {
                AudioSource.PlayClipAtPoint(rollSFX, transform.position);
            }

            // determine roll direction based on input
            Vector3 rollDir = GetInputDirection();
            transform.rotation = Quaternion.LookRotation(rollDir);

            float timer = 0f;

            while (timer < rollDuration)
            {
                // normalized time t
                float t = timer / rollDuration;
                float speed = rollCurve.Evaluate(t) * rollSpeed;

                // move character formula: distance = direction * speed * time
                controller.Move(rollDir * speed * Time.deltaTime);

                // rotate 360° over the duration of the roll using linear interpolation
                float rollAngle = Mathf.Lerp(0f, 360f, t);
                rollPivot.localRotation = Quaternion.Euler(rollAngle, 0f, 0f);

                // increment timer
                timer += Time.deltaTime;
                yield return null;
            }

            

            // reset roll pivot rotation and exit roll state
            rollPivot.localRotation = Quaternion.identity;
            isRolling = false;
        }


        /*
         * compute player direction based on WASD input
         * projected onto camera plane
         */

        private Vector3 GetInputDirection()
        {
            // get normalized move input vector
            Vector2 moveInput = Vector2.zero;

            if (Keyboard.current != null)
            {
                // x = horizontal input (-1 = A/ 1 = D)
                float x = Keyboard.current.dKey.isPressed ? 1f : Keyboard.current.aKey.isPressed ? -1f : 0f;
                // y = vertical input (-1 = W/ 1 = S)
                float y = Keyboard.current.wKey.isPressed ? 1f : Keyboard.current.sKey.isPressed ? -1f : 0f;
                moveInput = new Vector2(x, y).normalized;
            }

            // if no direction input, roll forward
            if (moveInput.sqrMagnitude < 0.1f)
                return transform.forward;

            // project input onto camera plane
            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;

            // flatten vectors to horizontal plane
            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            // Final Direction: dir = forward * inputY + right * inputX
            return (forward * moveInput.y + right * moveInput.x).normalized;

        }

    }
}
