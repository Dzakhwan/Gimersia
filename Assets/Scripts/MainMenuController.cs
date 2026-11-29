using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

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
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonClickSfx;
    [SerializeField] private AudioClip buttonHoverSfx;
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private int bubbleCount = 28;
    [SerializeField] private Color bubbleColor = new Color(0.65f, 0.9f, 1f, 0.5f);
    [SerializeField] private Vector2 bubbleArea = new Vector2(20f, 11f);
    [SerializeField] private Sprite storyImage;
    [SerializeField] private float storyZoomDuration = 1.2f;
    [SerializeField] private float storyHoldDuration = 0.4f;
    [SerializeField] private float storyZoomScale = 2.2f;
    [SerializeField] private float storyPanDistance = 900f;
    [SerializeField] private Vector2 topLeftStoryFocus = new Vector2(0.25f, 0.75f);
    [SerializeField] private Vector2 bottomLeftStoryFocus = new Vector2(0.25f, 0.25f);
    [SerializeField] private Vector2 rightStoryFocus = new Vector2(0.75f, 0.5f);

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
        if (audioSource != null && backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private void CreateBubbleEffect()
    {
        GameObject bubbleObject = new GameObject("Menu Bubbles");
        bubbleObject.transform.SetParent(transform, false);
        bubbles = bubbleObject.AddComponent<ParticleSystem>();
        var main = bubbles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 10f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.16f);
        main.startColor = bubbleColor;
        main.maxParticles = bubbleCount;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Shape;

        var emission = bubbles.emission;
        emission.rateOverTime = bubbleCount * 0.6f;

        var shape = bubbles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(bubbleArea.x, bubbleArea.y, 0.1f);

        var velocity = bubbles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.y = new ParticleSystem.MinMaxCurve(0.35f);
        velocity.x = new ParticleSystem.MinMaxCurve(0f);

        var renderer = bubbles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -1;
    }

    public void PlayGame()
    {
        StartCoroutine(PlayIntroduction());
    }

    private IEnumerator PlayIntroduction()
    {
        SetPanelActive(false, false, false);
        GameObject overlay = new GameObject("Story Introduction");
        overlay.transform.SetParent(transform, false);
        Image image = overlay.AddComponent<Image>();
        image.sprite = storyImage;
        image.preserveAspect = true;
        image.color = Color.white;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        CanvasGroup group = overlay.AddComponent<CanvasGroup>();
        group.alpha = 1f;

        yield return ZoomStory(rect, topLeftStoryFocus, Vector3.one, Vector2.zero);
        yield return new WaitForSecondsRealtime(storyHoldDuration);
        yield return ZoomStory(rect, bottomLeftStoryFocus, rect.localScale, rect.anchoredPosition);
        yield return new WaitForSecondsRealtime(storyHoldDuration);
        yield return ZoomStory(rect, rightStoryFocus, rect.localScale, rect.anchoredPosition);
        yield return new WaitForSecondsRealtime(storyHoldDuration);
        SceneManager.LoadScene(gameplaySceneName);
    }

    private IEnumerator ZoomStory(RectTransform rect, Vector2 focusPoint, Vector3 startScale, Vector2 startPosition)
    {
        Vector3 endScale = new Vector3(storyZoomScale, storyZoomScale, 1f);
        Vector2 endPosition = (Vector2.one * 0.5f - focusPoint) * storyPanDistance;
        float elapsed = 0f;

        while (elapsed < storyZoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / storyZoomDuration);
            rect.localScale = Vector3.Lerp(startScale, endScale, t);
            rect.anchoredPosition = Vector2.Lerp(startPosition, endPosition, t);
            yield return null;
        }

        rect.localScale = startScale;
        rect.anchoredPosition = startPosition;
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

    public void PlayClickSound()
    {
        if (audioSource != null && buttonClickSfx != null)
        {
            audioSource.PlayOneShot(buttonClickSfx);
        }
    }

    public void PlayButtonSound()
    {
        if (audioSource != null && buttonHoverSfx != null)
        {
            audioSource.PlayOneShot(buttonHoverSfx);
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

        feedback.Initialize(this);
        buttonFeedback.Add(feedback);
    }

    private void SetPanelActive(bool menu, bool settings, bool credits)
    {
        if (menuPanel != null) menuPanel.SetActive(menu);
        if (settingsPanel != null) settingsPanel.SetActive(settings);
        if (creditsPanel != null) creditsPanel.SetActive(credits);
    }
}
