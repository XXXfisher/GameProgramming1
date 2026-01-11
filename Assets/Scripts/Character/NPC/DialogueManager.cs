using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Character.Player.Data;
using Character.Player.Data.Skills;
using Character.Player.Data.Stats;
using Cinemachine;
using TMPro;
using UnityEngine;

namespace Character.NPC
{
    /**
     * Represents the progress of Dialogue Scripts
     */
    public class DialogueManager : MonoBehaviour
    {
        private static string path;

        private AllDialogueProgressStruct allDialogueProgress;

        public static DialogueManager instance;

        public TMP_Text dialogueText;
        public GameObject dialogueMenu;

        public AudioClip audioClip;
        public AudioSource audioSource;

        public CinemachineVirtualCamera cinemachineVirtualCamera;
        private void Awake()
        {
            path = Application.persistentDataPath + "/allDialogueProgressData.json";
            Debug.Log($"Dialogue progress stored at {path}");
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Debug.LogWarning("Multiple DialogueManager detected!");
                Destroy(this);
            }


            if (File.Exists(path))
            {
                // JsonUtility.FromJsonOverwrite(File.ReadAllText(path), playerData);
                allDialogueProgress =
                    (AllDialogueProgressStruct)JsonUtility.FromJson(File.ReadAllText(path),
                        typeof(AllDialogueProgressStruct));
            }
            else
            {
                Debug.Log("new dialogue progress list made");
                allDialogueProgress.allDialogueProgressList = new List<DialogueProgressStruct>();
            }
        }

        public void attemptInitiateDialogue(ScriptableObjectDialogue dialogueScript, Transform NPCTransform)
        {

            bool isOldDialogue = false;
            foreach (var dialogueProgressStruct in allDialogueProgress.allDialogueProgressList)
            {
                if (dialogueProgressStruct.dialogueName == dialogueScript.dialogueName)
                {
                    isOldDialogue = true;
                }
        }            

            
            if (isOldDialogue)
            {
                DialogueProgressStruct dialogueProgress =
                    allDialogueProgress.allDialogueProgressList.Find(dialogueProgress =>
                        dialogueProgress.dialogueName == dialogueScript.dialogueName);

                if (dialogueProgress.dialogueIndex < dialogueScript.dialogue.Count)
                {
                    Debug.Log("Dialogue Exists, commencing");
                    List<string> remainingDialogue =
                        dialogueScript.dialogue.GetRange(dialogueProgress.dialogueIndex, 
                            dialogueScript.dialogue.Count - dialogueProgress.dialogueIndex);

                    StartCoroutine(DoDialogue(remainingDialogue, NPCTransform));
                }
            }
            else
            {
                Debug.Log("Dialogue starting for the first time, commencing");

                DialogueProgressStruct dialogueProgress;
                StartCoroutine(DoDialogue(dialogueScript.dialogue, NPCTransform));
                dialogueProgress.dialogueIndex = dialogueScript.dialogue.Count;
                dialogueProgress.dialogueName = dialogueScript.dialogueName;
                allDialogueProgress.allDialogueProgressList.Add(dialogueProgress);
                SaveData();

            }
        }

        private IEnumerator DoDialogue(List<string> dialogue, Transform NPCTransform)
        {
            dialogueMenu.SetActive(true);
            Time.timeScale = 0;

            cinemachineVirtualCamera.m_LookAt = NPCTransform;
            foreach (string dialogueLine in dialogue)
            {
                dialogueText.text = dialogueLine;
                audioSource.clip = audioClip;
                audioSource.Play();
                yield return new WaitForSecondsRealtime(2f);

            }
            audioSource.Stop();
            dialogueMenu.SetActive(false);
            cinemachineVirtualCamera.m_LookAt = null;
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Destroy(NPCTransform.gameObject);

        }

    private void SaveData()
        {
            File.WriteAllText(path, JsonUtility.ToJson(allDialogueProgress));
            
        }

        private void OnApplicationQuit()
        {
            SaveData();
        }
    }
}