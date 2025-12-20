using UnityEngine;
using Game.Core.Interfaces;
using Game.Data;
using Game.Core.UI;

namespace Game.Player
{
  [RequireComponent(typeof(Rigidbody))]
  public class PlayerController : MonoBehaviour, IMovable
  {
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Scene References")]
    [Tooltip("Drag the Floating Text child object here.")]
    [SerializeField] private FloatingText floatingScoreText;

    public FloatingText FloatingScoreText => floatingScoreText;
    
    private float _moveSpeed; 
    private float _baseMoveSpeed;
    private float _baseSize;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private InputSystem_Actions _controls;
    private Transform _cameraTransform;
    private Coroutine _activeEffectCoroutine;

    public void Initialize(GameConfig config)
    {
      _baseMoveSpeed = config.DefaultMoveSpeed;
      _baseSize = config.DefaultSize;

      ResetStats();
    }

    private void ResetStats()
    {
      SetSpeed(_baseMoveSpeed);
      SetSize(_baseSize);
    }

    private void Awake()
    {
      _rb = GetComponent<Rigidbody>();
      _controls = new InputSystem_Actions();
      if (Camera.main != null) _cameraTransform = Camera.main.transform;
      _rb.useGravity = true;
      _rb.constraints = RigidbodyConstraints.FreezeRotation; 
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();

    private void Update() => _moveInput = _controls.Player.Move.ReadValue<Vector2>();

    private void FixedUpdate() => Move(_moveInput);

    private void OnTriggerEnter(Collider other)
    {
      if (other.TryGetComponent(out ICollectable item))
      {
        item.Collect(this);
      }
    }

    public void Move(Vector2 direction)
    {
      if (direction.sqrMagnitude < 0.01f || _cameraTransform == null) return;

      Vector3 forward = _cameraTransform.forward;
      Vector3 right = _cameraTransform.right;
      forward.y = 0; right.y = 0;
      forward.Normalize(); right.Normalize();

      Vector3 moveDir = (forward * direction.y + right * direction.x).normalized;
      Vector3 targetPosition = _rb.position + moveDir * _moveSpeed * Time.fixedDeltaTime;
      
      _rb.MovePosition(targetPosition);

      Quaternion targetRotation = Quaternion.LookRotation(moveDir);
      _rb.rotation = Quaternion.Slerp(_rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

    public void SetSpeed(float speed) => _moveSpeed = speed;
    public void SetSize(float factor) => transform.localScale = Vector3.one * factor;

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