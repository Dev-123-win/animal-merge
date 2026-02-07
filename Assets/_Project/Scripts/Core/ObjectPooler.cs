// ============================================================================
// ANIMAL MERGE: OBJECT POOLER
// Generic high-performance object pooling system
// AAA-Quality Production Code - Zero Allocation at Runtime
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimalMerge.Core
{
    /// <summary>
    /// High-performance generic object pooling system.
    /// Eliminates runtime allocations for frequently instantiated objects.
    /// </summary>
    public class ObjectPooler : MonoBehaviour
    {
        #region Singleton
        
        private static ObjectPooler _instance;
        public static ObjectPooler Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ObjectPooler>();
                    
                    if (_instance == null)
                    {
                        var poolerObject = new GameObject("[ObjectPooler]");
                        _instance = poolerObject.AddComponent<ObjectPooler>();
                        DontDestroyOnLoad(poolerObject);
                    }
                }
                return _instance;
            }
        }
        
        #endregion
        
        #region Pool Configuration
        
        [Serializable]
        public class Pool
        {
            public string Tag;
            public GameObject Prefab;
            public int InitialSize;
            public bool ExpandIfNeeded;
            public int MaxSize;
            
            [HideInInspector] public Transform PoolParent;
        }
        
        [Header("Pool Configurations")]
        [SerializeField] private List<Pool> _pools = new List<Pool>();
        
        #endregion
        
        #region Internal Data
        
        private readonly Dictionary<string, Queue<GameObject>> _poolDictionary = new Dictionary<string, Queue<GameObject>>();
        private readonly Dictionary<string, Pool> _poolConfigs = new Dictionary<string, Pool>();
        private readonly Dictionary<GameObject, string> _objectToTag = new Dictionary<GameObject, string>();
        private readonly Dictionary<string, int> _activeCount = new Dictionary<string, int>();
        
        private Transform _poolRoot;
        
        #endregion
        
        #region Unity Lifecycle
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Create root container
            _poolRoot = new GameObject("PooledObjects").transform;
            _poolRoot.SetParent(transform);
            
            InitializePools();
        }
        
        #endregion
        
        #region Initialization
        
        /// <summary>
        /// Initializes all configured pools.
        /// </summary>
        private void InitializePools()
        {
            foreach (var pool in _pools)
            {
                CreatePool(pool);
            }
            
            Debug.Log($"[ObjectPooler] Initialized {_pools.Count} pools.");
        }
        
        /// <summary>
        /// Creates a pool for the given configuration.
        /// </summary>
        private void CreatePool(Pool pool)
        {
            if (pool.Prefab == null)
            {
                Debug.LogError($"[ObjectPooler] Pool '{pool.Tag}' has null prefab!");
                return;
            }
            
            if (string.IsNullOrEmpty(pool.Tag))
            {
                Debug.LogError("[ObjectPooler] Pool has empty tag!");
                return;
            }
            
            if (_poolDictionary.ContainsKey(pool.Tag))
            {
                Debug.LogWarning($"[ObjectPooler] Pool '{pool.Tag}' already exists!");
                return;
            }
            
            // Create container for this pool
            pool.PoolParent = new GameObject($"Pool_{pool.Tag}").transform;
            pool.PoolParent.SetParent(_poolRoot);
            
            // Create pool queue
            var queue = new Queue<GameObject>();
            
            // Pre-instantiate objects
            for (int i = 0; i < pool.InitialSize; i++)
            {
                var obj = CreatePooledObject(pool);
                queue.Enqueue(obj);
            }
            
            _poolDictionary[pool.Tag] = queue;
            _poolConfigs[pool.Tag] = pool;
            _activeCount[pool.Tag] = 0;
            
            Debug.Log($"[ObjectPooler] Created pool '{pool.Tag}' with {pool.InitialSize} objects.");
        }
        
        /// <summary>
        /// Creates a single pooled object.
        /// </summary>
        private GameObject CreatePooledObject(Pool pool)
        {
            var obj = Instantiate(pool.Prefab, pool.PoolParent);
            obj.SetActive(false);
            
            // Add poolable component if not present
            var poolable = obj.GetComponent<IPoolable>();
            if (poolable == null)
            {
                obj.AddComponent<PoolableObject>();
            }
            
            _objectToTag[obj] = pool.Tag;
            
            return obj;
        }
        
        #endregion
        
        #region Public API
        
        /// <summary>
        /// Registers a new pool at runtime.
        /// </summary>
        public void RegisterPool(string tag, GameObject prefab, int initialSize, bool expandable = true, int maxSize = 1000)
        {
            if (_poolDictionary.ContainsKey(tag))
            {
                Debug.LogWarning($"[ObjectPooler] Pool '{tag}' already exists!");
                return;
            }
            
            var pool = new Pool
            {
                Tag = tag,
                Prefab = prefab,
                InitialSize = initialSize,
                ExpandIfNeeded = expandable,
                MaxSize = maxSize
            };
            
            _pools.Add(pool);
            CreatePool(pool);
        }
        
        /// <summary>
        /// Spawns an object from the pool.
        /// </summary>
        public GameObject Spawn(string tag, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            // Validate pool exists
            if (!_poolDictionary.TryGetValue(tag, out Queue<GameObject> queue))
            {
                Debug.LogError($"[ObjectPooler] Pool '{tag}' does not exist!");
                return null;
            }
            
            _poolConfigs.TryGetValue(tag, out Pool pool);
            
            GameObject obj = null;
            
            // Try to get from pool
            if (queue.Count > 0)
            {
                obj = queue.Dequeue();
                
                // Validate object still exists
                if (obj == null)
                {
                    Debug.LogWarning($"[ObjectPooler] Pooled object was destroyed. Creating new one.");
                    obj = CreatePooledObject(pool);
                }
            }
            // Pool is empty - try to expand
            else if (pool != null && pool.ExpandIfNeeded)
            {
                int currentTotal = _activeCount[tag] + queue.Count;
                
                if (currentTotal < pool.MaxSize)
                {
                    obj = CreatePooledObject(pool);
                    Debug.Log($"[ObjectPooler] Pool '{tag}' expanded. Total: {currentTotal + 1}");
                }
                else
                {
                    Debug.LogWarning($"[ObjectPooler] Pool '{tag}' at max capacity ({pool.MaxSize})!");
                    return null;
                }
            }
            else
            {
                Debug.LogWarning($"[ObjectPooler] Pool '{tag}' is empty and not expandable!");
                return null;
            }
            
            // Configure object
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            
            if (parent != null)
            {
                obj.transform.SetParent(parent);
            }
            
            obj.SetActive(true);
            
            // Notify poolable
            var poolable = obj.GetComponent<IPoolable>();
            poolable?.OnSpawnFromPool();
            
            _activeCount[tag]++;
            
            return obj;
        }
        
        /// <summary>
        /// Spawns an object from the pool at a position.
        /// </summary>
        public GameObject Spawn(string tag, Vector3 position)
        {
            return Spawn(tag, position, Quaternion.identity, null);
        }
        
        /// <summary>
        /// Spawns an object from the pool at origin.
        /// </summary>
        public GameObject Spawn(string tag)
        {
            return Spawn(tag, Vector3.zero, Quaternion.identity, null);
        }
        
        /// <summary>
        /// Returns an object to its pool.
        /// </summary>
        public void Despawn(GameObject obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("[ObjectPooler] Cannot despawn null object!");
                return;
            }
            
            // Find the object's pool
            if (!_objectToTag.TryGetValue(obj, out string tag))
            {
                Debug.LogWarning($"[ObjectPooler] Object '{obj.name}' is not from a pool. Destroying instead.");
                Destroy(obj);
                return;
            }
            
            if (!_poolDictionary.TryGetValue(tag, out Queue<GameObject> queue))
            {
                Debug.LogError($"[ObjectPooler] Pool '{tag}' not found!");
                Destroy(obj);
                return;
            }
            
            // Notify poolable before despawn
            var poolable = obj.GetComponent<IPoolable>();
            poolable?.OnReturnToPool();
            
            // Reset and return to pool
            obj.SetActive(false);
            obj.transform.SetParent(_poolConfigs[tag].PoolParent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            
            queue.Enqueue(obj);
            _activeCount[tag]--;
        }
        
        /// <summary>
        /// Returns all active objects of a pool type.
        /// </summary>
        public void DespawnAll(string tag)
        {
            if (!_poolConfigs.TryGetValue(tag, out Pool pool))
            {
                Debug.LogWarning($"[ObjectPooler] Pool '{tag}' not found!");
                return;
            }
            
            // Find all active objects
            var poolables = pool.PoolParent.GetComponentsInChildren<IPoolable>(includeInactive: false);
            
            foreach (var poolable in poolables)
            {
                if (poolable is MonoBehaviour mb)
                {
                    Despawn(mb.gameObject);
                }
            }
        }
        
        /// <summary>
        /// Returns all active objects across all pools.
        /// </summary>
        public void DespawnEverything()
        {
            foreach (var tag in _poolDictionary.Keys)
            {
                DespawnAll(tag);
            }
        }
        
        /// <summary>
        /// Pre-warms a pool with additional objects.
        /// </summary>
        public void Prewarm(string tag, int count)
        {
            if (!_poolConfigs.TryGetValue(tag, out Pool pool))
            {
                Debug.LogWarning($"[ObjectPooler] Pool '{tag}' not found!");
                return;
            }
            
            if (!_poolDictionary.TryGetValue(tag, out Queue<GameObject> queue))
            {
                return;
            }
            
            for (int i = 0; i < count; i++)
            {
                var obj = CreatePooledObject(pool);
                queue.Enqueue(obj);
            }
            
            Debug.Log($"[ObjectPooler] Pre-warmed pool '{tag}' with {count} additional objects.");
        }
        
        /// <summary>
        /// Gets the count of available objects in a pool.
        /// </summary>
        public int GetAvailableCount(string tag)
        {
            if (_poolDictionary.TryGetValue(tag, out Queue<GameObject> queue))
            {
                return queue.Count;
            }
            return 0;
        }
        
        /// <summary>
        /// Gets the count of active objects from a pool.
        /// </summary>
        public int GetActiveCount(string tag)
        {
            if (_activeCount.TryGetValue(tag, out int count))
            {
                return count;
            }
            return 0;
        }
        
        /// <summary>
        /// Checks if a pool exists.
        /// </summary>
        public bool HasPool(string tag)
        {
            return _poolDictionary.ContainsKey(tag);
        }
        
        /// <summary>
        /// Clears a pool and destroys all objects.
        /// </summary>
        public void ClearPool(string tag)
        {
            if (!_poolDictionary.TryGetValue(tag, out Queue<GameObject> queue))
            {
                return;
            }
            
            while (queue.Count > 0)
            {
                var obj = queue.Dequeue();
                if (obj != null)
                {
                    _objectToTag.Remove(obj);
                    Destroy(obj);
                }
            }
            
            if (_poolConfigs.TryGetValue(tag, out Pool pool))
            {
                // Also destroy any active objects
                foreach (Transform child in pool.PoolParent)
                {
                    _objectToTag.Remove(child.gameObject);
                    Destroy(child.gameObject);
                }
            }
            
            _activeCount[tag] = 0;
        }
        
        #endregion
        
        #region Generic Typed API
        
        /// <summary>
        /// Spawns an object and returns the specified component.
        /// </summary>
        public T Spawn<T>(string tag, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            var obj = Spawn(tag, position, rotation, parent);
            
            if (obj == null) return null;
            
            var component = obj.GetComponent<T>();
            
            if (component == null)
            {
                Debug.LogWarning($"[ObjectPooler] Spawned object does not have component {typeof(T).Name}!");
            }
            
            return component;
        }
        
        /// <summary>
        /// Spawns an object and returns the specified component.
        /// </summary>
        public T Spawn<T>(string tag, Vector3 position) where T : Component
        {
            return Spawn<T>(tag, position, Quaternion.identity, null);
        }
        
        #endregion
        
        #region Debug
        
