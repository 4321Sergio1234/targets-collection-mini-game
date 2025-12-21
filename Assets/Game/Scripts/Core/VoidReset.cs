using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
  /// <summary>
  /// Reloads the current scene if the player enters the trigger.
  /// <para>
  /// Place this object below the level geometry to handle "falling off the map".
  /// </para>
  /// </summary>
  public class VoidReset : MonoBehaviour
  {
    [Tooltip("The tag required to trigger the reset.")]
    [SerializeField] private string targetTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
      if (other.CompareTag(targetTag))
      {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
      }
    }
  }
}