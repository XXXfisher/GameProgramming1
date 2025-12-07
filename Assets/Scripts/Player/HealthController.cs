using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class HealthController : MonoBehaviour
    {
        public Image healthBar;
        private float health = 100;
        public float maxHealth = 100;

        private void Start()
        {
            Init();

        }

        public void Init()
        {
            SetHealth(maxHealth);
        }

        public void TakeDamage(float damage)
        {
            health -= damage;
            if (health < 0) health = 0;
            SetHealth(health);
        }

        private void SetHealth(float newHealth)
        {
            health = newHealth;
            healthBar.fillAmount = health / maxHealth;
        }
    }
}