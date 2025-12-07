using System;
using System.Collections.Generic;
using Player;
using UnityEngine;

namespace Player
{

    /**
     * A data structure representing what information about the player is persistent
     */
    [Serializable]
    public struct PlayerStatsData
    {
        public List<PlayerStatsSkillData> skills;
        public int pollen;
    }
    
}