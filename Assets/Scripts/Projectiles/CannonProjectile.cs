using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonProjectile : WeaponProjectile
{
    [SerializeField] CannonTube _cannonTube;

    private List<Vector3> _path;

    public void Launch(List<Vector3> path, Vector3 destination)
    {
        _path = path;

        Launch();
    }

    public override void Launch()
    {
        if (_path == null || _path.Count == 0)
        {
            Debug.LogError("Path is not defined for the projectile.");
            return;
        }

        StartCoroutine(MoveAlongPath());
    }

    private IEnumerator MoveAlongPath()
    {
        float elapsedTime = 0f;
        int currentPointIndex = 0;

        while (currentPointIndex < _path.Count - 1)
        {
            Vector3 startPoint = _path[currentPointIndex];
            Vector3 endPoint = _path[currentPointIndex + 1];

            float segmentDistance = Vector3.Distance(startPoint, endPoint);
            float segmentDuration = segmentDistance / _profile.Speed;

            while (elapsedTime < segmentDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / segmentDuration;

                transform.position = Vector3.Lerp(startPoint, endPoint, t);
                yield return null;
            }

            elapsedTime = 0f;
            currentPointIndex++;
        }

        transform.position = _path[_path.Count - 1];
        OnProjectileReachedDestination();
    }

    private void OnProjectileReachedDestination()
    {
        Debug.Log("Projectile reached its destination.");
        Destroy(gameObject);
    }

    /*
    private void Start()
    {
        startPosition = transform.position;
        targetPosition = target.position;

        // Вычисляем время полета на основе расстояния до цели и постоянной скорости
        float distance = Vector3.Distance(startPosition, targetPosition);
        flightTime = distance / launchSpeed;
    }

    private void Update()
    {
        float elapsedTime = Time.timeSinceLevelLoad;

        // Если время полета завершилось, уничтожаем объект
        if (elapsedTime >= flightTime)
        {
            transform.position = targetPosition;
            Destroy(gameObject);
            return;
        }

        // Вычисляем новую позицию снаряда
        Vector3 newPosition = CalculateParabolicPosition(elapsedTime);
        transform.position = newPosition;
    }

    private Vector3 CalculateParabolicPosition(float time)
    {
        // Прогресс полета (от 0 до 1)
        float progress = time / flightTime;

        // Горизонтальное движение: интерполяция от начальной позиции к цели
        Vector3 horizontalMovement = Vector3.Lerp(startPosition, targetPosition, progress);

        // Вертикальное движение: парабола, зависящая от разницы высот
        float heightDifference = targetPosition.y - startPosition.y;
        float maxHeight = Mathf.Max(heightDifference + 2f, 2f); // Минимальная дуга — 2 единицы
        float verticalOffset = Mathf.Sin(Mathf.PI * progress) * maxHeight;

        // Итоговая позиция
        return new Vector3(horizontalMovement.x, startPosition.y + verticalOffset + progress * heightDifference, horizontalMovement.z);
    }
    */

    /*
    public float m_speed = 0.2f;
	public int m_damage = 10;
	*/

    /*
    void Update () {
        var translation = transform.forward * _profile.Speed;
        transform.Translate (translation);
    }

    void OnTriggerEnter(Collider other) {
        var monster = other.gameObject.GetComponent<Monster>();

        if (monster == null)
            return;


        monster._hp -= m_damage;
        if (monster._hp <= 0) {
            Destroy (monster.gameObject);
        }

        Destroy(gameObject);
    }
    */
}
