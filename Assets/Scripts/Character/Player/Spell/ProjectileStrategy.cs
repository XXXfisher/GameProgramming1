using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Projectile")]
public class ProjectileStrategy : SpellAbility
{
    public float speed = 5f;
    public float upwardForce = 0.01f;
    public float damage = 20f;
    public float freezeDuration = 3f;
    public GameObject hitEffect;
    public int projectileCount = 1;  
    public float spreadAngle = 15f;


    protected override void OnCast(Transform owner, Transform castPoint, Vector3 aimDirection)
    {
        string targetTag = owner.CompareTag("Player") ? "Enemy" : "Player";

        for (int i = 0; i < projectileCount; i++)
        {
            float angleOffset = 0f;

            if (projectileCount > 1)
            {
                angleOffset = Mathf.Lerp(
                    -spreadAngle,
                    spreadAngle,
                    i / (float)(projectileCount - 1)
                );
            }

            Vector3 direction =
                Quaternion.Euler(0, angleOffset, 0) * aimDirection.normalized;

            GameObject projectile = Instantiate(
                spellPrefab,
                castPoint.position,
                Quaternion.LookRotation(direction)
            );

            Physics.IgnoreCollision(
                projectile.GetComponent<Collider>(),
                owner.GetComponent<Collider>()
            );

            // Fireball
            if (projectile.TryGetComponent<Fireball>(out Fireball fb))
            {
                fb.Initialize(damage, hitEffect, owner.gameObject, targetTag);
            }

            // Snowball
            else if (projectile.TryGetComponent<Snowball>(out Snowball sb))
            {
                sb.Initialize(damage,freezeDuration, hitEffect, owner.gameObject, targetTag);
            }



            if (projectile.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.linearVelocity = direction * speed;
                rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
            }
        }
    }

}
