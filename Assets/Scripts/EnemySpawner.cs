using System.Collections;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(CoroutineManager))]
public class EnemySpawner : Spawner
{
	[SerializeField] private GameObject _pathTarget;
    [SerializeField] private int _currentLevelStageIndex = 0;

    private CoroutineManager _coroutineManager;

    private void Start()
    {
        _coroutineManager = GetComponent<CoroutineManager>();

        LevelGameFlowManager.Instance.LaunchLevelStage += LaunchLevelStage;
    }

    private void LaunchLevelStage(int indexLevelStage)
    {
        var currentLevelStageIndex = LevelGameFlowManager.Instance.CurrentLevelStageIndex;
        var profile = LevelStagesManager.Instance.GetCurrentLevelStage().GetEnemySpawnerByIndex(currentLevelStageIndex);

        profile.Enemies.ToList().ForEach(enemy => {
            for (int i = 0; i < enemy.EnemiesCount; i++)
            {
                _coroutineManager.StartManagedCoroutine(enemy.name, SpawnEnemiesCoroutine(enemy.Prefab, enemy.SpawnDelay * i));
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
        LevelGameFlowManager.Instance.LaunchLevelStage -= LaunchLevelStage;
    }
}