using UnityEngine;
using Character.NPC;

public abstract class SpellAbility : ScriptableObject
{
    public string spellName;

    public float manaCost;

    public GameObject spellPrefab;

    public virtual bool CanCast()
    {
        // Implement mana check or other conditions here
        return true;
    }

    public virtual void Cast(Transform owner, Transform castPoint, Vector3 aimDirection)
    {
        var mana = owner.GetComponent<ManaController>();
        if (mana == null || !mana.ConsumeMana(manaCost))
        {
            return;
        }
        OnCast(owner, castPoint, aimDirection);
    }

    protected abstract void OnCast(Transform owner, Transform castPoint, Vector3 aimDirection);
}

