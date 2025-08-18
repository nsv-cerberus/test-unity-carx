using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Zenject;

public class EnemySpawner : Spawner
{
    [Inject] private LevelStagesManager _levelStagesManager;
    [Inject] private LevelGameplayManager _levelGameplayManager;
    [Inject] private CoroutineManager _coroutineManager;

	[SerializeField] private GameObject _pathTarget;
    [SerializeField] private int _currentLevelStageIndex = 0;

    private void Awake()
    {
        _levelGameplayManager.LaunchLevelStage += LaunchLevelStage;
    }

    private void LaunchLevelStage(int indexLevelStage)
    {
        var currentLevelStageIndex = _levelGameplayManager.CurrentLevelStageIndex;
        var profile = _levelStagesManager.GetCurrentLevelStage().GetEnemySpawnerByIndex(currentLevelStageIndex);

        profile.Enemies.ToList().ForEach(enemy => {
            for (int i = 0; i < enemy.EnemiesCount; i++)
            {
                string coroutineKey = Guid.NewGuid().ToString();
                _coroutineManager.StartManagedCoroutine(coroutineKey, SpawnEnemiesCoroutine(enemy.Prefab, enemy.SpawnDelay * i));
            }
        });
    }

    private IEnumerator SpawnEnemiesCoroutine(Enemy prefab, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        var newEnemy = Spawn(prefab);
        newEnemy.SetPathTarget(_pathTarget);
    }

    private void OnDestroy()
    {
        _levelGameplayManager.LaunchLevelStage -= LaunchLevelStage;
    }
}