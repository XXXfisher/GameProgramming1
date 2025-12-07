using System;
using UnityEngine;

namespace Level
{

    [Serializable]
    public struct CharacterPrefabSpawnStruct
    {
        public Vector3 position;
        public GameObject prefab;
    }
}