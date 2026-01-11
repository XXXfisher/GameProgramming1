using Character.NPC;
using UnityEngine;
using Character.Player.Data.Stats;
public class Fireball : MonoBehaviour
{
    public enum DamageType { Generic, Slash, Magic, Pierce, Blunt }
    public DamageType damageType = DamageType.Magic;

    private float _damage;
    private GameObject _effect;
    private GameObject _owner;
    private string _targetTag;

    [Header("audio")]
    public AudioClip fireballSFX;



    public void Initialize(float damage, GameObject effect, GameObject owner, string targetTag, DamageType type = DamageType.Magic)
    {
        _damage = damage;
        _effect = effect;
        _owner = owner;
        _targetTag = targetTag;
        damageType = type;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Fireball collided with: {collision.gameObject.name}, root: {collision.transform.root.name}");
        if (collision.gameObject == _owner) return;

        if (collision.gameObject.CompareTag(_targetTag))
        {
            var health = collision.gameObject.GetComponentInParent<HealthController>();
            if (health != null)
            {
                health.TakeDamage(_damage, (HealthController.DamageType)damageType);
            }
        }

        //DrawDebugLine(collision);
        Explode();
    }

    /*
     *  Test
     */
    //private void DrawDebugLine(Collision collision)
    //{

    //    Debug.DrawLine(transform.position, collision.contacts[0].point, Color.red, 2f);
    //    Debug.Log($"Fireball hit point: {collision.contacts[0].point}");
    //}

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
