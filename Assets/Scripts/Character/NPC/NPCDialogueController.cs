using System;
using UnityEngine;
using UnityEngine.AI;

namespace Character.NPC
{
    public class NPCDialogueController : MonoBehaviour
    {
        public ScriptableObjectDialogue dialogueScript;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("NPC Dialogue Controller detected player");
                DialogueManager.instance.attemptInitiateDialogue(dialogueScript);
            }
        }

    }
}
