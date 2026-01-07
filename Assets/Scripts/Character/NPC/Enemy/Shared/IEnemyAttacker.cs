using UnityEngine;

public interface IEnemyAttacker
{
    bool IsAttacking { get; }

    void AttackTo(Transform target);
}
