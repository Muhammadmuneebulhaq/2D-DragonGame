using System.Collections.Generic;
using UnityEngine;

public class FireballPool : MonoBehaviour
{
    public GameObject prefab;
    public int initialSize = 10;
    // If true the pool will instantiate new objects when exhausted. For a fixed-size pool set to false.
    public bool allowPoolExpand = false;
    private List<GameObject> pool;

    void Awake()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        pool = new List<GameObject>(initialSize);
        for (int i = 0; i < initialSize; i++)
        {
            GameObject go = Instantiate(prefab, transform);
            go.SetActive(false);
            pool.Add(go);
        }
    }

    // Get an inactive object from the pool. Returns null if none available.
    public GameObject GetPooledObject()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
            {
                return pool[i];
            }
        }
        if (allowPoolExpand)
        {
            GameObject go = Instantiate(prefab, transform);
            go.SetActive(false);
            pool.Add(go);
            return go;
        }
        // fixed-size pool: no available object
        return null;
    }
}
