using System;
using System.Collections.Generic;
using UnityEngine;

namespace Character.Player.Data

{

    /**
     * A data structure representing what information about the player is persistent
     */
    [Serializable]
    public struct PlayerStatsData
    {
        public List<PlayerStatsSkillData> skills;
        public int pollen;
        public int level;
    }
    
}