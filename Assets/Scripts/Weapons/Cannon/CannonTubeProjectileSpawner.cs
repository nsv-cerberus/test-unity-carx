using UnityEngine;

public class CannonTubeProjectileSpawner : ProjectileSpawner
{
    [SerializeField] private CannonTube _cannonTube;

    private void Start()
    {
        if (_cannonTube == null)
        {
            _cannonTube = GetComponentInParent<CannonTube>();

            if (_cannonTube == null)
            {
                Debug.LogError("CannonTube component not found in parent.");
            }
        }
    }

    protected override void SetMovementToTarget(WeaponProjectile projectile)
    {
        (projectile as CannonProjectile).SetPathParabola(_cannonTube.CannonTubeParabola.Parabola);
        (projectile as CannonProjectile).SetParabolaLength(_cannonTube.CannonTubeParabola.ParabolaLength);
        
        projectile.Launch();
    }
}