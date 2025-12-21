using UnityEngine;
using Game.Core.Interfaces;
using Game.Player;
using System;
using Game.Core.UI;
using Game.Core.VFX;
using Game.Core.SFX;

namespace Game.Content.Items
{
  /// <summary>
  /// Abstract base class for all collectable entities.
  /// <para>
  /// Implements the <b>Template Method Pattern</b> via <see cref="Collect"/>:
  /// 1. Plays Audio/VFX.
  /// 2. Applies specific effect (abstract).
  /// 3. Disables object.
  /// </para>
  /// </summary>
  public abstract class ItemBase : MonoBehaviour, ICollectable
  {
    [Header("Configuration")]
    [SerializeField] protected int scoreValue = 1;

    [Header("VFX & SFX")]
    [SerializeField] private VfxType vfxType;
    [SerializeField] private SfxType sfxType;
    
    [Header("Scene References")]
    [Tooltip("Drag the Floating Text child object here.")]
    [SerializeField] private FloatingText floatingText;
    
    /// <summary>
    /// Public read-only access to the item's score value.
    /// </summary>
    public int ScoreValue => scoreValue;

    /// <summary>
    /// Event fired immediately after the item logic is processed.
    /// </summary>
    public event Action<ItemBase> OnCollected;

    private void Start()
    {
      if (floatingText == null)
      {
        Debug.LogWarning($"FloatingText is missing on {gameObject.name}! Please assign it.");
        return;
      }

      floatingText.SetText(scoreValue.ToString());
    }

    /// <summary>
    /// Triggered by the PlayerController. Orchestrates the collection sequence.
    /// </summary>
    /// <param name="player">The player instance picking up the item.</param>
    public void Collect(PlayerController player)
    {
      // 1. Audio Feedback
      if (SfxPool.Instance != null)
      {
        SfxPool.Instance.PlaySfx(sfxType, transform.position);
      }

      // 2. Visual Feedback
      if (VfxPool.Instance != null)
      {
        VfxPool.Instance.SpawnFromPool(vfxType, transform.position, Quaternion.identity);
      }

      // 3. Logic (Template Method Hook)
      ApplyEffect(player);

      // 4. Notification
      OnCollected?.Invoke(this);
      
      // 5. Cleanup
      gameObject.SetActive(false);
    }

    /// <summary>
    /// Abstract hook for specific item behavior (e.g., Speed Boost, Size Change).
    /// </summary>
    protected abstract void ApplyEffect(PlayerController player);
  }
}