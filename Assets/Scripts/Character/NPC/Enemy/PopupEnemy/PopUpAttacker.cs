using UnityEngine;
using System.Collections;

public class PopUpAttacker : MonoBehaviour, IEnemyAttacker
{
    public bool IsAttacking { get; private set; }

    private Transform player;
    public Animator animator;

    [Header("Spell Settings")]
    public SpellAbility equippedSpell;
    public Transform spellCastPoint;
    public float attackCooldown = 2.0f;

    public void AttackTo(Transform target)
    {
        if (!IsAttacking)
        {
            player = target;
            StartCoroutine(SpellAttack());
        }
    }

    IEnumerator SpellAttack()
    {
        IsAttacking = true;

        Vector3 lookDir = (player.position - transform.position).normalized;
        lookDir.y = 0;
        transform.rotation = Quaternion.LookRotation(lookDir);

        // perform animation
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Cast spell towards player

        if (equippedSpell != null && equippedSpell.CanCast())
        {
            Vector3 aimDirection = (player.position - spellCastPoint.position).normalized;
            equippedSpell.Cast(transform, spellCastPoint, aimDirection);
        }
        // Simulate attack duration
        yield return new WaitForSeconds(attackCooldown);
        IsAttacking = false;
    }
}
