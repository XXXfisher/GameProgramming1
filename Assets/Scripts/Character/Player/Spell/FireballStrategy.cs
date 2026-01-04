using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Projectile")]
public class FiraballStrategy : SpellAbility
{
    public float speed = 5f;
    public float upwardForce = 0.01f;
    public float damage = 20f;
    public GameObject hitEffect;

    public override void Cast(Transform owner, Transform castPoint, Vector3 aimDirection)
    {
        GameObject fireball = Instantiate(spellPrefab, castPoint.position, castPoint.rotation);

        Physics.IgnoreCollision(fireball.GetComponent<Collider>(), owner.GetComponent<Collider>());

        string targetTag = owner.CompareTag("Player") ? "Enemy" : "Player";

        if (fireball.TryGetComponent<Fireball>(out Fireball fb))
        {
            fb.Initialize(damage, hitEffect, owner.gameObject, targetTag);
        }

        if (fireball.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = aimDirection * speed;
            rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
        }
    }
}
