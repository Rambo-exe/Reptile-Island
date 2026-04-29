using UnityEngine;
using System.Collections.Generic;
public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    [System.Serializable]
    public class Pool
    {
        public string poolName;
        public GameObject prefab;
        public int initialSize = 10;
        public bool expandable = true;

        [HideInInspector]
        public Queue<GameObject> objects = new Queue<GameObject>();
    }

    public List<Pool> pools;

    private Dictionary<string, Pool> poolDictionary = new Dictionary<string, Pool>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        InitializePools();
    }

    private void InitializePools()
    {
        foreach (var pool in pools)
        {
            Queue<GameObject> objectQueue = new Queue<GameObject>();

            for (int i = 0; i < pool.initialSize; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                obj.transform.SetParent(transform); // Hierarchy’yi düzenli tut
                objectQueue.Enqueue(obj);
            }

            pool.objects = objectQueue;
            poolDictionary.Add(pool.poolName, pool);
        }
    }

    public GameObject GetObject(string poolName)
    {
        if (!poolDictionary.ContainsKey(poolName))
        {
            Debug.LogWarning("Pool bulunamadý: " + poolName);
            return null;
        }

        Pool pool = poolDictionary[poolName];

        if (pool.objects.Count == 0)
        {
            if (pool.expandable)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                obj.transform.SetParent(transform);
                pool.objects.Enqueue(obj);
                Debug.Log($"Pool büyütüldü: {poolName}");
            }
            else
            {
                Debug.LogWarning("Pool dolu ve geniþlemiyor: " + poolName);
                return null;
            }
        }

        GameObject pooledObj = pool.objects.Dequeue();
        pooledObj.SetActive(true);
        return pooledObj;
    }

    public void ReturnObject(string poolName, GameObject obj)
    {
        if (!poolDictionary.ContainsKey(poolName))
        {
            Debug.LogWarning("Pool bulunamadý: " + poolName);
            Destroy(obj); // Fallback: yok et
            return;
        }
        if(obj == null)
        {
            Debug.LogWarning("Geri döndürülecek obje null: " + poolName);
            return;
        }

        obj.SetActive(false);
        obj.transform.SetParent(transform); // Düzeni koru
        poolDictionary[poolName].objects.Enqueue(obj);
        //Debug.Log("Obje geri döndürüldü: " + poolName);
    }
}
