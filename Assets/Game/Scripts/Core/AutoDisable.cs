using UnityEngine;

namespace Game.Core
{
  public class AutoDisable : MonoBehaviour
  {
    [SerializeField] private float delay = 2f;

    private void OnEnable()
    {
      Invoke(nameof(TurnOff), delay);
    }

    private void TurnOff()
    {
      gameObject.SetActive(false);
    }
    
    private void OnDisable()
    {
      CancelInvoke();
    }
  }
}