using UnityEngine;

namespace Game.Core
{
  /// <summary>
  /// Controls the camera to follow a target (Player) with a smooth damping effect.
  /// <para>
  /// Uses <see cref="Vector3.Lerp"/> for smoothing.
  /// Fixes centering issues by allowing manual Offset configuration in the Inspector.
  /// </para>
  /// </summary>
  public class CameraFollow : MonoBehaviour
  {
    [Header("Targeting")]
    [Tooltip("The Transform to follow (usually the Player).")]
    [SerializeField] private Transform target;

    [Header("Settings")]
    [Tooltip("How fast the camera catches up. Lower value = smoother/slower.")]
    [SerializeField] private float smoothSpeed = 0.125f;

    [Tooltip("The fixed position of the camera relative to the target.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 10f, -8f);

    private void LateUpdate()
    {
      if (target == null) return;

      // Calculate where the camera *wants* to be
      Vector3 desiredPosition = target.position + offset;

      // Smoothly interpolate between current position and desired position
      Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

      transform.position = smoothedPosition;
    }

    /// <summary>
    /// Editor Helper: Automatically calculates the offset based on current scene positions
    /// when you first attach the script or right-click -> Reset.
    /// </summary>
    private void Reset()
    {
      if (target != null)
      {
        offset = transform.position - target.position;
      }
    }
  }
}