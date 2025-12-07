using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    public TextMeshProUGUI staminaText;
    public float maxStamina = 100f;
    private float currentStamina;

    public float staminaRegenRate = 5f; // stamina recover / sec

    void Start()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        RegenerateStamina();
    }

    void RegenerateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);
        }
        staminaText.text = "Stamina: " + currentStamina.ToString("0");
    }
}
