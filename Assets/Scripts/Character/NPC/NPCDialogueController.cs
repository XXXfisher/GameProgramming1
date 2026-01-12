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
                GameObject focusPosition = new GameObject("focus");
                
                focusPosition.transform.position = transform.position + new Vector3(0, transform.lossyScale.y * 2, 0);
                focusPosition.transform.rotation = transform.rotation;
                
                DialogueManager.instance.attemptInitiateDialogue(dialogueScript, focusPosition.transform);
                
            }
        }

    }
}
