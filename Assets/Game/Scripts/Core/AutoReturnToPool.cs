using UnityEngine;
using Game.Core.VFX;

namespace Game.Core
{
  /// <summary>
  /// A bridge component that returns this object to the VfxPool after a delay.
  /// <para>
  /// Attach this to any VFX prefab (particles, debris) that should be recycled.
  /// The <see cref="VfxPool"/> will automatically assign the <see cref="Type"/> when spawning.
  /// </para>
  /// </summary>
  public class AutoReturnToPool : MonoBehaviour
  {
    [Tooltip("How long to wait before returning to the pool.")]
    [SerializeField] private float delay = 2f;
    
    /// <summary>
    /// The VfxType this object belongs to. 
    /// <br/><b>Assigned automatically by the VfxPool during spawn.</b>
    /// </summary>
    public VfxType Type { get; set; } 

    private void OnEnable()
    {
      // Start the timer every time the object is activated from the pool
      Invoke(nameof(ReturnSelf), delay);
    }

    private void ReturnSelf()
    {
      // Safety Check: If the game is shutting down, the Singleton might be null.
      if (VfxPool.Instance == null) return;

      // Handshake: "Here is my transform, and here is the queue I belong to."
      VfxPool.Instance.Return(transform, Type);
    }

    private void OnDisable()
    {
      // Stop the timer if the object is manually disabled before the time is up
      CancelInvoke();
    }
  }
}