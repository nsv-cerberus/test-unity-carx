using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Level/Stages/EnemySpawnerProfile", fileName = "EnemySpawnerProfile")]
public class EnemySpawnerProfile : ScriptableObject
{
    [SerializeField] private List<EnemySpawnProfile> _enemies = new List<EnemySpawnProfile>();

    public IReadOnlyList<EnemySpawnProfile> Enemies => _enemies;
}