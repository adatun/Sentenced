using System.Collections.Generic;
using UnityEngine;

public class SimplePool : MonoBehaviour
{
    public static SimplePool Instance { get; private set; }

    [Header("Havuz Ayarları")]
    public LineRenderer prefab;      
    public int initialPoolSize = 150; 
    public bool willGrow = true;      

    private List<LineRenderer> pooledObjects;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pooledObjects = new List<LineRenderer>();
        for (int i = 0; i < initialPoolSize; i++)
        {
            LineRenderer obj = Instantiate(prefab, transform);
            obj.gameObject.SetActive(false);
            pooledObjects.Add(obj);
        }
    }

    public LineRenderer GetFromPool()
    {
        for (int i = 0; i < pooledObjects.Count; i++)
        {
            if (pooledObjects[i] != null && !pooledObjects[i].gameObject.activeInHierarchy)
            {
                return pooledObjects[i];
            }
        }
        
        if (willGrow)
        {
            LineRenderer newObj = Instantiate(prefab, transform);
            newObj.gameObject.SetActive(false);
            pooledObjects.Add(newObj);
            return newObj;
        }

        return pooledObjects.Count > 0 ? pooledObjects[0] : null;
    }

    public void ReturnToPool(LineRenderer obj)
    {
        if (obj != null)
        {
            obj.gameObject.SetActive(false);
        }
    }
}