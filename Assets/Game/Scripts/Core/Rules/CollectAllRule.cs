using UnityEngine;

namespace Game.Core.Rules
{
  [CreateAssetMenu(fileName = "Rule_CollectAll", menuName = "Rules/Collect All")]
  public class CollectAllRule : WinConditionSO
  {
    /// <summary>
    /// A specific Win Condition Strategy: The player wins when 0 items remain.
    /// </summary>
    public override bool IsLevelComplete(int activeItemsRemaining, float timeElapsed)
    {
      return activeItemsRemaining <= 0;
    }
  }
}