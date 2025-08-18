using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/ProjectileProfile", fileName = "NewProjectileProfile")]
public class ProjectileProfile : ScriptableObject
{
    [SerializeField] private float _speed = 1f;
    [SerializeField] private int _damage = 10;

    public float Speed => _speed;
    public int Damage => _damage;
}
