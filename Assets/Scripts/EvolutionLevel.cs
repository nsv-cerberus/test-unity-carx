using System;
using UnityEngine;

public abstract class EvolutionLevel : MonoBehaviour
{
    public event Action OnLevelUpdated;

    public void UpdateToNextLevel()
    {
        OnLevelUpdated?.Invoke();
    }

    public void SetActive(Boolean isActive) => gameObject.SetActive(isActive);
}