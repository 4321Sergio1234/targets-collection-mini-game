using UnityEngine;
using Game.Player;

namespace Game.Content.Items
{
    public class ItemSpeedBoost : ItemBase
    {
        [Header("Settings")]
        [SerializeField] private float speedMultiplier = 2f;
        [SerializeField] private float duration = 10f;

        protected override void ApplyEffect(PlayerController player)
        {
            player.ApplyTemporaryEffect(speedMultiplier, 1f, duration);
        }
    }
}