using UnityEngine;

public class StaminaController : MonoBehaviour
{
    public float maxStamina = 100f;
    private float currentStamina;
    public float staminaRegenRate = 5f; 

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
    }
}
