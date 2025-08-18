using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/WeaponLevelProfile", fileName = "NewWeaponLevelProfile")]
public class WeaponLevelProfile : ScriptableObject
{
    [SerializeField] private WeaponProjectile _projectilePrefab;
    [SerializeField] private float _shootInterval = 0f;

    public WeaponProjectile ProjectilePrefab => _projectilePrefab;
    public float ShootInterval => _shootInterval;
}