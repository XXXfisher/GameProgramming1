using System.Collections.Generic;
using UnityEngine;

namespace Level
{
    [CreateAssetMenu]
    public class ScriptableObjectRoomSpawns: ScriptableObject
    {
        public List<CharacterPrefabSpawnStruct> characters;
        public Vector3 playerSpawn;
    }
}