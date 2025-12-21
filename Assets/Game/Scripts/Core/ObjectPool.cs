using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
  /// <summary>
  /// A generic, expandable Object Pool for Unity Components.
  /// <para>
  /// <b>Features:</b><br/>
  /// 1. <b>Auto-Expansion:</b> Creates new objects if demand exceeds capacity.<br/>
  /// 2. <b>Auto-Shrink:</b> Destroys extra objects upon return to maintain target memory usage.<br/>
  /// 3. <b>LIFO Stack:</b> Optimizes CPU cache by reusing the most recently active objects.
  /// </para>
  /// </summary>
  /// <typeparam name="T">The Component type to pool (e.g., Transform, ParticleSystem).</typeparam>
  public class ObjectPool<T> where T : Component
  {
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly int _targetSize;

    // Stack is faster than Queue for pooling (Hot Cache)
    private readonly Stack<T> _pool = new Stack<T>();

    /// <summary>
    /// Initializes the pool and pre-warms it to the target size.
    /// </summary>
    /// <param name="prefab">The prefab to instantiate.</param>
    /// <param name="parent">The transform container to keep the hierarchy clean.</param>
    /// <param name="initialSize">The target number of objects to keep in memory.</param>
    public ObjectPool(T prefab, Transform parent, int initialSize)
    {
      _prefab = prefab;
      _parent = parent;
      _targetSize = initialSize;

      for (int i = 0; i < initialSize; i++)
      {
        T instance = CreateNew();
        _pool.Push(instance);
      }
    }

    /// <summary>
    /// Retrieves an object from the pool. Creates a new one if the pool is empty.
    /// </summary>
    public T Get()
    {
      T item;

      if (_pool.Count > 0)
      {
        item = _pool.Pop();
      }
      else
      {
        // Auto-Expand: The pool is empty, but we need an object NOW.
        // We create a temporary surplus object.
        item = CreateNew();
      }

      item.gameObject.SetActive(true);
      return item;
    }

    /// <summary>
    /// Returns an object to the pool.
    /// <para>
    /// <b>Auto-Shrink Logic:</b> If the pool is already full (at target size), 
    /// the returned object is destroyed instead of stored. 
    /// This ensures memory usage drops back down after a busy scene.
    /// </para>
    /// </summary>
    public void Return(T item)
    {
      item.gameObject.SetActive(false);

      // Auto-Shrink Check
      if (_pool.Count >= _targetSize)
      {
        Object.Destroy(item.gameObject);
      }
      else
      {
        _pool.Push(item);
      }
    }

    private T CreateNew()
    {
      T instance = Object.Instantiate(_prefab, _parent);
      instance.gameObject.SetActive(false);
      return instance;
    }
  }
}