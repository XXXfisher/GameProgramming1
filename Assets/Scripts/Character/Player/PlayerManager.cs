using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Character.Player.Data;
using Character.Player.Data.Skills;
using Character.Player.Data.Stats;
using TMPro;
using UnityEngine;

namespace Character.Player
{
    /**
     * Represents the in-game state of the player
     */
    public class PlayerManager : MonoBehaviour
    {
        private static string path;
        private PlayerSkillsDataStruct playerDataStruct;

        public static PlayerManager instance;

        public TMP_Text pollenText;
        
        public TMP_Text currentLevelText, currentPollenText, reqPollenText;

        private const int BASE_POLLEN = 100;

        
        private void Start()
        {
            path = Application.persistentDataPath + "/playerData.json";
            Debug.Log(path);
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Debug.LogWarning("Multiple PlayerManager detected!");
                Destroy(this);
            }
            
            
            if (File.Exists(path))
            {
               // JsonUtility.FromJsonOverwrite(File.ReadAllText(path), playerData);
               playerDataStruct = (PlayerSkillsDataStruct) JsonUtility.FromJson(File.ReadAllText(path), typeof(PlayerSkillsDataStruct));
            }
            else
            {
                Debug.Log("new playerdata dictionary made");
                playerDataStruct.skills = new List<PlayerSkillDataStruct>();
                playerDataStruct.level = 0;//default level
                playerDataStruct.pollen = 0;//default pollen
            }

            if (SkillRepresentationHandler.instance == null)
            {
                Debug.LogError("Skill representation instance not made!");
            }
            foreach (var skill in 
                     SkillRepresentationHandler.instance.getSkills())
            {
                if (!playerDataStruct.skills.Exists(data => data.skill == skill.name))
                {
                    PlayerSkillDataStruct newSkillDataStruct;
                    newSkillDataStruct.skill = skill.name;
                    newSkillDataStruct.level = 0;
                    playerDataStruct.skills.Add(newSkillDataStruct);
                }
            }

            playerDataStruct.pollen += BASE_POLLEN;
            UpdateGUI();
        }

        private int CalculateRequiredPollen(int level)
        {
            return BASE_POLLEN * (level+1);
        }
        
        
        
        public void HandleUpgradeButtonAttempt(string skill)
        {
            Debug.Log("Button click");
            int reqPollen = CalculateRequiredPollen(playerDataStruct.level);

            if (playerDataStruct.pollen >= reqPollen)
            {
                playerDataStruct.pollen -= reqPollen;
                PlayerSkillDataStruct matchingSkill = playerDataStruct.skills.Find(data => data.skill == skill);
                int matchingSkillIndex = playerDataStruct.skills.FindIndex(data => data.skill == skill);
                matchingSkill.level++;
                playerDataStruct.skills[matchingSkillIndex] = matchingSkill;
                playerDataStruct.level++;
                SaveData();
            }
            
            UpdateGUI();
        }

        private void UpdateGUI()
        {
            pollenText.text = $"pollen: {playerDataStruct.pollen}";
            SkillRepresentationHandler.instance.PopulateSkillGUI(playerDataStruct);

            currentLevelText.text = $"{playerDataStruct.level}";
            currentPollenText.text = $"Current Pollen: {playerDataStruct.pollen}";
            reqPollenText.text = $"Req. Pollen: {CalculateRequiredPollen(playerDataStruct.level)}";
            PlayerStatsHandler.instance.PopulateStatsGUI(SkillRepresentationHandler.instance.getSkills(), playerDataStruct.skills);
        }
        

        // public int GetStats(ScriptableObjectSkillRepresentation skill)
        // {
        //     foreach (var playerDataSkill in playerData.skills)
        //     {
        //         if (playerDataSkill.Key.name == (skill.name))
        //         {
        //             return playerDataSkill.Value;
        //         }
        //     }   
        //     Debug.LogError("Should have found a matching skill");
        //     return 0;
        // }

        private void SaveData()
        {
            File.WriteAllText(path, JsonUtility.ToJson(playerDataStruct));
            
        }

        private void OnApplicationQuit()
        {
            SaveData();
        }

        public void AddPollen(int amount)
        {
            playerDataStruct.pollen += amount;
            UpdateGUI();
            SaveData();
        }

    }
}