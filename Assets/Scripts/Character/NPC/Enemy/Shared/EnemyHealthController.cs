using Character.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Character.NPC.Enemy
{
    public class EnemyHealthController : HealthController
    {
        public int getPollen = 100;
        [Header("audio")]
        public AudioClip deathSFX;

        public GameObject pollenPrefab;
        protected override void Die()
        {
            Instantiate(pollenPrefab, transform.position, Quaternion.identity);
            if (deathSFX != null)
            {
                AudioSource.PlayClipAtPoint(deathSFX, transform.position);
            }

            PlayerManager.instance.AddPollen(getPollen);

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