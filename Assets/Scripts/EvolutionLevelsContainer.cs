using System.Collections.Generic;
using UnityEngine;

public class EvolutionLevelsContainer : MonoBehaviour
{
    private int _currentLevelIndex = 0;
    [SerializeField] private List<EvolutionLevel> _levels;

    private void Start()
    {
        foreach (EvolutionLevel level in _levels)
        {
            level.SetActive(false);
            level.OnLevelUpdated += UpdateToNextLevel;
        }

        _levels[_currentLevelIndex].SetActive(true);
    }

    private void UpdateToNextLevel()
    {
        _levels[_currentLevelIndex].SetActive(false);
        _levels[_currentLevelIndex + 1].SetActive(true);
    }

    private void OnDestroy()
    {
        _levels[_currentLevelIndex].SetActive(false);

        foreach (EvolutionLevel obj in _levels)
        {            
            obj.OnLevelUpdated -= UpdateToNextLevel;
        }
    }
}