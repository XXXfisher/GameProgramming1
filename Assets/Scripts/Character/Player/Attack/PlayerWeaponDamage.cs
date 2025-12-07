using Character;
using Character.NPC.Enemy;
using UnityEngine;

namespace Character.Player.Attack
{
    public class PlayerWeaponDamage : MonoBehaviour
    {
        public float baseDamage = 5f;
        public string targetTag = "Enemy";

        private float lastHitTime;
        private float hitCooldown = 0.1f;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(targetTag)) return;

            if (Time.time - lastHitTime < hitCooldown) return;

            var hc = other.GetComponentInParent<EnemyHealthController>();

            if (hc != null)
            {
                hc.TakeDamage(baseDamage);
                lastHitTime = Time.time;
                Debug.Log($"hit {other.name}，damage {baseDamage}");
            }
        }
    }
}