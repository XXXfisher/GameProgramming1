using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{

    private Animator animator;

    private InputAction attack;

    private bool isAttacking = false;

    public float attackDuration = 2.0f;

    public Collider collider;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        attack = InputSystem.actions.FindAction("Attack");
        collider.enabled = false;
        animator.SetFloat("AttackDuration", attackDuration);
    }

    // Update is called once per frame
    void Update()
    {
        if (attack.IsPressed() && !isAttacking)
        {
            isAttacking = true;
            animator.SetBool("Attack", true);
            StartCoroutine(ResetAttackCooldown());
            Debug.Log("Attack initiated.");
        }

        if (isAttacking)
        {
           
            collider.enabled = true;
        }
    }

    private IEnumerator ResetAttackCooldown()
    {
        yield return new WaitForSeconds(attackDuration);
        isAttacking = false;
        collider.enabled = false;
        animator.SetBool("Attack", false);
        Debug.Log("Attack cooldown reset.");
    }


}
