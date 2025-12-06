using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthController : MonoBehaviour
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
        if (health <= 0)
        {
            health = 0;
            Die();
        }


        Debug.Log("Enemy took damage: " + damage + ", current health: " + health);
        SetHealth(health);
    }

    private void Die()
    {
        Debug.Log("Enemy died.");
        Destroy(gameObject);
    }

    private void SetHealth(float newHealth)
    {
        health = newHealth;
        healthText.text = "E_Health: " + health.ToString("0");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerWeapon"))
        {
            TakeDamage(20);
        }
    }
}
