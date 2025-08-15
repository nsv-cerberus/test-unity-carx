using System;
using UnityEngine;

public abstract class WeaponTarget : MonoBehaviour
{
    public event Action<Vector3> UpdatedPosition;

    protected EnemyTarget _enemyTarget;
    protected bool _enemyPositionIsFixed = true;

    public bool EnemyPositionIsFixed => _enemyPositionIsFixed;

    public void SetNewEnemyTarget(EnemyTarget enemyTarget) => _enemyTarget = enemyTarget;

    private void Update()
    {
        OnUpdatedPosition();
    }

    private void OnUpdatedPosition() => UpdatedPosition?.Invoke(transform.position);
}