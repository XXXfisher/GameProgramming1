using System;
using UnityEngine;

namespace Character.NPC
{
    [Serializable]
    public struct TransformScriptableDialogueStruct
    {
        public Transform target;
        public ScriptableObjectDialogue dialogueScript;
    }
}