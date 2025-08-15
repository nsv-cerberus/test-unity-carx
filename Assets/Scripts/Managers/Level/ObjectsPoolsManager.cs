using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectsPoolsManager : Singleton<ObjectsPoolsManager>
{
    private Dictionary<Type, ObjectsPool> _objectsPools = new Dictionary<Type, ObjectsPool>();

    public void CreateObjectsPool(Type type, PoolObject poolObject)
    {
        if (!_objectsPools.ContainsKey(type))
        {
            AddObjectsPool(type, new ObjectsPool());
        }
    }

    private void AddObjectsPool(Type type, ObjectsPool pool)
    {
        if (!_objectsPools.ContainsKey(type))
        {
            _objectsPools[type] = pool;
        }
        else
        {
            Debug.LogWarning($"ObjectsPool for type {type} already exists.");
        }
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