#if UNITY_EDITOR
        [ContextMenu("Log Pool Status")]
        private void LogPoolStatus()
        {
            foreach (var tag in _poolDictionary.Keys)
            {
                int available = GetAvailableCount(tag);
                int active = GetActiveCount(tag);
                Debug.Log($"[Pool: {tag}] Available: {available}, Active: {active}, Total: {available + active}");
            }
        }
#endif
        
        #endregion
    }
    
    /// <summary>
    /// Interface for poolable objects to receive spawn/despawn callbacks.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>
        /// Called when object is spawned from pool.
        /// Use this to reset/initialize state.
        /// </summary>
        void OnSpawnFromPool();
        
        /// <summary>
        /// Called when object is returned to pool.
        /// Use this to cleanup/reset state.
        /// </summary>
        void OnReturnToPool();
    }
    
    /// <summary>
    /// Default poolable component added to objects without custom IPoolable.
    /// </summary>
    public class PoolableObject : MonoBehaviour, IPoolable
    {
        public virtual void OnSpawnFromPool()
        {
            // Override in subclasses
        }
        
        public virtual void OnReturnToPool()
        {
            // Override in subclasses
        }
    }
    
    /// <summary>
    /// Extension methods for easy pool access.
    /// </summary>
    public static class PoolExtensions
    {
        /// <summary>
        /// Returns this GameObject to its pool.
        /// </summary>
        public static void ReturnToPool(this GameObject obj)
        {
            if (ObjectPooler.Instance != null)
            {
                ObjectPooler.Instance.Despawn(obj);
            }
            else
            {
                UnityEngine.Object.Destroy(obj);
            }
        }
    }
}
