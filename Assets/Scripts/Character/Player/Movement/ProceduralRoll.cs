using Character.NPC;
using NUnit;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProceduralRoll : MonoBehaviour
{
    [Header("Roll Settings")]
    public float rollDistance = 5f;
    public float rollDuration = 0.5f;
    public float invulnerableDuration = 0.3f;
    public float rollSpeed = 20f;
    public float rollDrag = 2f;
    public float rollForece = 10f;
    public AnimationCurve rollCurve;
    public float rollStaminaCost = 20f;



    public bool isRolling = false; 
    public bool canBeHurt = true;

    [Header("References")]
    public Animator animator;
    public CharacterController controller;
    public Transform rollPivot;
    private Invulnerability inv;
    public StaminaController staminaController;


    [Header("Body Parts")]
    public Transform spine;
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;

    void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();

        if (inv == null) inv = GetComponent<Invulnerability>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (staminaController == null)
        {
            staminaController = GetComponent<StaminaController>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isRolling) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            
            if (staminaController != null)
            {
                if (staminaController.ConsumeStamina(rollStaminaCost))
                    StartCoroutine(Roll());
            }
            else
            {
                Debug.Log("stamina not enough！");
            }
        }
        
    }

    IEnumerator Roll()
    {
        isRolling = true;
        inv.ActivateIFrames(invulnerableDuration);

        Vector3 rollDir = GetInputDirection();
        transform.rotation = Quaternion.LookRotation(rollDir);

        float timer = 0f;

        while (timer < rollDuration)
        {
            float t = timer / rollDuration;
            float speed = rollCurve.Evaluate(t) * rollSpeed;

            // PLAYER ROOT TRANSFORM MOVE
            controller.Move(rollDir * speed * Time.deltaTime);

            // ROLL PIVOT ROTATE
            float rollAngle = Mathf.Lerp(0f, 360f, t);
            rollPivot.localRotation = Quaternion.Euler(rollAngle, 0f, 0f);


            timer += Time.deltaTime;
            yield return null;
        }

        // RECOVER
        rollPivot.localRotation = Quaternion.identity;
        isRolling = false;
    }



    private Vector3 GetInputDirection()
    {
        Vector2 moveInput = Vector2.zero;
        if (Keyboard.current != null)
        {
            float x = Keyboard.current.dKey.isPressed ? 1f : Keyboard.current.aKey.isPressed ? -1f : 0f;
            float y = Keyboard.current.wKey.isPressed ? 1f : Keyboard.current.sKey.isPressed ? -1f : 0f;
            moveInput = new Vector2(x, y).normalized;
        }

        if (moveInput.sqrMagnitude < 0.1f)
            return transform.forward;

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return (forward * moveInput.y +right * moveInput.x).normalized; 

    }

}
