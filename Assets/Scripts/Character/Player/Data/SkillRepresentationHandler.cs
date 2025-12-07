using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;

namespace Character.Player.Data
{

    public class SkillRepresentationHandler : MonoBehaviour
    {
        [SerializeField]
        private SkillGUIStruct skillGUIStruct;

        public static SkillRepresentationHandler instance;
        


        public List<ScriptableObjectSkillRepresentation> getSkills()
        {
            return skillGUIStruct.SkillRepresentationList;
        }
        
        
        

        public void PopulateSkillGUI(PlayerSkillsDataStruct playerSkillsDataStruct)
        {
            
            
            for (int i = 0; i < skillGUIStruct.length; i++)
            {
                int level = playerSkillsDataStruct.skills.Find(data =>
                    data.skill == skillGUIStruct.SkillRepresentationList[i].name).level; 
                skillGUIStruct.SkillTextList[i].text = skillGUIStruct.SkillRepresentationList[i].name;
                skillGUIStruct.SkillLevelTextList[i].text = $"{level}";
            }
        }

       

        public void Awake()
        {

            if (instance == null)
            {
                DontDestroyOnLoad(this);
                instance = this;
            }
            else
            {
                Debug.LogWarning($"Multiple SkillRepresentationSerializationCallback detected! {name}");
                Destroy(this);
                
            }
        }
        
        
    }
}