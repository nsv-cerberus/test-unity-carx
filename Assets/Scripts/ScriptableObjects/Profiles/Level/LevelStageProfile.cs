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