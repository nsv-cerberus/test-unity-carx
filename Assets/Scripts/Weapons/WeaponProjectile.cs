using UnityEngine;

public abstract class WeaponProjectile : MonoBehaviour
{
    [SerializeField] protected ProjectileProfile _profile;

    public abstract void Launch();
}