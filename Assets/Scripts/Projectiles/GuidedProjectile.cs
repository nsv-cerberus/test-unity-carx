using UnityEngine;

public class GuidedProjectile : MonoBehaviour {
	public GameObject m_target;
	public float m_speed = 0.2f;
    public int m_damage = 10;
    public Transform cannonTransform;

    [SerializeField] private Rigidbody _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Fire(Vector3 targetPosition)
    {
        if (_rb == null)
        {
            Debug.LogError("Rigidbody не найден!");
            return;
        }

        // Вычисляем угол наклона
        float angle = CalculateLaunchAngle(targetPosition);

        // Поворачиваем пушку
        cannonTransform.rotation = Quaternion.LookRotation(targetPosition - cannonTransform.position);
        cannonTransform.Rotate(Vector3.right, -angle);

        // Задаём начальную скорость ядру
        Vector3 launchDirection = Quaternion.AngleAxis(-angle, cannonTransform.right) * cannonTransform.forward;
        _rb.AddForce(launchDirection * m_speed, ForceMode.Impulse);
    }

    private float CalculateLaunchAngle(Vector3 targetPosition)
    {
        Vector3 toTarget = targetPosition - transform.position;
        float distance = new Vector2(toTarget.x, toTarget.z).magnitude; // Горизонтальная дистанция
        float heightDifference = toTarget.y; // Разница по высоте
        float gravity = Mathf.Abs(Physics.gravity.y);

        // Формула для расчёта угла выстрела
        float speedSquared = m_speed * m_speed;
        float underRoot = speedSquared * speedSquared - gravity * (gravity * distance * distance + 2 * heightDifference * speedSquared);

        if (underRoot < 0)
        {
            Debug.LogWarning("Цель недостижима с текущей скоростью!");
            return 0;
        }

        float root = Mathf.Sqrt(underRoot);
        float angle = Mathf.Atan((speedSquared + root) / (gravity * distance)) * Mathf.Rad2Deg;

        return angle;
    }

    void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();

        if (monster == null)
            return;

        Destroy(gameObject);
    }

    /*
    void Update () {
		if (m_target == null) {
			Destroy (gameObject);
			return;
		}

		var translation = m_target.transform.position - transform.position;

		if (translation.magnitude > m_speed) {
			translation = translation.normalized * m_speed;
		}

		transform.Translate (translation);
	}
	*/

    /*
	void OnTriggerEnter(Collider other) {
		var monster = other.gameObject.GetComponent<Monster>();
		
		if (monster == null)
			return;
			
		monster._hp -= m_damage;

		if (monster._hp <= 0) {
			Destroy (monster.gameObject);
		}

		Destroy (gameObject);
	}
	*/
}