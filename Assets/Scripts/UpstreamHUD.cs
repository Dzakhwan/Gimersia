using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpstreamHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UpstreamHealth playerHealth;
    [SerializeField] private TopdownPlayerController playerController;
    [SerializeField] private SewerWaterMeter sewerWaterMeter;

    [Header("HUD Elements")]
    [SerializeField] private Image progressFillImage;
    [SerializeField] private Image surgeFillImage;
    [SerializeField] private Image waterFillImage;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI currentStatusText;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private InputSystem inputActions;
    private bool isPaused;
    private bool isEnded;

    private void Awake()
    {
        Time.timeScale = 1f;
        inputActions = new InputSystem();
    }

    private void OnEnable()
    {
        inputActions.UI.Enable();
        inputActions.UI.Cancel.performed += OnCancelPerformed;

        if (playerHealth != null)
        {
            playerHealth.OnLivesChanged += UpdateLivesUI;
            playerHealth.OnProgressChanged += UpdateProgressUI;
            playerHealth.OnGameOver += ShowGameOver;
            playerHealth.OnLevelCompleted += ShowWin;
        }

        if (playerController != null)
        {
            playerController.OnSurgeChanged += UpdateSurgeUI;
            playerController.OnCurrentChanged += UpdateCurrentUI;
        }

        if (sewerWaterMeter != null)
        {
            sewerWaterMeter.OnWaterChanged += UpdateWaterUI;
        }
    }

    private void OnDisable()
    {
        inputActions.UI.Cancel.performed -= OnCancelPerformed;
        inputActions.UI.Disable();

        if (playerHealth != null)
        {
            playerHealth.OnLivesChanged -= UpdateLivesUI;
            playerHealth.OnProgressChanged -= UpdateProgressUI;
            playerHealth.OnGameOver -= ShowGameOver;
            playerHealth.OnLevelCompleted -= ShowWin;
        }

        if (playerController != null)
        {
            playerController.OnSurgeChanged -= UpdateSurgeUI;
            playerController.OnCurrentChanged -= UpdateCurrentUI;
        }

        if (sewerWaterMeter != null)
        {
            sewerWaterMeter.OnWaterChanged -= UpdateWaterUI;
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        inputActions?.Dispose();
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    public void TogglePause()
    {
        if (isEnded)
        {
            return;
        }

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnCancelPerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void UpdateLivesUI(int currentLives, int maxLives)
    {
        if (livesText != null)
        {
            livesText.text = $"Lives: {currentLives} / {maxLives}";
        }
    }

    private void UpdateProgressUI(float normalized)
    {
        if (progressFillImage != null)
        {
            progressFillImage.fillAmount = normalized;
        }

        if (progressText != null)
        {
            progressText.text = $"Upstream: {Mathf.RoundToInt(normalized * 100f)}%";
        }
    }

    private void UpdateSurgeUI(float normalized)
    {
        if (surgeFillImage != null)
        {
            surgeFillImage.fillAmount = normalized;
            surgeFillImage.color = normalized >= 0.99f
                ? new Color(0.25f, 0.95f, 0.85f, 1f)
                : new Color(0.22f, 0.55f, 0.85f, 0.8f);
        }
    }

    private void UpdateWaterUI(float normalized)
    {
        if (waterFillImage != null)
        {
            waterFillImage.fillAmount = normalized;
            waterFillImage.color = normalized <= 0.3f
                ? Color.Lerp(new Color(1f, 0.3f, 0.2f, 1f), new Color(0.15f, 0.72f, 1f, 1f), normalized / 0.3f)
                : new Color(0.15f, 0.72f, 1f, 1f);
        }
    }

    private void UpdateCurrentUI(string label, float multiplier)
    {
        if (currentStatusText == null)
        {
            return;
        }

        if (multiplier <= 0.05f)
        {
            currentStatusText.text = label;
            currentStatusText.color = new Color(1f, 0.78f, 0.25f, 1f);
            return;
        }

        currentStatusText.text = $"Current: {label} ({multiplier:0.0}x)";
        if (multiplier > 1.3f)
        {
            currentStatusText.color = new Color(1f, 0.45f, 0.35f, 1f);
        }
        else if (multiplier < 0.6f)
        {
            currentStatusText.color = new Color(0.45f, 0.95f, 0.72f, 1f);
        }
        else
        {
            currentStatusText.color = Color.white;
        }
    }

    private void ShowGameOver()
    {
        isEnded = true;
        isPaused = false;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void ShowWin()
    {
        isEnded = true;
        isPaused = false;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);
    }
}
