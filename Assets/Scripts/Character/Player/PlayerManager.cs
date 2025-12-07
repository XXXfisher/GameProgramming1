using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Character.Player.Data;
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
        private PlayerStatsData playerData;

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
                DontDestroyOnLoad(this);
                instance = this;
            }
            else
            {
                Debug.LogWarning("Multiple SkillRepresentationSerializationCallback detected!");
                Destroy(this);
            }
            
            
            if (File.Exists(path))
            {
               // JsonUtility.FromJsonOverwrite(File.ReadAllText(path), playerData);
               playerData = (PlayerStatsData) JsonUtility.FromJson(File.ReadAllText(path), typeof(PlayerStatsData));
            }
            else
            {
                Debug.Log("new playerdata dictionary made");
                playerData.skills = new List<PlayerStatsSkillData>();
            }

            if (SkillRepresentationHandler.instance == null)
            {
                Debug.LogError("Skill representation instance not made!");
            }
            foreach (var skill in 
                     SkillRepresentationHandler.instance.getSkills())
            {
                if (!playerData.skills.Exists(data => data.skill == skill.name))
                {
                    PlayerStatsSkillData newSkillData;
                    newSkillData.skill = skill.name;
                    newSkillData.level = 0;
                    playerData.skills.Add(newSkillData);
                }
            }

            
            UpdateGUI();
        }

        private int CalculateRequiredPollen(int level)
        {
            return BASE_POLLEN * (level+1);
        }
        
        
        
        public void HandleUpgradeButtonAttempt(string skill)
        {
            Debug.Log("Button click");
            int reqPollen = CalculateRequiredPollen(playerData.level);

            if (playerData.pollen >= reqPollen)
            {
                playerData.pollen -= reqPollen;
                PlayerStatsSkillData matchingSkill = playerData.skills.Find(data => data.skill == skill);
                int matchingSkillIndex = playerData.skills.FindIndex(data => data.skill == skill);
                matchingSkill.level++;
                playerData.skills[matchingSkillIndex] = matchingSkill;
                playerData.level++;
            }
            
            UpdateGUI();
        }

        private void UpdateGUI()
        {
            pollenText.text = $"pollen: {playerData.pollen}";
            SkillRepresentationHandler.instance.PopulateSkillGUI(playerData);

            currentLevelText.text = $"{playerData.level}";
            currentPollenText.text = $"Current Pollen: {playerData.pollen}";
            reqPollenText.text = $"Req. Pollen: {CalculateRequiredPollen(playerData.level)}";
            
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
            File.WriteAllText(path, JsonUtility.ToJson(playerData));
            
        }

        private void OnApplicationQuit()
        {
            SaveData();
        }
    }
}