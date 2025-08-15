using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Level/Stages/EnemySpawnOnStageProfile", fileName = "EnemySpawnOnStageProfile")]
public class EnemySpawnProfile : ScriptableObject
{
    [SerializeField] private Enemy _prefab;
    [SerializeField] private int _enemiesCount = 10;
    [SerializeField] private float _initialSpawnDelay = 1;
    [SerializeField] private float _spawnDelay = 1f;

    public Enemy Prefab => _prefab;
    public int EnemiesCount => _enemiesCount;
    public float InitialSpawnDelay => _initialSpawnDelay;
    public float SpawnDelay => _spawnDelay;
}