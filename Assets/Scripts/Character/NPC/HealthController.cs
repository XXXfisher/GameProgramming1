using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Character.Player.Attack;

namespace Character.NPC
{
    public class HealthController : MonoBehaviour
    {
        public Image healthBar;
        protected float health = 100;
        
        [SerializeField]
        private float maxHealth = 100;

        private Invulnerability inv;

        private void Awake()
        {
            if (inv == null) inv = GetComponent<Invulnerability>();
        }
        private void Start()
        {
            Init();

        }

        private void Init()
        {
            SetHealth(maxHealth);
        }

        public void TakeDamage(float damage)
        {
            if (inv != null && !inv.canBeHurt) return;// invulnerability active

            health -= damage;
            if (health < 0) health = 0;
            SetHealth(health);
            
            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }

        protected virtual void Die()
        {
            
        }
        
        

        private void SetHealth(float newHealth)
        {
            health = newHealth;
            healthBar.fillAmount = health / maxHealth;
        }
    }
}