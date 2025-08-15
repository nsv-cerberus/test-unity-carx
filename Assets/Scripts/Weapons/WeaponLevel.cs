using UnityEngine;

public abstract class WeaponLevel : EvolutionLevel
{
    [SerializeField] protected WeaponLevelProfile _profile;
    [SerializeField] protected EnemiesTargetsBank _enemiesTargetsBank;
    [SerializeField] protected Weapon _weapon;

    public WeaponLevelProfile Profile => _profile;
    public Weapon Weapon => _weapon;
}