using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/TowerLevelProfile", fileName = "NewTowerLevelProfile")]
public class TowerLevelProfile : ScriptableObject
{
    [SerializeField] private int _hp = 30;

    public int HP => _hp;
}