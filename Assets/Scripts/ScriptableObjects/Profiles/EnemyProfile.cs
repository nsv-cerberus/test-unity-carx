using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/EnemyProfile", fileName = "NewEnemyProfile")]
public class EnemyProfile : ScriptableObject
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private int _hp = 30;
    private const float _reachDistance = 0.3f;

    public float Speed => _speed;
    public int HP => _hp;
    public float ReachDistance => _reachDistance;
}
