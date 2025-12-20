using UnityEngine;
using Game.Core.Interfaces;
using Game.Player;
using System;
using Game.Core.UI;

namespace Game.Content.Items
{
  public abstract class ItemBase : MonoBehaviour, ICollectable
  {
    [SerializeField] protected int scoreValue = 1;
    
    [Header("Scene References")]
    [Tooltip("Drag the Floating Text child object here.")]
    [SerializeField] private FloatingText floatingText;
    public int ScoreValue => scoreValue;

    public event Action<ItemBase> OnCollected;

    private void Start()
    {
      if (floatingText == null)
      {
        Debug.LogWarning($"FloatingText is missing on {gameObject.name}!");
        return;
      }

      floatingText.SetText(scoreValue.ToString());
    }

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
