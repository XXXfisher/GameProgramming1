using Character.NPC;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    private float _damage;
    private GameObject _effect;
    private GameObject _owner;
    private string _targetTag;

    [Header("audio")]
    public AudioClip fireballSFX;

    public void Initialize(float damage, GameObject effect, GameObject owner, string targetTag)
    {
        _damage = damage;
        _effect = effect;
        _owner = owner;
        _targetTag = targetTag;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == _owner) return;

        if (collision.gameObject.CompareTag(_targetTag))
        {
            var health = collision.gameObject.GetComponentInParent<HealthController>();
            if (health != null)
            {
                health.TakeDamage(_damage);
            }
        }

        DrawDebugLine(collision);
        Explode();
    }

    private void DrawDebugLine(Collision collision)
    {

        Debug.DrawLine(transform.position, collision.contacts[0].point, Color.red, 2f);
        Debug.Log($"Fireball hit point: {collision.contacts[0].point}");
    }

    private void Explode()
    {
        if (fireballSFX != null)
        {
            AudioSource.PlayClipAtPoint(fireballSFX, transform.position);
        }
        if (_effect != null)
            Instantiate(_effect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
