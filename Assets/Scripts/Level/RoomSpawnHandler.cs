using System;
using UnityEngine;

namespace Level
{

    public class RoomSpawnHandler : MonoBehaviour
    {
        public ScriptableObjectRoomSpawns roomSpawnData;
        private bool canSpawn = true;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player") && canSpawn)
            {
                spawnCharacters();
                canSpawn = false;
            }
        }
        
        // private void OnTriggerExit(Collider other)
        // {
        //     if (other.gameObject.CompareTag("Player") && !canSpawn)
        //     {
        //         canSpawn = true;
        //     }
        // }

        private void spawnCharacters()
        {
            foreach (var characterPrefabSpawnStruct in roomSpawnData.characters)
            {
                Instantiate(characterPrefabSpawnStruct.prefab, transform.position + characterPrefabSpawnStruct.position, Quaternion.identity);
            }

            GameObject.FindGameObjectWithTag("Player").transform.position = transform.position + roomSpawnData.playerSpawn;
            
        }
    }
}