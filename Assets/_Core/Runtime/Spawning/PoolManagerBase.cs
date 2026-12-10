using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Object pool dùng chung. Game khai báo enum key của riêng mình rồi kế thừa:
/// <code>public class PoolManager : PoolManagerBase&lt;PoolManager, PoolType&gt; { }</code>
/// Hai cách dùng:
/// - Pool cấu hình sẵn trong Inspector theo key (Spawn / SpawnUnder / Despawn).
/// - Pool tạo tự động theo prefab (SpawnPrefab / DespawnPrefab), không cần khai báo trước.
/// </summary>
public abstract class PoolManagerBase<TSelf, TKey> : MonoBehaviour
    where TSelf : PoolManagerBase<TSelf, TKey>
{
    public static TSelf Ins;

    [System.Serializable]
    public class Pool
    {
        public TKey poolType;
        public GameObject prefab;
        [HideInInspector]
        public List<GameObject> objs = new List<GameObject>();

        [System.NonSerialized] public Transform root;
        private readonly Dictionary<GameObject, Dictionary<System.Type, Component>> componentCache = new Dictionary<GameObject, Dictionary<System.Type, Component>>();

        public void InstantiateSomeObjs(int numberInint = 3)
        {
            if (prefab == null) return;
            for (int i = 0; i < numberInint; i++)
            {
                GameObject obj = Instantiate(prefab);
                obj.SetActive(false);
                obj.transform.SetParent(root);
                objs.Add(obj);
            }
        }

        public GameObject GetObject()
        {
            GameObject obj = null;
            foreach (GameObject go in objs)
            {
                if (go != null
                    && !go.activeInHierarchy
                    && !go.activeSelf
                    && go.transform.parent == root)
                {
                    obj = go;
                    break;
                }
            }
            if (obj == null)
            {
                obj = Instantiate(prefab);
                if (root != null)
                {
                    obj.transform.SetParent(root);
                }

                objs.Add(obj);
            }
            obj.SetActive(true);
            return obj;
        }

        public void ReturnToPool(GameObject obj)
        {
            if (obj == null || root == null) return;
            obj.SetActive(false);
            if (objs.Contains(obj))
            {
                obj.transform.SetParent(root);
            }
        }

        public GameObject RentInactiveUiOrCreate()
        {
            if (prefab == null)
                return null;

            foreach (GameObject go in objs)
            {
                if (go != null && !go.activeSelf && !go.activeInHierarchy)
                    return go;
            }

            GameObject ni = Instantiate(prefab);
            ni.SetActive(false);
            if (root != null)
                ni.transform.SetParent(root, false);
            objs.Add(ni);
            return ni;
        }

        public bool TryReturnUiToPool(GameObject obj)
        {
            if (obj == null || !objs.Contains(obj))
                return false;
            ReturnToPool(obj);
            return true;
        }

        public void ReturnAll()
        {
            foreach (var obj in objs)
            {
                ReturnToPool(obj);
            }
        }

        public T GetCachedComponent<T>(GameObject obj) where T : Component
        {
            if (!componentCache.ContainsKey(obj))
            {
                componentCache[obj] = new Dictionary<System.Type, Component>();
            }
            if (!componentCache[obj].ContainsKey(typeof(T)))
            {
                componentCache[obj][typeof(T)] = obj.GetComponent<T>();
            }
            return componentCache[obj][typeof(T)] as T;
        }

        public List<T> GetAllCachedComponents<T>() where T : Component
        {
            List<T> components = new List<T>();
            foreach (GameObject obj in objs)
            {
                T component = GetCachedComponent<T>(obj);
                if (component != null)
                {
                    components.Add(component);
                }
            }
            return components;
        }
    }

    public List<Pool> pools = new List<Pool>();
    private Dictionary<TKey, Pool> poolDictionary;
    readonly Dictionary<GameObject, Pool> prefabPools = new Dictionary<GameObject, Pool>();

    protected virtual void Awake()
    {
        Ins = (TSelf)this;
        poolDictionary = new Dictionary<TKey, Pool>();

        foreach (Pool pool in pools)
        {
            pool.root = transform;
            pool.InstantiateSomeObjs();
            poolDictionary.Add(pool.poolType, pool);
        }
    }

    protected virtual void OnDestroy()
    {
        if (Ins == this)
            Ins = null;
    }

    public T Spawn<T>(TKey poolType) where T : Component
    {
        if (!poolDictionary.ContainsKey(poolType))
        {
            Debug.LogWarning("Pool with type " + poolType + " doesn't exist.");
            return null;
        }

        GameObject objToSpawn = poolDictionary[poolType].GetObject();
        objToSpawn.transform.position = Vector3.zero;
        objToSpawn.transform.localScale = Vector3.one;
        objToSpawn.transform.rotation = Quaternion.identity;
        objToSpawn.SetActive(true);
        return GetPool(poolType).GetCachedComponent<T>(objToSpawn);
    }

    public T SpawnPrefab<T>(GameObject prefab) where T : Component
    {
        Pool pool = GetOrCreatePrefabPool(prefab);
        if (pool == null)
        {
            return null;
        }

        GameObject objToSpawn = pool.GetObject();
        objToSpawn.transform.SetParent(null, false);
        objToSpawn.transform.rotation = Quaternion.identity;
        objToSpawn.SetActive(true);
        return pool.GetCachedComponent<T>(objToSpawn);
    }

    public void DespawnPrefab(GameObject prefab, GameObject obj)
    {
        if (prefab == null || obj == null)
        {
            return;
        }

        Pool pool = GetOrCreatePrefabPool(prefab);
        pool?.ReturnToPool(obj);
    }

    Pool GetOrCreatePrefabPool(GameObject prefab)
    {
        if (prefab == null)
        {
            return null;
        }

        if (prefabPools.TryGetValue(prefab, out Pool pool))
        {
            return pool;
        }

        pool = new Pool
        {
            prefab = prefab,
            root = transform,
        };
        pool.InstantiateSomeObjs(2);
        prefabPools[prefab] = pool;
        return pool;
    }

    public void Despawn(TKey poolType, GameObject obj)
    {
        poolDictionary[poolType].ReturnToPool(obj);
    }

    public void DespawnAll()
    {
        foreach (var keyValue in poolDictionary)
        {
            keyValue.Value.ReturnAll();
        }

        foreach (var keyValue in prefabPools)
        {
            keyValue.Value.ReturnAll();
        }
    }

    public Pool GetPool(TKey poolType)
    {
        EqualityComparer<TKey> comparer = EqualityComparer<TKey>.Default;
        foreach (var pool in pools)
        {
            if (comparer.Equals(pool.poolType, poolType))
            {
                return pool;
            }
        }
        return null;
    }

    public GameObject RentInactiveUiPool(TKey poolType)
    {
        Pool p = GetPool(poolType);
        return p?.RentInactiveUiOrCreate();
    }

    public bool TryReturnUiPool(TKey poolType, GameObject obj)
    {
        Pool p = GetPool(poolType);
        return p != null && p.TryReturnUiToPool(obj);
    }

    public GameObject SpawnUnder(TKey poolType, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
    {
        Pool pool = GetPool(poolType);
        if (pool == null)
        {
            Debug.LogWarning("Pool with type " + poolType + " doesn't exist.");
            return null;
        }

        GameObject obj = pool.RentInactiveUiOrCreate();
        if (obj == null)
        {
            return null;
        }

        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPosition;
        obj.transform.localRotation = localRotation;
        obj.transform.localScale = localScale;
        obj.SetActive(true);
        return obj;
    }

    public T SpawnUnder<T>(TKey poolType, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale) where T : Component
    {
        GameObject obj = SpawnUnder(poolType, parent, localPosition, localRotation, localScale);
        if (obj == null)
        {
            return null;
        }

        return GetPool(poolType).GetCachedComponent<T>(obj);
    }
}
