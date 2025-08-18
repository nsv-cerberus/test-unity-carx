using UnityEngine;
using Zenject;

public abstract class PoolObject : MonoBehaviour
{
    [Inject] protected ObjectsPoolsManager _objectsPoolsManager;

    public void KillYourSelf()
    {
        _objectsPoolsManager.AddPoolObject(this);
    }
}
