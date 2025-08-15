using UnityEngine;

public class CannonWeaponLevel : WeaponLevel
{
    private EnemyTarget _nearestEnemyTarget;

    private void Update()
    {   
        DefineNearestEnemyTarget();
        RotateToWeaponTarget();
    }

    private void DefineNearestEnemyTarget()
    {
        if (_enemiesTargetsBank == null || _enemiesTargetsBank.EnemiesTargets.Count == 0) return;

        EnemyTarget nearestEnemyTarget = null;
        float minDistance = float.MaxValue;

        foreach (var wt in _enemiesTargetsBank.EnemiesTargets)
        {
            if (wt == null) continue;

            float distance = Vector3.Distance(transform.position, wt.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemyTarget = wt;
            }
        }

        if (_nearestEnemyTarget != nearestEnemyTarget)
        {
            _nearestEnemyTarget = nearestEnemyTarget;

            if (_weapon.WeaponTarget != null)
            {
                _weapon.WeaponTarget.SetNewEnemyTarget(_nearestEnemyTarget);
            }
        }
    }

    private void RotateToWeaponTarget()
    {
        if (_weapon.WeaponTarget == null) return;

        Vector3 directionToTarget = _weapon.WeaponTarget.transform.position - transform.position;
        directionToTarget.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
        transform.rotation = targetRotation;
    }
}
