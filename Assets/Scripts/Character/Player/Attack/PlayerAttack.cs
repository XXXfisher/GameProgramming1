//using System.Collections;
//using UI;
//using UnityEngine;
//using UnityEngine.InputSystem;

//namespace Character.Player.Attack
//{
//    public class PlayerAttack : MonoBehaviour
//    {

//        private Animator animator;

//        private InputAction attack;

//        private bool isAttacking = false;

//        public float attackDuration = 2.0f;

//        public Collider collider;

//        private float attackCurrentTime;

//        // Start is called once before the first execution of Update after the MonoBehaviour is created
//        void Start()
//        {
//            animator = GetComponent<Animator>();
//            attack = InputSystem.actions.FindAction("Attack");
//            animator.SetFloat("AttackSpeed", 1 / attackDuration);

//            collider.enabled = false;
//        }

//        // Update is called once per frame
//        void Update()
//        {
//            if (MenuManager.instance.isMenuActive())
//            {
//                return;
//            }

//            if (attack.IsPressed() && !isAttacking)
//            {
//                isAttacking = true;
//                animator.SetBool("Attack", true);
//                StartCoroutine(ResetAttackCooldown());
//                attackCurrentTime = 0f;
//                animator.SetFloat("AttackCurrentTime", attackCurrentTime);

//                Debug.Log("Attack initiated.");
//            }

//            if (isAttacking)
//            {

//                collider.enabled = true;
//                attackCurrentTime += Time.deltaTime * 1 / attackDuration;
//                animator.SetFloat("AttackCurrentTime", attackCurrentTime);

//            }
//        }

//        private IEnumerator ResetAttackCooldown()
//        {
//            yield return new WaitForSeconds(attackDuration);
//            isAttacking = false;
//            collider.enabled = false;
//            animator.SetBool("Attack", false);
//            Debug.Log("Attack cooldown reset.");
//        }


//    }
//}