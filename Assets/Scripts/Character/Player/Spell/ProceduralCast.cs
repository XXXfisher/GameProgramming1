using Character.NPC;
using Character.Player.Movement;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ProceduralCast : MonoBehaviour
{
    [Header("References")]
    public Transform leftHandTarget;
    public Transform leftSpellPos;
    public IKDecisionController ikDecision;

    [Header("Spell Settings")]
    public SpellAbility equippedSpell;
    public Transform spellCastPoint;

    [Header("Audio")]
    public AudioClip spellCastSFX;

    private Coroutine spellRoutine;


    void Update()
    {
        if (Keyboard.current?.cKey.wasPressedThisFrame == true && spellRoutine == null)
        {
            spellRoutine = StartCoroutine(SpellSequence());
        }
    }

    /*
     * Enter spell IK state
     * Hold hand in casting pose while key is held
     * Cast once on first frame
     * Exit spell IK state when key is released
     */
    IEnumerator SpellSequence()
    {
        ikDecision?.SetRight(IKDecisionController.IKState.Spell);
        ikDecision?.SetLeft(IKDecisionController.IKState.Spell);

        if (spellCastSFX != null)
        {
            AudioSource.PlayClipAtPoint(spellCastSFX, transform.position);
        }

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

