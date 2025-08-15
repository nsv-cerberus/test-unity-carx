using UnityEngine;

public abstract class ProjectileSpawner : Spawner
{
    [SerializeField] private WeaponLevel _weaponLevel;

    private void Start()
    {
        _weaponLevel.Weapon.Shot += Shot;
    }

    private void Update()
    {
        
    }

    private void Shot()
    {
        Spawn(_weaponLevel.Profile.ProjectilePrefab);
    }

    private void OnDestroy()
    {
        _weaponLevel.Weapon.Shot -= Shot;
    }
}