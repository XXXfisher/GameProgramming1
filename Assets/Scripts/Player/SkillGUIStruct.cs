using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

namespace Player
{
    [Serializable]
    public struct SkillGUIStruct
    {
        public int length;
        public List<ScriptableObjectSkillRepresentation> SkillRepresentationList;
        public List<TMP_Text> SkillTextList;
        public List<TMP_Text> SkillLevelTextList;
        // public List<Button> SkillLevelButtonList;
    }
}