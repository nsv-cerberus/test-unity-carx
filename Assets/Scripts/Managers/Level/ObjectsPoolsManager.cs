using System;
using System.Collections.Generic;
using Zenject;

public class ObjectsPoolsManager : IInitializable
{
    private Dictionary<Type, ObjectsPool> _objectsPools = new Dictionary<Type, ObjectsPool>();

    public void Initialize() {}

    public void AddPoolObject(PoolObject poolObject)
    {
        poolObject.gameObject.SetActive(false);

        var type = poolObject.GetType();

        if (!_objectsPools.TryGetValue(type, out ObjectsPool objectsPool))
        {
            objectsPool = new ObjectsPool();
            _objectsPools.Add(type, objectsPool);
        }

        objectsPool.Return(poolObject);
    }

    public PoolObject GetPoolObject(Type type)
    {
        if (_objectsPools.ContainsKey(type))
        {
            return _objectsPools[type].GetPoolObject();
        }

        return null;
    }
}

public class ObjectsPool
{
    private Stack<PoolObject> _items;

    public ObjectsPool()
    {
        _items = new Stack<PoolObject>();
    }

    public PoolObject GetPoolObject()
    {
        if (_items.Count > 0)
        {
            var item = _items.Pop();
            item.gameObject.SetActive(true);
            return item;
        }
        else
        {
            return null;
        }
    }

    public void Return(PoolObject item)
    {
        item.gameObject.SetActive(false);
        _items.Push(item);
    }

    public void Clear() => _items.Clear();
    public int Count => _items.Count;
}