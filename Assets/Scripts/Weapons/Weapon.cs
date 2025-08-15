using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EvolutionLevelsContainer))]
public abstract class Weapon : MonoBehaviour
{
    public event Action Shot;

    [SerializeField] protected WeaponTarget _weaponTarget;

    protected EvolutionLevelsContainer _evolutionLevelsContainer;
    protected bool _isShootingCooldown = false;
    protected float _shotInterval = 1f;

    public WeaponTarget WeaponTarget => _weaponTarget;

    protected virtual void Awake()
    {
        _evolutionLevelsContainer = GetComponent<EvolutionLevelsContainer>();

        if (_evolutionLevelsContainer == null)
        {
            Debug.LogError("EvolutionLevelsContainer is not assigned to the Weapon.");
        }
    }

    protected virtual void Update()
    {
        CheckIfCanShoot();
    }

    private void CheckIfCanShoot()
    {
        if (_weaponTarget.EnemyPositionIsFixed && !_isShootingCooldown)
        {
            OnShoot();
            StartCoroutine(ShootingCooldown());
        }
    }

    private IEnumerator ShootingCooldown()
    {
        _isShootingCooldown = true;
        yield return new WaitForSeconds(_shotInterval);
        _isShootingCooldown = false;
    }

    private void OnShoot() => Shot?.Invoke();
}