using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace Game.Core.UI
{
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

    public System.Action OnStartClicked;

    public void Initialize()
    {
      startScreen.SetActive(true);
      hudScreen.SetActive(false);
      winScreen.SetActive(false);

      startButton.onClick.AddListener(() => OnStartClicked?.Invoke());
      restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));

      if (joystickCanvas != null){
        joystickCanvas.SetActive(false);
      }
    }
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
      if (joystickCanvas != null) {
        joystickCanvas.SetActive(true);
      }
    }

    public void UpdateScore(int currentScore)
    {
      scoreLabel.text = $"Score: {currentScore}";
      
      if (playerFloatingScore != null)
      {
        playerFloatingScore.SetText($"{currentScore}");
      }
    }

    public void ShowWinScreen(int finalScore, float time)
    {
      hudScreen.SetActive(false);
      winScreen.SetActive(true);
      if (joystickCanvas != null){
        joystickCanvas.SetActive(false);
      }
      
      winStatsLabel.text = $"Score: {finalScore}\nTime: {time:F2}s";
    }
  }
}