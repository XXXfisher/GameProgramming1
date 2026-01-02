using Character.NPC;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Character.Player.Movement
{
    public class ProceduralBlock : MonoBehaviour
    {
        [Header("References")]
        public ProceduralWalking walkingScript;
        public Transform leftHandTarget;
        public Transform rightHandTarget;
        public IKDecisionController ikDecision;

        [Header("Settings")]
        public Transform rightBlockPos;
        public Transform leftBlockPos;

        private Coroutine blockRoutine;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame )
            {

                if(blockRoutine == null)
                   blockRoutine = StartCoroutine(BlockRoutine());
                if (ikDecision != null)
                {
                    ikDecision.SetRight(IKDecisionController.IKState.Block);
                    ikDecision.SetLeft(IKDecisionController.IKState.Block);
                }
            }

            if (Mouse.current != null && Mouse.current.rightButton.wasReleasedThisFrame)
            {
                if(blockRoutine != null)
                {
                    StopCoroutine(blockRoutine);
                    if (ikDecision != null)
                    {
                        ikDecision.SetRight(IKDecisionController.IKState.Swing);
                        ikDecision.SetLeft(IKDecisionController.IKState.Swing);
                    }
                        blockRoutine = null;
                }
            }
        }

        IEnumerator BlockRoutine()
        {

            while (Mouse.current.rightButton.isPressed)
            {
                rightHandTarget.localPosition = rightBlockPos.localPosition;
                rightHandTarget.localRotation = rightBlockPos.localRotation;

                leftHandTarget.localPosition = leftBlockPos.localPosition;
                leftHandTarget.localRotation = leftBlockPos.localRotation;


                yield return null; // Wait for next frame
            }



            blockRoutine = null;
        }
    }

}
