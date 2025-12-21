using UnityEngine;
using Game.Player;

namespace Game.Content.Items
{
  /// <summary>
  /// Represents the "Blue" item type.
  /// <para>
  /// Effect: Increases Score, Increases Size (Penalty), Decreases Speed (Penalty).
  /// </para>
  /// </summary>
  public class ItemSizePenalty : ItemBase
  {
    [Header("Settings")]
    [SerializeField] private float speedMultiplier = 0.5f;
    [SerializeField] private float sizeMultiplier = 3f;
    [SerializeField] private float duration = 10f;

    private void Awake()
    {
      scoreValue = 2;
    }

    protected override void ApplyEffect(PlayerController player)
    {
      player.ApplyTemporaryEffect(speedMultiplier, sizeMultiplier, duration);
    }
  }
}