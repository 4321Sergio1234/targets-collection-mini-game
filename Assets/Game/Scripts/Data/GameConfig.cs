using Game.Core.Rules;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Level Settings")]
        public int TargetCount = 5;
        public Vector2 SpawnAreaSize = new Vector2(8, 8);

        [Header("Rules")]
        [Tooltip("Drag a Strategy Asset here to define how the level ends.")]
        public WinConditionSO WinCondition;

        [Header("Prefabs")]
        public GameObject YellowItemPrefab;
        public GameObject BlueItemPrefab;
        
        [Header("Probabilities")]
        [Range(0, 1)] public float BlueItemChance = 0.3f;

        [Header("Player Stats")]
        public float DefaultMoveSpeed = 5f;
        public float DefaultSize = 1f;
        public float SpeedBoostDuration = 10f;
    }
}