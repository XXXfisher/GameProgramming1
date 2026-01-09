using Character.NPC;
using Character.Player.Movement;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpellCaster : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandTarget;
    public Transform leftSpellPos;
    public IKDecisionController ikDecision;

    [Header("Spell Settings")]
    public SpellAbility equippedSpell;
    public Transform spellCastPoint;

    private Coroutine spellRoutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }



    void Update()
    {
        if (Keyboard.current?.cKey.wasPressedThisFrame == true && spellRoutine == null)
        {
            spellRoutine = StartCoroutine(SpellSequence());
        }
    }

    IEnumerator SpellSequence()
    {
        ikDecision?.SetRight(IKDecisionController.IKState.Spell);
        ikDecision?.SetLeft(IKDecisionController.IKState.Spell);

        bool hasCast = false;

        while (Keyboard.current.cKey.isPressed)
        {
            leftHandTarget.SetPositionAndRotation(leftSpellPos.position, leftSpellPos.rotation);

            if (!hasCast)
            {
                yield return new WaitForEndOfFrame();

                if (equippedSpell != null && equippedSpell.CanCast())
                {
                    equippedSpell.Cast(transform, spellCastPoint, transform.forward);
                }
                hasCast = true;
                yield return null;
                continue;
            }

            yield return null;
        }

        ikDecision?.SetRight(IKDecisionController.IKState.Swing);
        ikDecision?.SetLeft(IKDecisionController.IKState.Swing);

        spellRoutine = null;
    }
}

