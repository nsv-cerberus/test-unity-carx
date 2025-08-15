using System.Collections.Generic;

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

    public void Return(PoolObject item) {
        item.gameObject.SetActive(false);
        _items.Push(item);
    } 
    public void Clear() => _items.Clear();

    public int Count => _items.Count;
}
