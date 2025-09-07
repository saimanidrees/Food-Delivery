using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectToPool : MonoBehaviour
{
    [Header("<====Debug/Testing====>")]
    public int objectID = -1;

    public Action onSpawn;
    public Action onDeSpawn = null;

    public void SetObjectID(int _objetID)
    {
        objectID = _objetID;
    }
    public void OnSpawn()
    {
        onSpawn?.Invoke();
    }
    public void OnDeSpawn()
    {
        onDeSpawn?.Invoke();
    }
    public void ReturnToPool()
    {
        PoolSystemManager.Instance.ReturnPooledObject(this);
    }
}
