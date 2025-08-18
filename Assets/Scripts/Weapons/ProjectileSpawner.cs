using UnityEngine;

public abstract class ProjectileSpawner : Spawner
{
    [SerializeField] private WeaponLevel _weaponLevel;

    protected virtual void OnEnable()
    {
        _weaponLevel.Weapon.Shot += Shot;
    }

    private void Shot()
    {
        var projectile = Spawn(_weaponLevel.Profile.ProjectilePrefab);
        SetMovementToTarget(projectile);
    }

    protected virtual void SetMovementToTarget(WeaponProjectile projectile)
    {
        
    }

    protected virtual void OnDisable()
    {
        _weaponLevel.Weapon.Shot -= Shot;
    }
}