using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthController : MonoBehaviour
{
    public TextMeshPro healthText;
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
        healthText.text = "Health: " + health.ToString("0");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerWeapon"))

        {
            TakeDamage(20);
        }
    }
}