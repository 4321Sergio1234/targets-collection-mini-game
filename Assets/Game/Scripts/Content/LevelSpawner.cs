using System;
using UnityEngine;
using Game.Data;
using Game.Content.Items;
using Game.Core;

namespace Game.Content
{
  public class LevelSpawner : MonoBehaviour
  {
    [Header("Dependencies")]
    [SerializeField] private GameConfig config;
    [SerializeField] private Transform container;

    public event Action<int> OnItemRemoved;

    private ObjectPool<ItemBase> _yellowPool;
    private ObjectPool<ItemBase> _bluePool;
    private int _activeCount;

    public int ActiveCount => _activeCount; 

    public void Initialize(GameConfig gameConfig)
    {
      config = gameConfig;
      
      ItemBase yellowScript = config.YellowItemPrefab.GetComponent<ItemBase>();
      ItemBase blueScript = config.BlueItemPrefab.GetComponent<ItemBase>();

      _yellowPool = new ObjectPool<ItemBase>(yellowScript, container, config.TargetCount);
      _bluePool = new ObjectPool<ItemBase>(blueScript, container, config.TargetCount);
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
      bool spawnBlue = UnityEngine.Random.value < config.BlueItemChance;
      var selectedPool = spawnBlue ? _bluePool : _yellowPool;

      ItemBase item = selectedPool.Get();
      _activeCount++;

      item.OnCollected -= HandleItemCollected;
      item.OnCollected += HandleItemCollected;

      float randomX = UnityEngine.Random.Range(-config.SpawnAreaSize.x / 2, config.SpawnAreaSize.x / 2);
      float randomZ = UnityEngine.Random.Range(-config.SpawnAreaSize.y / 2, config.SpawnAreaSize.y / 2);
      item.transform.position = new Vector3(randomX, 0.5f, randomZ);
    }

    private void HandleItemCollected(ItemBase item)
    {
      if (item is ItemSpeedBoost) _yellowPool.Return(item);
      else if (item is ItemSizePenalty) _bluePool.Return(item);

      _activeCount--;
      
      OnItemRemoved?.Invoke(item.ScoreValue); 
    }
  }
}