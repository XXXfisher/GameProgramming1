using UnityEngine;
using System.Collections;

public class SpellAttacker : MonoBehaviour, IEnemyAttacker
{
    public bool IsAttacking { get; private set; }

    private Transform player;

    [Header("Spell Settings")]
    public SpellAbility equippedSpell;
    public Transform spellCastPoint;
    public float attackCooldown = 2.0f;

    [Header("References")]
    public Transform leftHandTarget;
    public Transform leftSpellPos;
    public E_IKDecisionController ikDecision;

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

        // perform IK
        ikDecision?.SetRight(E_IKDecisionController.IKState.Spell);
        ikDecision?.SetLeft(E_IKDecisionController.IKState.Spell);


        leftHandTarget.SetPositionAndRotation(leftSpellPos.position, leftSpellPos.rotation);

        yield return new WaitForSeconds(0.2f); // small delay before casting

        Vector3 aimDir = (player.position - spellCastPoint.position).normalized;

        if (equippedSpell != null && equippedSpell.CanCast())
        {
            equippedSpell.Cast(transform, spellCastPoint, transform.forward);
        }
        

        yield return new WaitForSeconds(0.5f); // wait for spell casting animation

        ikDecision?.SetRight(E_IKDecisionController.IKState.Swing);
        ikDecision?.SetLeft(E_IKDecisionController.IKState.Swing);


        yield return new WaitForSeconds(attackCooldown);
        IsAttacking = false;
    }
}
