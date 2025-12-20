using UnityEngine;
using UnityEngine.InputSystem;
using Game.Core.Interfaces;

namespace Game.Player
{
  [RequireComponent(typeof(Rigidbody))] 
  public class PlayerController : MonoBehaviour, IMovable
  {
    [Header("Configuration")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private InputSystem_Actions _controls;
    private Transform _cameraTransform;

    private void Awake()
    {
      _rb = GetComponent<Rigidbody>();
      _controls = new InputSystem_Actions();
      _cameraTransform = Camera.main.transform;
      _rb.useGravity = true;
      _rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();

    private void Update()
    {
      _moveInput = _controls.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
      Move(_moveInput);
    }

    public void Move(Vector2 direction)
    {
      if (direction.sqrMagnitude < 0.01f) return;

      // 2.5D TRICK: Convert 2D Input (X,Y) into 3D World Movement (X, Z)
      // We must align movement with the Camera's perspective
      
      Vector3 forward = _cameraTransform.forward;
      Vector3 right = _cameraTransform.right;

      forward.y = 0;
      right.y = 0;
      forward.Normalize();
      right.Normalize();

      // Calculate actual direction
      Vector3 moveDir = (forward * direction.y + right * direction.x).normalized;

      // Move the Rigidbody
      Vector3 targetPosition = _rb.position + moveDir * moveSpeed * Time.fixedDeltaTime;
      _rb.MovePosition(targetPosition);

      // Rotate visual to face direction
      Quaternion targetRotation = Quaternion.LookRotation(moveDir);
      _rb.rotation = Quaternion.Slerp(_rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

    public void SetSpeed(float speed) => moveSpeed = speed;

    public void SetSize(float factor) => transform.localScale = Vector3.one * factor;
  }
}