using UnityEngine;

public abstract class Spawner : MonoBehaviour
{
    protected T Spawn<T>(T prefab)
        where T : PoolObject
    {
        var type = prefab.GetType();
        var objectPool = ObjectsPoolsManager.Instance.GetPoolObject(type);

        Debug.Log($"Creating GameObject of type: {type}");

        if (objectPool == null)
        {
            objectPool = Instantiate(prefab, transform.position, Quaternion.identity).GetComponent<PoolObject>();
            ObjectsPoolsManager.Instance.CreateObjectsPool(type, objectPool);
        }
        else
        {
            objectPool.transform.position = transform.position;
        }

        return objectPool.GetComponent<T>();
    }
}