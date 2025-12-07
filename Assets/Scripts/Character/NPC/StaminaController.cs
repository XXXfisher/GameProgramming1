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

        void Start()
        {
            currentStamina = maxStamina;
        }

        void Update()
        {
            RegenerateStamina();
            staminaBar.fillAmount = currentStamina / maxStamina;
        }

        void RegenerateStamina()
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(currentStamina, maxStamina);
            }
        }
    }
}