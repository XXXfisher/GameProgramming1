using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Character.NPC.Enemy
{
    public class EnemyHealthController : HealthController
    {
        protected override void Die()
        {
            Destroy(gameObject);
        }
        
        //private void OnTriggerEnter(Collider other)
        //{
        //    if (other.CompareTag("PlayerWeapon"))

        //    {
        //        TakeDamage(20);
        //    }
        //}
    }
}