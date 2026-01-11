using Character;
using Character.NPC;
using Character.NPC.Enemy;
using UnityEngine;
using Character.Player.Data.Stats;

namespace Character.Player.Attack
{
    public class WeaponDamage : MonoBehaviour
    {
        //defina weapon damage as slash damage
        public enum DamageType { Generic, Slash, Magic, Pierce, Blunt }
        public DamageType damageType = DamageType.Slash;

        public float baseDamage = 20f;
        public string targetTag = "Enemy"; // Tag of the target to apply damage to

        public bool isPlayerWeapon;
        public bool showDebug = true;

        [Header("Audio")]
        public AudioClip hitSFX;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(targetTag))
            {
                var healthScript = other.GetComponent<HealthController>(); 

                if (healthScript != null)
                {
                    float totalDamage = baseDamage;

                    // If the weapon belongs to the player, factor in player stats
                    if (isPlayerWeapon && PlayerStatsHandler.instance != null)
                    {
                        totalDamage += PlayerStatsHandler.instance.damage;
                    }
                    healthScript.TakeDamage(totalDamage, (HealthController.DamageType)damageType);

                    if (hitSFX != null)
                    {
                        AudioSource.PlayClipAtPoint(hitSFX, transform.position);
                    }

                    if (showDebug) Debug.Log($"hit {other.name}, damage: {baseDamage} ");
                }
            }
        }
    }
}
