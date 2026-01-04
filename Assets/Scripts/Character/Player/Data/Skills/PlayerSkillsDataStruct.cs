using System;
using System.Collections.Generic;
using UnityEngine;

namespace Character.Player.Data.Skills

{

    /**
     * A data structure representing what information about the player is persistent
     */
    [Serializable]
    public struct PlayerSkillsDataStruct
    {
        public List<PlayerSkillDataStruct> skills;
        public int pollen;
        public int level;
    }
    
}