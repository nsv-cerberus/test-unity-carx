using System;
using UnityEngine;

public abstract class WeaponTarget : MonoBehaviour
{
    public event Action<Vector3> UpdatedPosition;

    protected EnemyTarget _enemyTarget;
    protected bool _enemyPositionIsFixed = false;

    public bool EnemyPositionIsFixed => _enemyPositionIsFixed;

    public void SetNewEnemyTarget(EnemyTarget enemyTarget) => _enemyTarget = enemyTarget;

    private void Update()
    {
        OnUpdatedPosition();
    }

    protected virtual void MoveToEnemyTarget()
    {
        if (_enemyTarget == null) return;

        transform.position = _enemyTarget.transform.position;
        _enemyPositionIsFixed = true;
    }

    private void OnUpdatedPosition() => UpdatedPosition?.Invoke(transform.position);
}