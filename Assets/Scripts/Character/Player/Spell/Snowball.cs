using Character.NPC;
using UnityEngine;

public class Snowball : MonoBehaviour
{
    private float _freezeDuration;
    private GameObject _effect;
    private GameObject _owner;
    private string _targetTag;

    [Header("audio")]
    public AudioClip snowballSFX;

    public void Initialize(float freezeDuration, GameObject effect, GameObject owner, string targetTag)
    {
        _freezeDuration = freezeDuration;
        _effect = effect;
        _owner = owner;
        _targetTag = targetTag;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.root == _owner.transform) return;

        if (collision.gameObject.CompareTag(_targetTag))
        {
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
