using UnityEngine;
using Game.Core.Interfaces;
using Game.Data;
using Game.Core.UI;

namespace Game.Player
{
  /// <summary>
  /// Handles physics-based player movement relative to the camera view.
  /// <para>
  /// Implements <see cref="IMovable"/> for dependency injection compatibility.
  /// Uses <see cref="Rigidbody"/> velocity for smooth physics interactions.
  /// </para>
  /// </summary>
  [RequireComponent(typeof(Rigidbody))]
  public class PlayerController : MonoBehaviour, IMovable
  {
    [Header("Settings")]
    [Tooltip("How fast the character turns to face the movement direction.")]
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Scene References")]
    [Tooltip("Reference to the world-space UI component for score feedback.")]
    [SerializeField] private FloatingText floatingScoreText;

    /// <summary>
    /// Public accessor for the UI system to spawn text on this player.
    /// </summary>
    public FloatingText FloatingScoreText => floatingScoreText;
    
    private float _currentMoveSpeed; 
    private float _baseMoveSpeed;
    private float _baseSize;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private InputSystem_Actions _controls;
    private Transform _cameraTransform;
    private Coroutine _activeEffectCoroutine;

    /// <summary>
    /// Dependencies injection method to set up initial stats from GameConfig.
    /// </summary>
    /// <param name="config">The ScriptableObject containing game balance data.</param>
    public void Initialize(GameConfig config)
    {
      _baseMoveSpeed = config.DefaultMoveSpeed;
      _baseSize = config.DefaultSize;

      ResetStats();
    }

    /// <summary>
    /// Restores player speed and size to default values defined in GameConfig.
    /// </summary>
    private void ResetStats()
    {
      SetSpeed(_baseMoveSpeed);
      SetSize(_baseSize);
    }

    private void Awake()
    {
      _rb = GetComponent<Rigidbody>();
      _controls = new InputSystem_Actions();
      
      // Cache camera transform for direction calculations
      if (Camera.main != null) _cameraTransform = Camera.main.transform;
      
      // Ensure gravity works but rotation is controlled by script only
      _rb.useGravity = true;
      _rb.constraints = RigidbodyConstraints.FreezeRotation; 
      
      // OPTIMIZATION: Ensure Physics Interpolation is enabled for smooth rendering
      _rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();

    private void Update()
    {
      // Read input in Update (Responsive)
      _moveInput = _controls.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
      // Apply physics in FixedUpdate (Stable)
      Move(_moveInput);
    }

    private void OnTriggerEnter(Collider other)
    {
      // Dependency Inversion: We don't ask "Is this a Coin?". We ask "Is this Collectable?"
      if (other.TryGetComponent(out ICollectable item))
      {
        item.Collect(this);
      }
    }

    /// <summary>
    /// Calculates movement direction based on Camera angle and applies Physics Velocity.
    /// </summary>
    /// <param name="direction">Input vector from Joystick/Keyboard.</param>
    public void Move(Vector2 direction)
    {
      if (_cameraTransform == null) return;

      // 1. Handle Deadzone (prevents drift)
      if (direction.sqrMagnitude < 0.01f)
      {
        // Stop horizontal movement, preserve gravity (Y velocity)
        _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
        return;
      }

      // 2. Calculate Camera-Relative Direction
      // We flatten vectors to ensure movement stays on the ground plane
      Vector3 forward = _cameraTransform.forward;
      Vector3 right = _cameraTransform.right;
      forward.y = 0; 
      right.y = 0;
      forward.Normalize(); 
      right.Normalize();

      Vector3 moveDir = (forward * direction.y + right * direction.x).normalized;

      // 3. Apply Velocity (Fixes "Wiggle" #1)
      // We set velocity directly instead of MovePosition to play nicer with physics collisions.
      Vector3 targetVelocity = moveDir * _currentMoveSpeed;
      
      // Important: Preserve the existing Y velocity so gravity still works
      _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);

      // 4. Apply Rotation (Fixes "Wiggle" #2)
      // We use MoveRotation instead of "transform.rotation =" to respect interpolation.
      Quaternion targetRotation = Quaternion.LookRotation(moveDir);
      Quaternion smoothedRotation = Quaternion.Slerp(_rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
      
      _rb.MoveRotation(smoothedRotation);
    }

    public void SetSpeed(float speed) => _currentMoveSpeed = speed;
    public void SetSize(float factor) => transform.localScale = Vector3.one * factor;

    /// <summary>
    /// Applies a temporary modifier to speed and size, resetting after a duration.
    /// Handles overriding existing effects by stopping the previous coroutine.
    /// </summary>
    public void ApplyTemporaryEffect(float speedMult, float sizeMult, float duration)
    {
      if (_activeEffectCoroutine != null) StopCoroutine(_activeEffectCoroutine);
      
      _activeEffectCoroutine = StartCoroutine(EffectRoutine(speedMult, sizeMult, duration));
    }

    private System.Collections.IEnumerator EffectRoutine(float speedMult, float sizeMult, float time)
    {
      float newSpeed = _baseMoveSpeed * speedMult;
      float newSize = _baseSize * sizeMult;

      SetSpeed(newSpeed);
      SetSize(newSize);

      yield return new WaitForSeconds(time);

      ResetStats();
      _activeEffectCoroutine = null;
    }
  }
}