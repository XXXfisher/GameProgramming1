using UnityEngine;
using UnityEngine.UI;

namespace Character.NPC
{
    public class StaminaController : MonoBehaviour
    {
        public float maxStamina = 100f;
        private float currentStamina;
        public float staminaRegenRate = 5f;
        public Image staminaBar;

        public float regenDelay = 1f;
        private float regenTimer = 0f;

        void Start()
        {
            currentStamina = maxStamina;
            UpdateUI();
        }

        void Update()
        {
            if(regenTimer > 0)
            {
                regenTimer -= Time.deltaTime;
            }
            else
            {
                RegenerateStamina();
            }

            //staminaBar.fillAmount = currentStamina / maxStamina;
        }

        void UpdateUI()
        {
            if (staminaBar != null)
                staminaBar.fillAmount = currentStamina / maxStamina;
        }

        void RegenerateStamina()
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }
            UpdateUI();
        }

        public bool ConsumeStamina(float amount)
        {
            if (currentStamina >= amount)
            {
                currentStamina -= amount;

                regenTimer = regenDelay;

                UpdateUI();
                return true;
            }

            return false;
        }
    }
}