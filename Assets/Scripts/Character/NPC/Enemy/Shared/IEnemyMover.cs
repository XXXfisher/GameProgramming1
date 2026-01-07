using UnityEngine;

public interface IEnemyMover
{
    void MoveTo(Vector3 pos);

    void Stop();
}
