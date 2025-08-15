using UnityEngine;

public abstract class Enemy : PoolObject
{
    [SerializeField] protected EnemyProfile _profile;
    private PoolObject _poolObject;
    private float _hp;

    public GameObject PathTarget { get; private set; }

    protected virtual void OnEnable()
    {
        SetHP(_profile.HP);
    }

    protected virtual void Update()
    {
        MoveToTarget();
    }

    public float Speed => _profile.Speed;

    public void SetPathTarget(GameObject moveTarget) => PathTarget = moveTarget;
    private void SetHP(float hp) => _hp = hp;

    private void MoveToTarget()
    {
        if (PathTarget == null)
        {
            Debug.Log("MoveTarget is null.");
            return;
        }

        if (Vector3.Distance(transform.position, PathTarget.transform.position) <= _profile.ReachDistance)
        {
            OnReturnToObjectsPoll();
            return;
        }

        float step = _profile.Speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, PathTarget.transform.position, step);
    }

    public void Hit(float points) {
        var newHP = _hp - points;

        if (newHP > 0)
        {
            SetHP(newHP);
        }
        else
        {
            OnReturnToObjectsPoll();
        }
    }
}
