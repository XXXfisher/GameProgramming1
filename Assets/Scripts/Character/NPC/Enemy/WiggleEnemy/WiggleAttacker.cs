using Character.NPC;
using UnityEngine;

public class WiggleAttacker : MonoBehaviour, IEnemyAttacker
{
    public bool IsAttacking { get; private set; }

    private Transform player;

    [Header("Jump Attack Settings")]
    public float jumpHeight = 2.0f;      
    public float jumpDistance = 3.0f;     
    public float jumpDuration = 0.6f;     
    public float attackCooldown = 1.5f;  
    public float damageRange = 1.5f;     
    public int attackDamage = 10;

    private Vector3 startPos;
    private Vector3 targetPos;

    public void AttackTo(Transform target)
    {
        if (!IsAttacking)
        {
            player = target;
            StartCoroutine(JumpAttackRoutine());
        }
    }

    System.Collections.IEnumerator JumpAttackRoutine()
    {
        IsAttacking = true;

        startPos = transform.position;

        Vector3 dir = (player.position - transform.position).normalized;
        targetPos = transform.position + dir * jumpDistance;

        transform.rotation = Quaternion.LookRotation(dir);

        float t = 0f;


        while (t < 1f)
        {
            t += Time.deltaTime / jumpDuration;

            Vector3 horizontal = Vector3.Lerp(startPos, targetPos, t);

            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = horizontal + Vector3.up * height;

            yield return null;
        }


        if (Vector3.Distance(player.position, transform.position) < damageRange)
        {
            var health = player.GetComponent<HealthController>();
            if (health != null)
            {
                health.TakeDamage(attackDamage,HealthController.DamageType.Generic);
            }
        }


        yield return new WaitForSeconds(attackCooldown);

        IsAttacking = false;
    }
}
