using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace Game.Core.UI
{
  /// <summary>
  /// Manages the UI flow, switching between Start, HUD, and Win screens.
  /// <para>
  /// Handles both Screen-Space UI (Canvas) and updates references to World-Space UI (FloatingText).
  /// </para>
  /// </summary>
  public class GameUI : MonoBehaviour
  {
    [Header("Screens")]
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject hudScreen;
    [SerializeField] private GameObject winScreen;

    [Header("External Controls")]
    [SerializeField] private GameObject joystickCanvas;

    [Header("Components")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private TextMeshProUGUI scoreLabel;
    [SerializeField] private TextMeshProUGUI winStatsLabel;
    [SerializeField] private FloatingText playerFloatingScore;

    /// <summary>
    /// Event fired when the player clicks the Start button.
    /// </summary>
    public System.Action OnStartClicked;

    /// <summary>
    /// Sets up initial state and button listeners.
    /// </summary>
    public void Initialize()
    {
      startScreen.SetActive(true);
      hudScreen.SetActive(false);
      winScreen.SetActive(false);

      startButton.onClick.AddListener(() => OnStartClicked?.Invoke());
      restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));

      ToggleControls(false);
    }

    /// <summary>
    /// Connects the UI Manager to the Player's floating text component.
    /// </summary>
    public void AssignPlayerText(FloatingText textComponent)
    {
      playerFloatingScore = textComponent;
      
      if (playerFloatingScore != null)
      {
        playerFloatingScore.SetText("0");
      }
    }

    public void ShowHUD()
    {
      startScreen.SetActive(false);
      hudScreen.SetActive(true);
      UpdateScore(0);
      ToggleControls(true);
    }

    public void UpdateScore(int currentScore)
    {
      scoreLabel.text = $"Score: {currentScore}";
      
      if (playerFloatingScore != null)
      {
        playerFloatingScore.SetText($"{currentScore}");
      }
    }

    /// <summary>
    /// Helper to toggle the Joystick canvas safely.
    /// </summary>
    private void ToggleControls(bool isActive)
    {
        if (joystickCanvas != null)
        {
            joystickCanvas.SetActive(isActive);
        }
    }

    public void ShowWinScreen(int finalScore, float time)
    {
      hudScreen.SetActive(false);
      winScreen.SetActive(true);
      ToggleControls(false);

      winStatsLabel.text = $"Score: {finalScore}\nTime: {time:F2}s";
    }
  }
}