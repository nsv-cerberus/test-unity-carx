using UnityEngine;

public class CannonWeaponTarget : WeaponTarget
{
    [SerializeField] private float _speed = 1f; // скорость наведения!
    private float leadTime = 1f; // время подлёта ядра

    private void FixedUpdate()
    {
        MoveToEnemyTarget();
    }

    protected override void MoveToEnemyTarget()
    {
        if (_enemyTarget == null) return;

        var preemptivePosition = _enemyTarget.transform.position + _enemyTarget.Direction * leadTime * _enemyTarget.Enemy.Speed;
        transform.position = Vector3.MoveTowards(transform.position, preemptivePosition, _speed);

        _enemyPositionIsFixed = (transform.position == preemptivePosition) ? true : false;
    }
}