using System.Collections.Generic;
using UnityEngine;

namespace Character.NPC
{
    [CreateAssetMenu(fileName = "Dialogue", menuName = "ScriptableObjectDialogue", order = 1)]
    public class ScriptableObjectDialogue : ScriptableObject
    {
        public string dialogueName;
        public List<string> dialogue;
    }
}