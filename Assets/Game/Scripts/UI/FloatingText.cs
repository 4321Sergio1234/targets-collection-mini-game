using UnityEngine;
using TMPro;

namespace Game.Core.UI
{
  /// <summary>
  /// Manages the text content of a world-space UI element.
  /// <para>
  /// <b>Architecture Note:</b> Rotation logic has been removed to adhere to SRP.
  /// This component now requires <see cref="Visuals.Billboard"/> to face the camera.
  /// </para>
  /// </summary>
  // Enforce dependency: This script needs a Billboard component to work visually
  [RequireComponent(typeof(Visuals.Billboard))] 
  public class FloatingText : MonoBehaviour
  {
    [Tooltip("Reference to the TextMeshPro component.")]
    [SerializeField] private TextMeshPro textMesh;

    /// <summary>
    /// Updates the text content.
    /// </summary>
    /// <param name="text">The string to display.</param>
    public void SetText(string text)
    {
      if (textMesh != null) 
      {
        textMesh.text = text;
      }
      else
      {
        Debug.LogWarning($"[FloatingText] TextMeshPro is missing on {gameObject.name}");
      }
    }
  }
}