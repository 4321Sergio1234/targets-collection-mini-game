using UnityEngine;

namespace Game.Core.Interfaces
{
  /// <summary>
  /// Contract for entities that can move and change physical properties.
  /// <para>
  /// Used to decouple the Input System from the specific Player Controller implementation.
  /// </para>
  /// </summary>
  public interface IMovable
  {
    void Move(Vector2 direction);
    void SetSpeed(float speed);
    void SetSize(float factor);
  }
}
