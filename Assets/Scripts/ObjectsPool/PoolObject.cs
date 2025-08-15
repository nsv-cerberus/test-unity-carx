using System;
using UnityEngine;

public abstract class PoolObject : MonoBehaviour, IDisposable
{
    public event Action ReturnToObjectsPool;

    private void Start()
    {
        ObjectsPoolsManager.Instance.CreateObjectsPool(gameObject.GetType(), this);
    }

    protected void OnReturnToObjectsPoll() => ReturnToObjectsPool?.Invoke();

    public void Dispose()
    {
        // этот метод нужно вызвать тогда, когда выход со сцену будет и надо будет очистить список объектов в Пуле!
    }
}
