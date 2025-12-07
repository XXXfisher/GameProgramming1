using UnityEngine;

namespace Character.Player.Data.Skills
{
    /**
     * Represents a skill, its effect on stats and visual representation
     * Vigor, Fortitude, Might, Agility, Witchcraft, Willpower, Faith, Luck
     */
    
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ScriptableObjectSkillRepresentation", order = 1)]
    public class ScriptableObjectSkillRepresentation : ScriptableObject
    {
        public string name;
        public float healthMultiple, staminaMultiple, manaMultiple, damage, magicDef, slashDef, pierceDef, bluntDef;
    }
}