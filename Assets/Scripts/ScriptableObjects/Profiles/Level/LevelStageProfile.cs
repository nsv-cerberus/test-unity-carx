using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Level/Stages/LevelStageProfile", fileName = "NewLevelStageProfile")]
public class LevelStageProfile : ScriptableObject
{
    [SerializeField] private float _initialDelay = 1f;
    [SerializeField] private List<EnemySpawnerProfile> _enemySpawners = new List<EnemySpawnerProfile>();

    public float InitialDelay => _initialDelay;
    public int EnemySpawnersCount => _enemySpawners.Count;

    public EnemySpawnerProfile GetEnemySpawnerByIndex(int index)
    {
        if (index >= 0 && index < _enemySpawners.Count)
        {
            return _enemySpawners[index];
        }
        else
        {
            Debug.LogError($"Index {index} is out of bounds for enemy spawners list. Count: {_enemySpawners.Count}");
            return null;
        }
    }
}

[Serializable]
public class EnemySpawnerProfile
{
    [SerializeField] private List<EnemySpawnProfile> _enemies = new List<EnemySpawnProfile>();

    public IReadOnlyList<EnemySpawnProfile> Enemies => _enemies;
}

[Serializable]
public class EnemySpawnProfile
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