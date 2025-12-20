using UnityEngine;
using Game.Data;
using Game.Content;
using Game.Player;

namespace Game.Core
{
  public class GameSession : MonoBehaviour
  {
    [Header("Configuration")]
    [SerializeField] private GameConfig currentConfig;

    [Header("Scene References")]
    [SerializeField] private LevelSpawner spawner;
    [SerializeField] private PlayerController player;

    private float _timeElapsed;
    private int _currentScore;
    private bool _isGameActive;

    private void Start()
    {
      StartGame();
    }

    private void StartGame()
    {
      _isGameActive = true;
      _timeElapsed = 0;
      _currentScore = 0;

      player.Initialize(currentConfig);

      spawner.Initialize(currentConfig);
      spawner.SpawnLevel();
      
      spawner.OnItemRemoved += HandleItemRemoved;
    }

    private void OnDestroy()
    {
      if (spawner != null) spawner.OnItemRemoved -= HandleItemRemoved;
    }

    private void Update()
    {
      if (!_isGameActive) return;
      _timeElapsed += Time.deltaTime;
    }

    private void HandleItemRemoved(int score)
    {
      _currentScore += score;
      Debug.Log($"Score Update: {_currentScore}");

      if (currentConfig.WinCondition.IsLevelComplete(spawner.ActiveCount, _timeElapsed))
      {
        EndGame();
      }
    }

    private void EndGame()
    {
      _isGameActive = false;
      Debug.Log($"<color=green>LEVEL COMPLETED!</color>");
      Debug.Log($"Final Score: {_currentScore}");
      Debug.Log($"Time: {_timeElapsed:F2}s");
      
      // TODO: Show Win UI here
    }
    
    public void AddScore(int amount)
    {
      _currentScore += amount;
      Debug.Log($"Score: {_currentScore}");
    }
  }
}