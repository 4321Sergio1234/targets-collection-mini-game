using UnityEngine;
using Game.Player;

namespace Game.Content.Items
{
  /// <summary>
  /// Represents the "Yellow" item type.
  /// <para>
  /// Effect: Increases player speed for a duration.
  /// </para>
  /// </summary>
  public class ItemSpeedBoost : ItemBase
  {
    [Header("Settings")]
    [SerializeField] private float speedMultiplier = 2f;
    [SerializeField] private float duration = 10f;

    protected override void ApplyEffect(PlayerController player)
    {
      player.ApplyTemporaryEffect(speedMultiplier, 1f, duration);
    }
  }
}