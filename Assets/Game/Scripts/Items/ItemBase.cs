using UnityEngine;
using Game.Core.Interfaces;
using Game.Player;
using System;
using Game.Core.UI;
using Game.Core.VFX;
using Game.Core.SFX;

namespace Game.Content.Items
{
  public abstract class ItemBase : MonoBehaviour, ICollectable
  {
    [SerializeField] protected int scoreValue = 1;

    [Header("VFX & SFX")]
    [SerializeField] private VfxType vfxType;
    [SerializeField] private SfxType sfxType;
    [SerializeField] private float soundVolume = 1f;
    
    [Header("Scene References")]
    [Tooltip("Drag the Floating Text child object here.")]
    [SerializeField] private FloatingText floatingText;
    public int ScoreValue => scoreValue;

    public event Action<ItemBase> OnCollected;

    private void Start()
    {
      if (floatingText == null)
      {
        Debug.LogWarning($"FloatingText is missing on {gameObject.name}!");
        return;
      }

      floatingText.SetText(scoreValue.ToString());
    }

    public void Collect(PlayerController player)
    {
      if (SfxPool.Instance != null)
      {
        SfxPool.Instance.PlaySfx(sfxType, transform.position);
      }

      if (VfxPool.Instance != null)
      {
        VfxPool.Instance.SpawnFromPool(vfxType, transform.position, Quaternion.identity);
      }

      ApplyEffect(player);

      OnCollected?.Invoke(this);
            
      gameObject.SetActive(false);
    }

    protected abstract void ApplyEffect(PlayerController player);
  }
}
