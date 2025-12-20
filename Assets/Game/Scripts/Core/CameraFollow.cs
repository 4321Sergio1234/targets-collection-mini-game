using UnityEngine;

namespace Game.Core
{
  public class CameraFollow : MonoBehaviour
  {
    [Header("Targeting")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 0.125f;

    private Vector3 _offset;

    private void Start()
    {
      if (target == null)
      {
          Debug.LogError("[CameraFollow] Target is missing! Assign the Player.");
          enabled = false;
          return;
      }

      _offset = transform.position - target.position;
    }

    private void LateUpdate()
    {
      if (target == null) return;

      Vector3 desiredPosition = target.position + _offset;

      Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

      transform.position = smoothedPosition;
    }
  }
}