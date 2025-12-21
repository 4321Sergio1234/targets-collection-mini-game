using UnityEngine;

namespace Game.Core.Visuals
{
  /// <summary>
  /// Forces the object to face the camera at all times.
  /// <para>
  /// Optimized to use Rotation Copying rather than Forward Vector calculation.
  /// </para>
  /// </summary>
  public class Billboard : MonoBehaviour
  {
    private Transform _mainCameraTransform;

    private void Awake()
    {
      if (Camera.main != null) 
      {
        _mainCameraTransform = Camera.main.transform;
      }
    }

    private void LateUpdate()
    {
      if (_mainCameraTransform == null) return;

      transform.rotation = _mainCameraTransform.rotation;
    }
  }
}