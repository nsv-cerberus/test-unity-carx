using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineManager : MonoBehaviour
{
    private Dictionary<string, Coroutine> _coroutines = new Dictionary<string, Coroutine>();

    public void StartManagedCoroutine(string key, IEnumerator coroutine)
    {
        if (_coroutines.ContainsKey(key))
        {
            StopCoroutine(_coroutines[key]);
            _coroutines.Remove(key);
        }

        Coroutine newCoroutine = StartCoroutine(HandleCoroutine(key, coroutine));
        _coroutines.Add(key, newCoroutine);
    }

    private IEnumerator HandleCoroutine(string key, IEnumerator coroutine)
    {
        yield return coroutine;

        if (_coroutines.ContainsKey(key))
        {
            _coroutines.Remove(key);
        }
    }

    public void StopManagedCoroutine(string key)
    {
        if (_coroutines.ContainsKey(key))
        {
            StopCoroutine(_coroutines[key]);
            _coroutines.Remove(key);
        }
    }

    private void OnDisable()
    {
        foreach (var coroutine in _coroutines.Values)
        {
            StopCoroutine(coroutine);
        }

        _coroutines.Clear();
    }
}