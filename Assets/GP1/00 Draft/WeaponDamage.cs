using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    public float baseDamage = 5f;
    public string targetTag; 

    //private float lastHitTime;
    //private float hitCooldown = 0.1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            HealthController targetHealth = other.GetComponent<HealthController>();

            if (targetHealth != null)
            {
                targetHealth.TakeDamage(baseDamage);
            }
        }

    }
}