using System.Collections.Generic;
using Character.Player.Data.Skills;
using TMPro;
using UnityEngine;

namespace Character.Player.Data.Stats
{
    public class PlayerStatsHandler : MonoBehaviour
    {
        public float health, stamina, mana, magicDef, slashDef, pierceDef, bluntDef, damage;
        public TMP_Text healthText, staminaText, manaText, magicDefText, slashDefText, pierceDefText, bluntDefText, damageText;

        public static PlayerStatsHandler instance;

        public void Awake()
        {

            if (instance == null)
            {
                DontDestroyOnLoad(this);
                instance = this;
            }
            else
            {
                Debug.LogWarning($"Multiple PlayerStatsHandler detected! {name}");
                Destroy(this);
                
            }
        }

        public void PopulateStatsGUI(List<ScriptableObjectSkillRepresentation> skillRepresentations, 
            List<PlayerSkillDataStruct> playerSkillData)
        {
            health = 0;
            stamina = 0;
            mana = 0;
            magicDef = 0;
            slashDef = 0;
            pierceDef = 0;
            bluntDef = 0;
            damage = 0;
            foreach (var playerSkillDataStruct in playerSkillData)
            {
                ScriptableObjectSkillRepresentation skillRepresentation =
                    skillRepresentations.Find(representation => representation.name == playerSkillDataStruct.skill);

                health += playerSkillDataStruct.level * skillRepresentation.healthMultiple;
                stamina += playerSkillDataStruct.level * skillRepresentation.staminaMultiple;
                mana += playerSkillDataStruct.level * skillRepresentation.manaMultiple;
                magicDef += playerSkillDataStruct.level * skillRepresentation.magicDef;
                slashDef += playerSkillDataStruct.level * skillRepresentation.slashDef;
                pierceDef += playerSkillDataStruct.level * skillRepresentation.pierceDef;
                bluntDef += playerSkillDataStruct.level * skillRepresentation.bluntDef;
                damage += playerSkillDataStruct.level * skillRepresentation.damage;
            }

            healthText.text = $"health: {health}";
            staminaText.text = $"stamina: {stamina}";
            manaText.text = $"mana: {mana}";
            magicDefText.text = $"magicDef: {magicDef}";
            slashDefText.text = $"slashDef: {slashDef}";
            pierceDefText.text = $"pierceDef: {pierceDef}";
            bluntDefText.text = $"bluntDef: {bluntDef}";
            damageText.text = $"damage: {damage}";
        }
    }
}