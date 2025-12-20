using UnityEngine;

namespace Game.Core.Rules
{
  [CreateAssetMenu(fileName = "Rule_CollectAll", menuName = "Rules/Collect All")]
  public class CollectAllRule : WinConditionSO
  {
    public override bool IsLevelComplete(int activeItemsRemaining, float timeElapsed)
    {
      return activeItemsRemaining <= 0;
    }
  }
}