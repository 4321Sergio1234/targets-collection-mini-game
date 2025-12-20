using UnityEngine;
using Game.Core.Interfaces;
using Game.Player;
using System;

namespace Game.Content.Items
{
  public abstract class ItemBase : MonoBehaviour, ICollectable
  {
    [SerializeField] protected int scoreValue = 1;

    public int ScoreValue => scoreValue;

    public event Action<ItemBase> OnCollected;

    public void Collect(PlayerController player)
    {
      ApplyEffect(player);

      Debug.Log($"Collected! Score +{scoreValue}");

      OnCollected?.Invoke(this);
            
      gameObject.SetActive(false);
    }

    protected abstract void ApplyEffect(PlayerController player);
  }
}
