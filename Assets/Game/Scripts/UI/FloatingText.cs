using UnityEngine;
using TMPro;

namespace Game.Core.UI
{
  public class FloatingText : MonoBehaviour
  {
    [SerializeField] private TextMeshPro textMesh;

    public void SetText(string text)
    {
      if (textMesh != null) textMesh.text = text;
    }

    private void LateUpdate()
    {
      if (Camera.main != null)
      {
        transform.rotation = Camera.main.transform.rotation;
      }
    }
  }
}