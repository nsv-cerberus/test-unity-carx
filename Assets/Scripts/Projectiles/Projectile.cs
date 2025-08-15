using UnityEngine;

public abstract class Projectile : PoolObject
{
    [SerializeField] protected ProjectileProfile _profile;
}