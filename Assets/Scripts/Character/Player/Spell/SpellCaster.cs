using Character.Player.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SpellCaster : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandTarget;
    public IKDecisionController ikDecision;

    [Header("Settings")]
    public Transform leftSpellPos;

    private Coroutine spellRoutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }



    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (spellRoutine == null)
                spellRoutine = StartCoroutine(Spell());

            if (ikDecision != null)
            {
                ikDecision.SetRight(IKDecisionController.IKState.Spell);
                ikDecision.SetLeft(IKDecisionController.IKState. Spell);
            }
        }

        if (Keyboard.current != null && Keyboard.current.cKey.wasReleasedThisFrame)
        {
            if (spellRoutine != null)
            {
                StopCoroutine(spellRoutine);
                spellRoutine = null;
            }
            if (ikDecision != null) { 
                ikDecision.SetRight(IKDecisionController.IKState.Swing);
                ikDecision.SetLeft(IKDecisionController.IKState.Swing);
            }
        }
    }

    IEnumerator Spell()
    {
        while (Keyboard.current.cKey.isPressed)
        {

            leftHandTarget.localPosition = leftSpellPos.localPosition;
            leftHandTarget.localRotation = leftSpellPos.localRotation;


            yield return null; // Wait for next frame
        }
        spellRoutine = null;
    }
}

