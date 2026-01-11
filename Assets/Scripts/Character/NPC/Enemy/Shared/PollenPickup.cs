using UnityEngine;

public class PollenPickup : MonoBehaviour
{
    public float speed = 5f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, player.position) < 0.5f)
        {
            Destroy(gameObject);
        }
    }
}
