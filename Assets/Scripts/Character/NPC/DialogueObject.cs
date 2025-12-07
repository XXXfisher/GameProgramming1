using UnityEngine;

namespace Character.NPC
{
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SpawnManagerScriptableObject", order = 1)]
    public class DialogueObject : ScriptableObject
    {
        public string prefabName;

        class DialogueRepresentation
        {

        }


        enum DialogueType
        {
            SimpleDialogue,
            ItemDialogue,
            ObjectiveDialogue
        }
    }
}