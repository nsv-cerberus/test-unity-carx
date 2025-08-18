using UnityEngine;

[RequireComponent(typeof(CannonTubeParabola))]
public class CannonTube : MonoBehaviour
{
    [SerializeField] private WeaponLevel _weaponLevel;
    [SerializeField] private Transform _projectileSpawner;

    private CannonTubeParabola _cannonTubeParabola;
    private Vector3 _weaponTargetPosition;

    public WeaponLevel WeaponLevel => _weaponLevel;
    public CannonTubeParabola CannonTubeParabola => _cannonTubeParabola;

    private void Start()
    {
        _cannonTubeParabola = GetComponent<CannonTubeParabola>();
        _weaponLevel.Weapon.WeaponTarget.UpdatedPosition += SetWeaponTargetPosition;
    }

    private void SetWeaponTargetPosition(Vector3 position) => _weaponTargetPosition = position;

    private void Update()
    {
        if (_weaponTargetPosition != null)
        {
            _cannonTubeParabola.CalculateParabola(_projectileSpawner.transform.position, _weaponTargetPosition);
            RotateTube();
        }
    }

    private void RotateTube()
    {
        Vector3 worldDir = (_cannonTubeParabola.Parabola[1] - _cannonTubeParabola.Parabola[0]).normalized;
        Quaternion look = Quaternion.LookRotation(worldDir, Vector3.up);
        Vector3 eulerAngle = look.eulerAngles;
        transform.localEulerAngles = new Vector3(eulerAngle.x, 0, 0f);
    }

    private void OnDestroy()
    {
        _weaponLevel.Weapon.WeaponTarget.UpdatedPosition -= SetWeaponTargetPosition;
    }
}