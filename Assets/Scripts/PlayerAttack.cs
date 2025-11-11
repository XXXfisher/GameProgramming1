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

    }

    // Update is called once per frame
    void Update()
    {
        if (attack.IsPressed() && !isAttacking)
        {
            isAttacking = true;
            animator.SetBool("Attack", true);
            Invoke(nameof(ResetAttackCooldown), attackDuration);
        }

        if (isAttacking)
        {
           
            collider.enabled = true;
        }
    }

    private void ResetAttackCooldown()
    {
        isAttacking = false;
        collider.enabled = false;
        animator.SetBool("Attack", false);

    }
}
