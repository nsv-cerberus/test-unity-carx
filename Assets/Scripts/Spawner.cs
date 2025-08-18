using UnityEngine;
using Zenject;

public abstract class Spawner : MonoBehaviour
{
    [Inject] private DiContainer _diContainer;
    [Inject] protected ObjectsPoolsManager _objectsPoolsManager;

    protected T Spawn<T>(T prefab)
        where T : PoolObject
    {
        var type = prefab.GetType();
        var objectPool = _objectsPoolsManager.GetPoolObject(type);

        Debug.Log($"Creating GameObject of type: {type}");

        if (objectPool == null)
        {
            var newGameObject = Instantiate(prefab, transform.position, Quaternion.identity);
            _diContainer.Inject(newGameObject);
            return newGameObject;
        }
        else
        {
            objectPool.transform.position = transform.position;
        }

        return objectPool.GetComponent<T>();
    }
}