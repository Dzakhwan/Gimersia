using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    [SerializeField] private Button settingsBackButton;
    [SerializeField] private Button creditsBackButton;

    [SerializeField] private string gameplaySceneName = "Level0_Restaurant";
    [SerializeField] private int bubbleCount = 28;
    [SerializeField] private Color bubbleColor = new Color(0.65f, 0.9f, 1f, 0.5f);
    [SerializeField] private Vector2 bubbleArea = new Vector2(20f, 11f);
    [SerializeField] private Material bubbleMaterial;

    private readonly List<MainMenuButtonFeedback> buttonFeedback = new List<MainMenuButtonFeedback>();
    private ParticleSystem bubbles;

    private void OnEnable()
    {
        if (playButton != null) playButton.onClick.AddListener(PlayGame);
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (creditsButton != null) creditsButton.onClick.AddListener(OpenCredits);
        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);

        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(ShowMenu);
        if (creditsBackButton != null) creditsBackButton.onClick.AddListener(ShowMenu);

        RegisterButtonFeedback(playButton);
        RegisterButtonFeedback(settingsButton);
        RegisterButtonFeedback(creditsButton);
        RegisterButtonFeedback(exitButton);
        RegisterButtonFeedback(settingsBackButton);
        RegisterButtonFeedback(creditsBackButton);
    }

    private void OnDisable()
    {
        if (playButton != null) playButton.onClick.RemoveListener(PlayGame);
        if (settingsButton != null) settingsButton.onClick.RemoveListener(OpenSettings);
        if (creditsButton != null) creditsButton.onClick.RemoveListener(OpenCredits);
        if (exitButton != null) exitButton.onClick.RemoveListener(ExitGame);

        if (settingsBackButton != null) settingsBackButton.onClick.RemoveListener(ShowMenu);
        if (creditsBackButton != null) creditsBackButton.onClick.RemoveListener(ShowMenu);
        buttonFeedback.Clear();
    }

    private void Start()
    {
        CreateBubbleEffect();
        ShowMenu();
    }

    private void CreateBubbleEffect()
    {
        if (bubbles != null)
        {
            return;
        }

        GameObject bubbleObject = new GameObject("Menu Bubbles");
        bubbleObject.transform.SetParent(transform, false);
        bubbles = bubbleObject.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = bubbles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 10f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startColor = bubbleColor;
        main.maxParticles = bubbleCount;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Shape;

        ParticleSystem.EmissionModule emission = bubbles.emission;
        emission.rateOverTime = bubbleCount * 0.6f;

        ParticleSystem.ShapeModule shape = bubbles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(bubbleArea.x, bubbleArea.y, 0.1f);

        ParticleSystem.VelocityOverLifetimeModule velocity = bubbles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.y = new ParticleSystem.MinMaxCurve(0.35f);
        velocity.x = new ParticleSystem.MinMaxCurve(0f);

        ParticleSystemRenderer renderer = bubbles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -1;
        if (bubbleMaterial != null)
        {
            renderer.sharedMaterial = bubbleMaterial;
        }
    }

    private void RegisterButtonFeedback(Button button)
    {
        if (button == null)
        {
            return;
        }

        MainMenuButtonFeedback feedback = button.GetComponent<MainMenuButtonFeedback>();
        if (feedback == null)
        {
            feedback = button.gameObject.AddComponent<MainMenuButtonFeedback>();
        }

        feedback.Initialize();
        buttonFeedback.Add(feedback);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSettings()
    {
        SetPanelActive(false, true, false);
    }

    public void OpenCredits()
    {
        SetPanelActive(false, false, true);
    }

    public void ShowMenu()
    {
        SetPanelActive(true, false, false);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetPanelActive(bool menu, bool settings, bool credits)
    {
        if (menuPanel != null) menuPanel.SetActive(menu);
        if (settingsPanel != null) settingsPanel.SetActive(settings);
        if (creditsPanel != null) creditsPanel.SetActive(credits);
    }
}
