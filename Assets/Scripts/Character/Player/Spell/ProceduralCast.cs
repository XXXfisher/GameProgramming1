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
    [Header("Spell Settings")]
    public SpellAbility[] spells; 
    public int startSpellIndex = 0;
    public Transform spellCastPoint;

    [Header("Audio")]
    public AudioClip spellCastSFX;

    private Coroutine spellRoutine;

    private int _spellIndex = 0;
    private SpellAbility EquippedSpell => (spells != null && spells.Length > 0)
        ? spells[Mathf.Clamp(_spellIndex, 0, spells.Length - 1)]
        : null;

    private void Awake()
    {
        _spellIndex = Mathf.Clamp(startSpellIndex, 0, (spells?.Length ?? 1) - 1);
        LogEquipped();
    }
    void Update()
    {
        if (Keyboard.current?.qKey.wasPressedThisFrame == true)
        {
            CycleSpell(+1);
        }

        if (Keyboard.current?.cKey.wasPressedThisFrame == true && spellRoutine == null)
        {
            spellRoutine = StartCoroutine(SpellSequence());
        }
    }
    private void CycleSpell(int dir)
    {
        if (spells == null || spells.Length == 0) return;

        _spellIndex = (_spellIndex + dir) % spells.Length;
        if (_spellIndex < 0) _spellIndex += spells.Length;

        LogEquipped();
    }

    private void LogEquipped()
    {
        var s = EquippedSpell;
        Debug.Log(s != null
            ? $"Equipped Spell: [{_spellIndex}] {s.name}"
            : "Equipped Spell: (none)");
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

                var spell = EquippedSpell;
                if (spell != null && spell.CanCast())
                {
                    spell.Cast(transform, spellCastPoint, transform.forward);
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

