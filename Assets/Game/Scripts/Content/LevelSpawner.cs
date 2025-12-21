using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Data;
using Game.Content.Items;
using Game.Core;

namespace Game.Content
{
  /// <summary>
  /// Manages the spawning, placement, and lifecycle of level entities.
  /// </summary>
  public class LevelSpawner : MonoBehaviour
  {
    [Header("Dependencies")]
    [SerializeField] private GameConfig config;
    [SerializeField] private Transform container;

    /// <summary>
    /// Fired when an item is collected. Parameter is the score value.
    /// </summary>
    public event Action<int> OnItemRemoved;

    private Dictionary<Type, ObjectPool<ItemBase>> _poolMap;
    
    // Helper list to easily select random pools for spawning
    private List<ObjectPool<ItemBase>> _poolList;
    
    private int _activeCount;

    /// <summary>
    /// Current number of items active in the scene.
    /// </summary>
    public int ActiveCount => _activeCount; 

    public void Initialize(GameConfig gameConfig)
    {
      config = gameConfig;
      
      // Initialize collections
      _poolMap = new Dictionary<Type, ObjectPool<ItemBase>>();
      _poolList = new List<ObjectPool<ItemBase>>();

      // clear previous items if any (for restart)
      ClearLevel();

      // Setup Pools based on Config
      // 1. Setup Yellow Pool
      RegisterPool(config.YellowItemPrefab);
      
      // 2. Setup Blue Pool
      RegisterPool(config.BlueItemPrefab);
    }

    private void RegisterPool(GameObject prefab)
    {
      if (prefab == null) return;

      ItemBase itemScript = prefab.GetComponent<ItemBase>();
      if (itemScript == null)
      {
          Debug.LogError($"Prefab {prefab.name} does not have an ItemBase component!");
          return;
      }

      // Create the pool
      var pool = new ObjectPool<ItemBase>(itemScript, container, config.TargetCount);
      
      // Map the TYPE to the POOL
      Type type = itemScript.GetType();
      
      if (!_poolMap.ContainsKey(type))
      {
        _poolMap.Add(type, pool);
        _poolList.Add(pool); // Add to list for random selection
      }
    }

    public void SpawnLevel()
    {
      for (int i = 0; i < config.TargetCount; i++)
      {
        SpawnSingleItem();
      }
    }

    private void SpawnSingleItem()
    {
      if (_poolList.Count == 0) return;

      // 1. Determine which item to spawn based on chance
      bool spawnBlue = UnityEngine.Random.value < config.BlueItemChance;
      
      // Safe fallback: if we requested Blue but only have 1 pool, use index 0
      int poolIndex = (spawnBlue && _poolList.Count > 1) ? 1 : 0;
      
      ObjectPool<ItemBase> selectedPool = _poolList[poolIndex];

      // 2. Get from Pool
      ItemBase item = selectedPool.Get();
      _activeCount++;

      // 3. Setup Events (Prevent double subscription)
      item.OnCollected -= HandleItemCollected;
      item.OnCollected += HandleItemCollected;

      // 4. Position Logic
      float randomX = UnityEngine.Random.Range(-config.SpawnAreaSize.x / 2, config.SpawnAreaSize.x / 2);
      float randomZ = UnityEngine.Random.Range(-config.SpawnAreaSize.y / 2, config.SpawnAreaSize.y / 2);
      item.transform.position = new Vector3(randomX, 0.5f, randomZ);
    }

    /// <summary>
    /// Callback when item is collected. Returns item to its specific pool.
    /// </summary>
    private void HandleItemCollected(ItemBase item)
    {
      Type itemType = item.GetType();

      if (_poolMap.TryGetValue(itemType, out var pool))
      {
        // Unsubscribe to ensure clean state in the pool
        item.OnCollected -= HandleItemCollected;
        
        // Return to the specific pool responsible for this type
        pool.Return(item);
      }
      else
      {
        Debug.LogError($"No pool found for item type: {itemType.Name}");
        Destroy(item.gameObject); // Fallback
      }

      _activeCount--;
      
      OnItemRemoved?.Invoke(item.ScoreValue); 
    }

    private void ClearLevel()
    {
      _activeCount = 0;
    }
  }
}