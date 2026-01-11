using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Character.Player.Attack;
using Level;

namespace Character.NPC
{
    public class HealthController : MonoBehaviour
    {
        public bool isPlayer;
        public Image healthBar;
        protected float health = 100;
        public TextMeshPro damageText;
        private float damageTextTimer = 0;

        private RoomSpawnHandler currentRoom;
        
        public enum DamageType { Generic, Slash, Magic, Pierce, Blunt }

        [SerializeField]
        private float maxHealth = 100;

        

        private Invulnerability inv;

        public void setCurrentRoom(RoomSpawnHandler room)
        {
            this.currentRoom = room;
        }

        private void Awake()
        {
            if (inv == null) inv = GetComponent<Invulnerability>();
        }
        private void Start()
        {
            Init();

        }

        private void Update()
        {
            if (damageTextTimer > 0 && damageText != null)
            {
                damageTextTimer -= Time.deltaTime;

                if (damageTextTimer <= 0)
                {
                    damageText.gameObject.SetActive(false);
                }
            }
        }

        private void Init()
        {
            SetHealth(maxHealth);
        }

        public void TakeDamage(float damage, DamageType type = DamageType.Generic)
        {
            if (inv != null && !inv.canBeHurt) return;// invulnerability active

            // calculate final damage after defenses
            float finalDamage = damage;

            // apply player defenses via PlayerStatsHandler
            if (isPlayer && Character.Player.Data.Stats.PlayerStatsHandler.instance != null)
            {
                var stats = Character.Player.Data.Stats.PlayerStatsHandler.instance;

                switch (type)
                {
                    case DamageType.Slash:
                        finalDamage -= stats.slashDef;
                        break;
                    case DamageType.Magic:
                        finalDamage -= stats.magicDef;
                        break;
                    case DamageType.Pierce:
                        finalDamage -= stats.pierceDef;
                        break;
                    case DamageType.Blunt:
                        finalDamage -= stats.bluntDef;
                        break;
                    case DamageType.Generic:
                    default:
                        finalDamage -= stats.slashDef * 0.25f;
                        break;

                }
            }

            finalDamage = Mathf.Max(finalDamage, 0);

            health -= finalDamage;

            if (health < 0) health = 0;
            SetHealth(health);

            if (damageText != null)
            {
                damageText.text = "-" + Mathf.RoundToInt(finalDamage);
                damageText.gameObject.SetActive(true);
                damageTextTimer = 0.3f;
            }

            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }

        protected virtual void Die()
        {
            if (isPlayer)
            {
                currentRoom.respawn(gameObject);

                Init();
            }
        }
        
        

        private void SetHealth(float newHealth)
        {
            health = newHealth;
            healthBar.fillAmount = health / maxHealth;
        }
    }
}