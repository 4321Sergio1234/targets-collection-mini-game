using UnityEngine;

namespace Game.Core.Interfaces
{
  public interface IMovable
  {
    void Move(Vector2 direction);
    void SetSpeed(float speed);
    void SetSize(float factor);
  }
}
