using Game.Player;

namespace Game.Core.Interfaces
{
  /// <summary>
  /// Contract for any entity that triggers an effect when the player touches it.
  /// </summary>
  public interface ICollectable
  {
    void Collect(PlayerController player);
  }
}