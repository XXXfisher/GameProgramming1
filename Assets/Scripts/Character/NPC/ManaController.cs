using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Character.NPC
{
    public class ManaController : MonoBehaviour
    {
        public float maxMana = 100;
        public float currentMana = 100;
        public float manaRegenRate = 5f;
        public Image manaBar;

        public float regenDelay = 1f;
        private float regenTimer = 0f;

        private void Start()
        {
            currentMana = maxMana;
            UpdateUI();

        }
        private void Update()
        {
            if (regenTimer > 0)
            {
                regenTimer -= Time.deltaTime;
            }
            else
            {
                RegenerateMana();
            }
        }

        void UpdateUI()
        {
            if (manaBar != null)
                manaBar.fillAmount = currentMana / maxMana;
        }

        void RegenerateMana()
        {
            if (currentMana < maxMana)
            {
                currentMana += manaRegenRate * Time.deltaTime;
                currentMana = Mathf.Min(currentMana, maxMana);
            }
            UpdateUI();
        }

        public bool ConsumeMana(float amount)
        {
            if (currentMana >= amount)
            {
                currentMana -= amount;

                regenTimer = regenDelay;

                UpdateUI();
                return true;
            }

            return false;
        }
    }
}