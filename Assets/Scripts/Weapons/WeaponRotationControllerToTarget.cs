using UnityEngine;

public class WeaponRotationControllerToTarget : MonoBehaviour
{
    [SerializeField] protected EnemiesTargetsBank _bankWeaponTargets;
    [SerializeField] private bool _rotateOnX = false;
    [SerializeField] private bool _rotateOnY = true;
    [SerializeField] private bool _rotateOnZ = false;

    private void Start()
    {
        if (_bankWeaponTargets == null)
            _bankWeaponTargets = GetComponentInChildren<EnemiesTargetsBank>();
        {

            if (_bankWeaponTargets == null)
            {
                Debug.LogError("BankEnemies not found in the scene.");
            }
        }
    }

    private void Update()
    {
        RotateToTarget();
    }

    private void RotateToTarget()
    {
        /*
        var closestMonster = _bankWeaponTargets.GetNearestWeaponTarget();

        if (closestMonster == null)
            return;

        // Вычисляем направление к врагу
        Vector3 directionToTarget = closestMonster.transform.position - transform.position;

        // Целевое вращение
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);

        // Ограничиваем вращение по выбранным осям
        Vector3 currentRotation = transform.rotation.eulerAngles;
        Vector3 targetRotationEuler = targetRotation.eulerAngles;

        float x = _rotateOnX ? targetRotationEuler.x : currentRotation.x;
        float y = _rotateOnY ? targetRotationEuler.y : currentRotation.y;
        float z = _rotateOnZ ? targetRotationEuler.z : currentRotation.z;

        // Применяем ограниченное вращение
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(x, y, z),
            Time.deltaTime * 5f // Скорость вращения
        );
        */
    }
}