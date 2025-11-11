using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HealthController : MonoBehaviour
{
    public TextMeshProUGUI healthText;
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
        healthText.text = "Health: " + health.ToString("0");
    }
}
