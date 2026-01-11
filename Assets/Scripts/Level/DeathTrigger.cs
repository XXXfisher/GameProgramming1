using Character.NPC;
using UnityEngine;

public class DeathTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var health = other.GetComponent<HealthController>();
            if (health != null)
                health.TakeDamage(9999);
        }
    }
}
