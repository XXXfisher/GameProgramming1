using Character.NPC;
using UnityEngine;
using Character.Player.Data.Stats;

public class Snowball : MonoBehaviour
{
    public enum DamageType { Generic, Slash, Magic, Pierce, Blunt }
    public DamageType damageType = DamageType.Magic;

    private float _damage;
    private float _freezeDuration;
    private GameObject _effect;
    private GameObject _owner;
    private string _targetTag;

    [Header("audio")]
    public AudioClip snowballSFX;

    public void Initialize(float damage, float freezeDuration, GameObject effect, GameObject owner, string targetTag, DamageType type = DamageType.Magic)
    {
        _damage = damage;
        _freezeDuration = freezeDuration;
        _effect = effect;
        _owner = owner;
        _targetTag = targetTag;
        damageType = type;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Fireball collided with: {collision.gameObject.name}, root: {collision.transform.root.name}");
        if (collision.transform.root == _owner.transform) return;

        if (collision.gameObject.CompareTag(_targetTag))
        {
            var health = collision.gameObject.GetComponentInParent<HealthController>();
            if (health != null)
            {
                health.TakeDamage(_damage, (HealthController.DamageType)damageType); 
            }

            // Apply freeze effect if the target is an enemy
            var enemy = collision.gameObject.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.Freeze(_freezeDuration);
            }
        }

        Explode();
    }

    private void Explode()
    {
        if (snowballSFX != null)
        {
            AudioSource.PlayClipAtPoint(snowballSFX, transform.position);
        }
        if (_effect != null)
            Instantiate(_effect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
