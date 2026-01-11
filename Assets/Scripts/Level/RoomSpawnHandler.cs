using System;
using Character.NPC;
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
                
                other.gameObject.GetComponent<HealthController>().setCurrentRoom(this);
                canSpawn = false;
                
            }
        }

        public void respawn(GameObject player)
        {
            player.SetActive(false);
            player.transform.SetPositionAndRotation(transform.position + roomSpawnData.playerSpawn,
                player.transform.rotation); 

            player.SetActive(true);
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