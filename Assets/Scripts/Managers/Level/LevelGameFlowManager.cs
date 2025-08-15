using System;
using System.Collections;
using UnityEngine;

public class LevelGameFlowManager : Singleton<LevelGameFlowManager>
{
    public event Action<int> LaunchLevelStage;
    public event Action LevelSucceeded;
    public event Action LevelFailed;

    private int _currentLevelStageIndex = 0;
    private int _enemiesCountOnLevelStage = 0;

    public int CurrentLevelStageIndex => _currentLevelStageIndex;

    private void Start()
    {
        StartCoroutine(WaitingNextFrame());
    }

    private IEnumerator WaitingNextFrame()
    {
        yield return null;
        OnLaunchLevelStageByCurrentIndex();
    }

    private void LaunchNextLevelStage()
    {
        if (++_currentLevelStageIndex >= LevelStagesManager.Instance.LevelStagesCount)
        {
            Debug.Log("All stages completed. Finished Level!");
            OnLevelCompleted();
        }
        else
        {
            _enemiesCountOnLevelStage = 0;

            for (int i = 0; i < LevelStagesManager.Instance.GetCurrentLevelStage().EnemySpawnersCount; i++)
            {
                var enemySpawner = LevelStagesManager.Instance.GetCurrentLevelStage().GetEnemySpawnerByIndex(i);
                
                if (enemySpawner != null)
                {
                    _enemiesCountOnLevelStage += enemySpawner.Enemies.Count;
                    Debug.Log($"Enemy Spawner {i}: {enemySpawner.name}");
                }
                else
                {
                    Debug.LogError($"Enemy Spawner at index {i} is null.");
                }
            }

            OnLaunchLevelStageByCurrentIndex();
        }
    }

    public void EnemyKilled()
    {
        if (--_enemiesCountOnLevelStage <= 0)
        {
            Debug.Log("All enemies killed. Proceeding to next stage.");
            LaunchNextLevelStage();
        }
    }

    public void ÑastleIsDestroyed()
    {
        OnLevelFailed();
    }

    private void OnLaunchLevelStageByCurrentIndex() => LaunchLevelStage?.Invoke(_currentLevelStageIndex);
    private void OnLevelCompleted() => LevelSucceeded?.Invoke();
    private void OnLevelFailed() => LevelFailed?.Invoke();
}