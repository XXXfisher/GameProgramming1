using System.Collections;
using System.Runtime.CompilerServices;
using Cinemachine.Utility;
using UnityEngine;
using UnityEngine.AI;


namespace Character.Player.Movement
{
    public class ProceduralWalking : MonoBehaviour
    {
        // Foot IK
        public Transform leftFootTarget;
        public Transform rightFootTarget;

        public float stepLength = 0.5f; // Step parameters
        public float stepHeight = 0.3f;
        public float stepSpeed = 8.0f;
        public float stepOvershoot = 0.3f;

        private Vector3 leftFootPos;
        private Vector3 rightFootPos;

        public LayerMask groundLayer;

        private Vector3 lastBodyPos;
        private Vector3 bodyVelocity;
        private bool isLeftFootStepping = false;
        private bool isRightFootStepping = false;

        private NavMeshAgent navAgent;

        // Arm IK
        public Transform leftHandSwingTarget;
        public Transform rightHandSwingTarget;

        public Transform leftPosBack;
        public Transform leftPosFront;

        public Transform rightPosFront;
        public Transform rightPosBack;

        public AnimationCurve swingCurve;

        // Enable or disable arm swinging
        public bool enableArmSwing = true;

        [Header("Audio")]
        public AudioClip LstepSound;
        public AudioClip RstepSound;

        void Start()
        {
            // Initialize foot positions both for player and enemy AI
            leftFootPos = GetGroundPos(leftFootTarget.position);
            rightFootPos = GetGroundPos(rightFootTarget.position);

            lastBodyPos = transform.position;

            leftFootTarget.position = leftFootPos;
            rightFootTarget.position = rightFootPos;

            // Get NavMeshAgent for enemy AI
            navAgent = GetComponent<NavMeshAgent>();
        }

        /*
         * update foot positions based on bodyvelocity
         * 
         */
        void Update()
        {
            // formula: v = (p2 - p1) / dt
            bodyVelocity = (transform.position - lastBodyPos) / Time.deltaTime;

            lastBodyPos = transform.position;

            Vector3 leftIdealPos = GetGroundPos(transform.position + (-transform.right * 0.1f) + (bodyVelocity * 0.1f));
            Vector3 rightIdealPos = GetGroundPos(transform.position + (transform.right * 0.1f) + (bodyVelocity * 0.1f));

            if (leftIdealPos.IsNaN() || rightIdealPos.IsNaN())
            {
               // Debug.Log("Not on ground");
                return;
            }

            // Adjust step speed based on NavMeshAgent velocity for enemy AI
            if (navAgent != null && navAgent.velocity.magnitude > 0.1f)
            {
                stepSpeed = bodyVelocity.magnitude / stepLength * 2.0f;
            }

            ///
            /// in case both foot are on the ground/in the air!!!
            /// 
            if (!isLeftFootStepping && !isRightFootStepping && Vector3.Distance(leftIdealPos, leftFootPos) > stepLength)
            {
                isLeftFootStepping = true;
                leftFootPos = leftIdealPos + (bodyVelocity.normalized * stepOvershoot);
                StartCoroutine(MoveFoot(leftFootPos, true));
            }
            else if (!isRightFootStepping && !isLeftFootStepping &&
                     Vector3.Distance(rightIdealPos, rightFootPos) > stepLength)
            {
                isRightFootStepping = true;
                rightFootPos = rightIdealPos + (bodyVelocity.normalized * stepOvershoot);
                StartCoroutine(MoveFoot(rightFootPos, false));
            }
        }

        /*
         * 
         * raycast down to find ground position
         */
        Vector3 GetGroundPos(Vector3 origin)
        {
            RaycastHit hit;
            if (Physics.Raycast(origin + Vector3.up * 0.5f, Vector3.down, out hit, 10.0f, groundLayer))
            {
                return hit.point;
            }

            return origin;


        }

        /*
         * move foot to target position over time
         * applies sinusoidal vertical offset for stepping arc
         * synchronizes arm swing
         */
        IEnumerator MoveFoot(Vector3 targetPos, bool isLeftFoot)
        {
            if (isLeftFoot) isLeftFootStepping = true;
            else isRightFootStepping = true;

            Vector3 startPos = isLeftFoot ? leftFootTarget.position : rightFootTarget.position;
            float t = 0f;

            while (t < 1)

            {
                t += Time.deltaTime * stepSpeed;
                float fraction = Mathf.Clamp01(t);

                // foot position interpolation with vertical arc
                Vector3 currentPos = Vector3.Lerp(startPos, targetPos, fraction);
                currentPos.y += Mathf.Sin(fraction * Mathf.PI) * stepHeight;

                if (isLeftFoot)
                    leftFootTarget.position = currentPos;
                else
                    rightFootTarget.position = currentPos;

                /*
                 * Arm Logic here to sync with foot movement!!!
                 */

                if (enableArmSwing)
                {
                    //hands swing
                    float armT = t;
                    if (swingCurve != null)
                    {
                        armT = swingCurve.Evaluate(t);
                    }

                    if (isLeftFoot)
                    {
                        MoveArm(rightHandSwingTarget, rightPosBack, rightPosFront, armT);
                        MoveArm(leftHandSwingTarget, leftPosFront, leftPosBack, armT);
                    }
                    else
                    {
                        MoveArm(leftHandSwingTarget, leftPosBack, leftPosFront, armT);
                        MoveArm(rightHandSwingTarget, rightPosFront, rightPosBack, armT);
                    }
                }

                yield return null;
            }

            // finalize foot position
            if (isLeftFoot)
            {
                leftFootTarget.position = targetPos;
                isLeftFootStepping = false;
            }

            else
            {
                rightFootTarget.position = targetPos;
                isRightFootStepping = false;
            }

            PlayFootstepSound(isLeftFoot);

        }

        /*
         * move arm IK target between two positions based on t (0 to 1)
         */
        void MoveArm(Transform handIKTarget, Transform posA, Transform posB, float t)
        {
            if (handIKTarget != null && posA != null && posB != null)
            {
                handIKTarget.position = Vector3.Lerp(posA.position, posB.position, t);
                handIKTarget.rotation = Quaternion.Slerp(posA.rotation, posB.rotation, t);
            }
        }

        void PlayFootstepSound(bool isLeftFoot)
        {
            AudioClip clip = isLeftFoot ? LstepSound : RstepSound;
            if (clip == null) return;

            AudioManager.Instance.PlaySFX(clip);
        }

    }
}