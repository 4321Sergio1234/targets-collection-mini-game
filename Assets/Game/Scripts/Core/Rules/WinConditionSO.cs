using UnityEngine;

namespace Game.Core.Rules
{
  public abstract class WinConditionSO : ScriptableObject
  {
    /// <summary>
    /// Determines if the level is finished based on current state.
    /// </summary>
    /// <param name="activeItemsRemaining">How many items are currently on the field.</param>
    /// <param name="timeElapsed">How long the game has been running.</param>
    /// <returns>True if the player has won.</returns>
    public abstract bool IsLevelComplete(int activeItemsRemaining, float timeElapsed);
  }
}