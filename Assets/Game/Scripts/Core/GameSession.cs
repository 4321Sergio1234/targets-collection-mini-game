using UnityEngine;
using Game.Data;
using Game.Content;
using Game.Player;
using Game.Core.UI;

namespace Game.Core
{
  public class GameSession : MonoBehaviour
  {
    [Header("Dependencies")]
    [SerializeField] private GameConfig currentConfig;
    [SerializeField] private LevelSpawner spawner;
    [SerializeField] private PlayerController player;
    [SerializeField] private GameUI gameUI;

    private float _timeElapsed;
    private int _currentScore;
    private bool _isGameActive = false;

    private void Start()
    {
      player.enabled = false; 

      gameUI.Initialize();
      gameUI.OnStartClicked += HandleStartGame;
      
      if (player.FloatingScoreText != null)
      {
        gameUI.AssignPlayerText(player.FloatingScoreText);
      }
      else
      {
        Debug.LogError("Player is missing FloatingText reference!");
      }
    }

    private void HandleStartGame()
    {
      _isGameActive = true;
      _timeElapsed = 0;
      _currentScore = 0;

      player.Initialize(currentConfig);
      player.enabled = true;

      spawner.Initialize(currentConfig);
      spawner.SpawnLevel();
      spawner.OnItemRemoved += HandleItemRemoved;

      gameUI.ShowHUD();
    }

    private void Update()
    {
      if (!_isGameActive) return;
      _timeElapsed += Time.deltaTime;
    }

    private void HandleItemRemoved(int score)
    {
      _currentScore += score;
      
      gameUI.UpdateScore(_currentScore);

      if (currentConfig.WinCondition.IsLevelComplete(spawner.ActiveCount, _timeElapsed))
      {
        EndGame();
      }
    }

    private void EndGame()
    {
      _isGameActive = false;
      player.enabled = false;
      gameUI.ShowWinScreen(_currentScore, _timeElapsed);

      Debug.Log($"Total time: {_timeElapsed:F2}s");
      Debug.Log($"Total score: {_currentScore}");
    }
    
    private void OnDestroy()
    {
      if (spawner != null) spawner.OnItemRemoved -= HandleItemRemoved;
      if (gameUI != null) gameUI.OnStartClicked -= HandleStartGame;
    }
  }
}