using UnityEngine;

public abstract class WeaponProjectile : PoolObject
{
    [SerializeField] protected ProjectileProfile _profile;

    public abstract void Launch();
}