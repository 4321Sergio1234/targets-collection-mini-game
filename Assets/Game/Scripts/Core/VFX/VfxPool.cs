using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.VFX
{
  public class VfxPool : MonoBehaviour
  {
    public static VfxPool Instance { get; private set; }

    [System.Serializable]
    public class PoolItem
    {
      public VfxType type;
      public GameObject prefab;
      public int size = 20;
    }

    [SerializeField] private List<PoolItem> pools;

    private Dictionary<VfxType, Queue<GameObject>> _poolDictionary;
    private Dictionary<VfxType, GameObject> _prefabBackup;

    private void Awake()
    {
      Instance = this;
      InitializePools();
    }

    private void InitializePools()
    {
      _poolDictionary = new Dictionary<VfxType, Queue<GameObject>>();
      _prefabBackup = new Dictionary<VfxType, GameObject>();

      foreach (var item in pools)
      {
        if (item.type == VfxType.None) continue;

        if (!_prefabBackup.ContainsKey(item.type))
        {
          _prefabBackup.Add(item.type, item.prefab);
        }

        Queue<GameObject> objectPool = new Queue<GameObject>();
        for (int i = 0; i < item.size; i++)
        {
          GameObject obj = CreateNewObject(item.prefab);
          objectPool.Enqueue(obj);
        }

        if (!_poolDictionary.ContainsKey(item.type))
        {
          _poolDictionary.Add(item.type, objectPool);
        }
      }
    }

    private GameObject CreateNewObject(GameObject prefab)
    {
      GameObject obj = Instantiate(prefab, transform);
      obj.SetActive(false);
      return obj;
    }

    public void SpawnFromPool(VfxType type, Vector3 position, Quaternion rotation)
    {
      if (type == VfxType.None) return;

      if (!_poolDictionary.ContainsKey(type))
      {
        Debug.LogWarning($"Pool for VfxType '{type}' missing.");
        return;
      }

      Queue<GameObject> queue = _poolDictionary[type];

      if (queue.Count == 0)
      {
        if (_prefabBackup.ContainsKey(type))
        {
          GameObject newObj = CreateNewObject(_prefabBackup[type]);
          queue.Enqueue(newObj);
        }
        else
        {
          Debug.LogError("Queue empty and no prefab backup found!");
          return;
        }
      }

      GameObject objectToSpawn = queue.Dequeue();

      objectToSpawn.SetActive(true);
      objectToSpawn.transform.position = position;
      objectToSpawn.transform.rotation = rotation;

      queue.Enqueue(objectToSpawn);
    }
  }
}