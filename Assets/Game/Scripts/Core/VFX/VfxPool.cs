using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.VFX
{
    /// <summary>
    /// Manages Visual Effects using generic ObjectPools.
    /// <para>
    /// Maps <see cref="VfxType"/> enums to specific pools. 
    /// Handles spawning and recycling of particle systems and visual prefabs.
    /// </para>
    /// </summary>
    public class VfxPool : MonoBehaviour
    {
        public static VfxPool Instance { get; private set; }

        [System.Serializable]
        public class PoolConfig
        {
            public VfxType type;
            public GameObject prefab;
            [Tooltip("The pool will auto-shrink back to this size if it expands.")]
            public int targetSize = 20;
        }

        [SerializeField] private List<PoolConfig> pools;

        // Dictionary mapping Type -> Generic Pool Instance
        // We pool 'Transform' because every GameObject has one, making it universally compatible.
        private Dictionary<VfxType, ObjectPool<Transform>> _poolMap;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            InitializePools();
        }

        private void InitializePools()
        {
            _poolMap = new Dictionary<VfxType, ObjectPool<Transform>>();

            foreach (var config in pools)
            {
                if (config.type == VfxType.None) continue;

                // Create a container object to keep the Scene Hierarchy clean
                GameObject container = new GameObject($"Pool_{config.type}");
                container.transform.SetParent(transform);

                // Initialize the generic pool
                var newPool = new ObjectPool<Transform>(
                    config.prefab.transform, 
                    container.transform, 
                    config.targetSize
                );

                _poolMap.Add(config.type, newPool);
            }
        }

        /// <summary>
        /// Spawns a VFX object from the pool.
        /// </summary>
        /// <param name="type">The VfxType to spawn.</param>
        /// <param name="position">World position.</param>
        /// <param name="rotation">World rotation.</param>
        public void SpawnFromPool(VfxType type, Vector3 position, Quaternion rotation)
        {
            if (type == VfxType.None || !_poolMap.ContainsKey(type)) return;

            // 1. Get object (Auto-Expands if needed)
            Transform item = _poolMap[type].Get();

            // 2. Position it
            item.SetPositionAndRotation(position, rotation);

            // 3. Configure Auto-Return
            // We rely on the 'AutoReturnToPool' script on the prefab to handle the recycling.
            if (item.TryGetComponent(out AutoReturnToPool returner))
            {
              returner.Type = type;
            }
            else
            {
              Debug.LogWarning($"VFX Prefab '{type}' is missing the 'AutoReturnToPool' component!");
            }
        }

        /// <summary>
        /// Returns an object to its specific pool. Called by AutoReturnToPool.cs.
        /// </summary>
        public void Return(Transform item, VfxType type)
        {
          if (_poolMap.TryGetValue(type, out var pool))
          {
            pool.Return(item);
          }
        }
    }
}