using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [SerializeField] private Enemy _enemy;

    private Vector3 _lastPosition = Vector3.zero;
    private Vector3 _direction;

    public Enemy Enemy => _enemy;
    public Vector3 Direction => _direction;

    public void Start()
    {
        if (_enemy == null)
        {
            _enemy = GetComponentInParent<Enemy>();

            if (_enemy == null)
            {
                Debug.LogError("Enemy component not found in parent.");
            }
        }
    }

    private void Update()
    {
        _direction = (transform.position - _lastPosition).normalized;
        _lastPosition = transform.position;
    }

    public float GetSpeed() => _enemy.Speed;
    public Vector3 GetDirection() => _direction;
}