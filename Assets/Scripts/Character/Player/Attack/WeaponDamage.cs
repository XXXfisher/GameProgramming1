using Character;
using Character.NPC;
using Character.NPC.Enemy;
using UnityEngine;

namespace Character.Player.Attack
{
    public class WeaponDamage : MonoBehaviour
    {

        public float baseDamage = 20f; 
        public string targetTag = "Enemy"; // Tag of the target to apply damage to


        public bool showDebug = true;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(targetTag))
            {
                var healthScript = other.GetComponent<HealthController>(); 

                if (healthScript != null)
                {
                    healthScript.TakeDamage(baseDamage); 
                    if (showDebug) Debug.Log($"hit {other.name}, damage: {baseDamage} ");
                }
            }
        }
    }
}
