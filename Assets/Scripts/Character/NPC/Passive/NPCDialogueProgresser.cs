using System;
using UnityEngine;
using UnityEngine.AI;

namespace Character.NPC
{
    public class NPCDialogueProgresser : MonoBehaviour
    {
        public TransformScriptableDialogueStruct[] dialogueTransformArray;

        public float distance = 1f;
        public NPCDialogueController dialogueController;
        private void Update()
        {
            foreach (var transformScriptableDialogueStruct in dialogueTransformArray)
            {
                if ((transform.position - transformScriptableDialogueStruct.target.position).magnitude < distance)
                {
                    dialogueController.dialogueScript = transformScriptableDialogueStruct.dialogueScript;
                }
            }
        }

    }
}