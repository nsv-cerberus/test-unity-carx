using System.Collections.Generic;
using UnityEngine;

public class LevelStagesManager : Singleton<LevelStagesManager>
{
    [SerializeField] private List<LevelStageProfile> _levelStages = new List<LevelStageProfile>();
    private int _currentLevelStageIndex = 0;

    // должен запустить таймер, который будет отсчитывать время до начала Stage - initialDelay

    public int LevelStagesCount => _levelStages.Count;

    public LevelStageProfile GetCurrentLevelStage()
    {
        if (_levelStages.Count > 0)
        {
            return _levelStages[_currentLevelStageIndex];
        }
        else
        {
            Debug.LogError("No level stages available.");
            return null;
        }
    }

    public void GoToNextStage()
    {
        if (++_currentLevelStageIndex >= _levelStages.Count)
        {
            Debug.Log("All stages completed. Finished Level!");
            // тут должен быть Action, который оповестит всех подписавшихся о том, что Уровень пройден!
        }
    }
}