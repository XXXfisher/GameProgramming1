using UnityEngine;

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

    public abstract void Cast(Transform owner, Transform castPoint, Vector3 aimDirection);
}

