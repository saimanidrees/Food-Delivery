
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PoolSystemManager : MonoBehaviour
{
    public static PoolSystemManager Instance { get; private set; }

    private Dictionary<int, PooledObject> pooledObjectDict = new();
    private Dictionary<GameObject, int> pooledObjectToKeyDict = new();

    [SerializeField] private int defaultMaxSizePerPooledObject = 5;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void RegisterObject(GameObject prefab, int preSpawnCount, Transform parent = null)
    {
        if (prefab == null)
        {
            MyCustomLogs.WriteError("Cannot register a null prefab.");
            return;
        }

        if (!pooledObjectToKeyDict.ContainsKey(prefab))
        {
            int prefabID = prefab.GetInstanceID();

            var pool = new PooledObject(prefab, parent, prefabID);
            pooledObjectDict.Add(prefabID, pool);
            pooledObjectToKeyDict.Add(prefab, prefabID);
            pool.PreSpawn(preSpawnCount);
        }
    }

    public GameObject GetPooledObject(GameObject obj, Vector3 position, Quaternion rotation)
    {
        if (pooledObjectToKeyDict.TryGetValue(obj, out int value))
        {
            return pooledObjectDict[value].Get(position, rotation);
        }

        MyCustomLogs.WriteError($"Object with ID {value} is not registered in the pool.");
        return null;
    }

    public void ReturnPooledObject(ObjectToPool _objectToPool)
    {
        if (_objectToPool == null) return;

        if (pooledObjectDict.ContainsKey(_objectToPool.objectID))
        {
            pooledObjectDict[_objectToPool.objectID].Return(_objectToPool);
        }
        else
        {
            MyCustomLogs.Write("DoesNot Contains " + _objectToPool.gameObject.name);
            Destroy(_objectToPool); // Fallback
        }
    }

    public void ClearAllPools()
    {
        foreach (var pool in pooledObjectDict.Values)
        {
            pool.Clear();
        }
        pooledObjectDict.Clear();
    }

    private class PooledObject
    {
        public GameObject prefab;
        private Queue<ObjectToPool> objectToPoolQueue = new();
        private Transform parent;
        private int prefabID;

        private int spawnedCount = 0;
        public int ActiveCount => TotalSpawned - objectToPoolQueue.Count;
        public int InactiveCount => objectToPoolQueue.Count;
        public int TotalSpawned => spawnedCount;

        public PooledObject(GameObject prefab, Transform parent, int prefabID)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.prefabID = prefabID;
        }

        public void PreSpawn(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = Object.Instantiate(prefab, parent);
                if (obj.TryGetComponent(out ObjectToPool _objectToPool))
                {
                    _objectToPool.SetObjectID(prefabID);
                    obj.SetActive(false);
                    objectToPoolQueue.Enqueue(_objectToPool);
                    spawnedCount++;
                }
                else
                {
                    MyCustomLogs.WriteError(prefab.name + "Does not Contains ObjectToPool Component");
                }
            }
        }

        public GameObject Get(Vector3 pos, Quaternion rot)
        {
            ObjectToPool _objectToPool;

            if (objectToPoolQueue.Count > 0)
            {
                _objectToPool = objectToPoolQueue.Dequeue();

            }
            else
            {
                MyCustomLogs.Write("Getting Object " + prefab.name);
                _objectToPool = Object.Instantiate(prefab, parent).GetComponent<ObjectToPool>();
                MyCustomLogs.Write("_objectToPool = " + _objectToPool.gameObject.name);
                _objectToPool.SetObjectID(prefabID);
                spawnedCount++;
            }
            _objectToPool.transform.SetPositionAndRotation(pos, rot);
            _objectToPool.gameObject.SetActive(true);
            _objectToPool.OnSpawn();
            MyCustomLogs.Write(_objectToPool.gameObject.name + "Getting From Pool");

            return _objectToPool.gameObject;
        }

        public void Return(ObjectToPool objectToPool)
        {
            if (objectToPool == null) return;

            objectToPool.OnDeSpawn();

            objectToPool.gameObject.SetActive(false);
            objectToPool.transform.SetParent(parent);

            MyCustomLogs.Write(objectToPool.gameObject.name + "Returning To Pool");

            objectToPoolQueue.Enqueue(objectToPool);
        }

        public void Clear()
        {
            foreach (var obj in objectToPoolQueue)
            {
                if (obj != null)
                    Object.Destroy(obj);
            }
            objectToPoolQueue.Clear();
        }
    }

    public int GetInactiveCount(int prefabID) =>
        pooledObjectDict.TryGetValue(prefabID, out var pool) ? pool.InactiveCount : 0;
}
