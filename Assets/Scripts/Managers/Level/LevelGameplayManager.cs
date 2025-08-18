using System;
using UnityEngine;
using Zenject;

public class LevelGameplayManager: MonoBehaviour
{
    public event Action<int> LaunchLevelStage;
    public event Action LevelSucceeded;
    public event Action LevelFailed;

    [Inject] private LevelStagesManager _levelStagesManager;

    private int _currentLevelStageIndex = 0;
    private int _enemiesCountOnLevelStage = 0;

    public int CurrentLevelStageIndex => _currentLevelStageIndex;

    public void Start()
    {
        if (_levelStagesManager.LevelStagesCount == 0) return;

        _currentLevelStageIndex = 0;
        OnLaunchLevelStage();
    }

    /*
    private void LaunchNextLevelStage()
    {  
        if (++_currentLevelStageIndex >= _levelStagesManager.LevelStagesCount)
        {
            Debug.Log("All stages completed. Finished Level!");
            OnLevelCompleted();
        }
        else
        {
            _enemiesCountOnLevelStage = 0;

            for (int i = 0; i < _levelStagesManager.GetCurrentLevelStage().EnemySpawnersCount; i++)
            {
                var enemySpawner = _levelStagesManager.GetCurrentLevelStage().GetEnemySpawnerByIndex(i);
                
                if (enemySpawner != null)
                {
                    _enemiesCountOnLevelStage += enemySpawner.Enemies.Count;
                }
                else
                {
                    Debug.LogError($"Enemy Spawner at index {i} is null.");
                }
            }

            OnLaunchLevelStage();
        }
        
    }
    */

    public void EnemyKilled()
    {
        if (--_enemiesCountOnLevelStage <= 0)
        {
            Debug.Log("All enemies killed. Proceeding to next stage.");
            // LaunchNextLevelStage();
        }
    }

    public void ÑastleIsDestroyed()
    {
        OnLevelFailed();
    }

    private void OnLaunchLevelStage() => LaunchLevelStage?.Invoke(_currentLevelStageIndex);
    private void OnLevelCompleted() => LevelSucceeded?.Invoke();
    private void OnLevelFailed() => LevelFailed?.Invoke();
}