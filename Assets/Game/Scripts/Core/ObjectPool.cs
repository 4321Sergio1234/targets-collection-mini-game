using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
  public class ObjectPool<T> where T : Component
  {
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly Stack<T> _pool = new Stack<T>();

    public ObjectPool(T prefab, Transform parent, int initialCapacity)
    {
      _prefab = prefab;
      _parent = parent;

      for (int i = 0; i < initialCapacity; i++)
      {
        CreateNew();
      }
    }

    public T Get()
    {
      T item;
      
      if (_pool.Count > 0)
      {
        item = _pool.Pop();
      }
      else
      {
        item = CreateNew();
      }

      item.gameObject.SetActive(true);
      return item;
    }

    public void Return(T item)
    {
      item.gameObject.SetActive(false);
      _pool.Push(item);
    }

    private T CreateNew()
    {
      T instance = Object.Instantiate(_prefab, _parent);
      instance.gameObject.SetActive(false);
      return instance;
    }
  }
}