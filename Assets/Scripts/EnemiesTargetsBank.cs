using System.Collections.Generic;
using UnityEngine;

public class EnemiesTargetsBank : MonoBehaviour
{
    private List<EnemyTarget> _enemiesTargets = new List<EnemyTarget>();

    public List<EnemyTarget> EnemiesTargets => _enemiesTargets;

    private void OnTriggerEnter(Collider other)
    {
        var wt = other.GetComponent<EnemyTarget>();

        if (wt != null)
        {
            _enemiesTargets.Add(wt);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var wt = other.GetComponent<EnemyTarget>();

        if (wt != null)
        {
            _enemiesTargets.Remove(wt);
        }
    }
}