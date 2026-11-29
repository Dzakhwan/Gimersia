using System.Collections;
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

    [Header("Story Introduction")]
    [SerializeField] private Sprite storyImage;
    [SerializeField] private float storyZoomDuration = 1.2f;
    [SerializeField] private float storyHoldDuration = 0.45f;
    [SerializeField] private float storyZoomScale = 2.0f;
    [SerializeField] private float storyPanDistance = 1200f;
    [SerializeField] private Vector2 topLeftStoryFocus = new Vector2(0.22f, 0.74f);
    [SerializeField] private Vector2 bottomLeftStoryFocus = new Vector2(0.22f, 0.24f);
    [SerializeField] private Vector2 rightStoryFocus = new Vector2(0.73f, 0.5f);

    private readonly List<MainMenuButtonFeedback> buttonFeedback = new List<MainMenuButtonFeedback>();
    private ParticleSystem bubbles;
    private bool isPlayingIntro;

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
        if (isPlayingIntro)
        {
            return;
        }

        if (storyImage == null)
        {
            SceneManager.LoadScene(gameplaySceneName);
            return;
        }

        StartCoroutine(PlayIntroduction());
    }

    private IEnumerator PlayIntroduction()
    {
        isPlayingIntro = true;
        SetPanelActive(false, false, false);

        GameObject backdrop = new GameObject("Story Backdrop");
        backdrop.transform.SetParent(transform, false);
        Image bgImg = backdrop.AddComponent<Image>();
        bgImg.color = Color.black;
        RectTransform bgRect = bgImg.rectTransform;
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject overlay = new GameObject("Story Introduction");
        overlay.transform.SetParent(backdrop.transform, false);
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

        yield return ZoomStory(rect, bgRect, topLeftStoryFocus, Vector3.one, Vector2.zero);
        yield return new WaitForSecondsRealtime(storyHoldDuration);
        yield return ZoomStory(rect, bgRect, bottomLeftStoryFocus, rect.localScale, rect.anchoredPosition);
        yield return new WaitForSecondsRealtime(storyHoldDuration);
        yield return ZoomStory(rect, bgRect, rightStoryFocus, rect.localScale, rect.anchoredPosition);
        yield return new WaitForSecondsRealtime(storyHoldDuration);

        SceneManager.LoadScene(gameplaySceneName);
    }

    private IEnumerator ZoomStory(RectTransform rect, RectTransform containerRect, Vector2 focusPoint, Vector3 startScale, Vector2 startPosition)
    {
        Vector3 endScale = new Vector3(storyZoomScale, storyZoomScale, 1f);
        Vector2 rawEndPosition = (Vector2.one * 0.5f - focusPoint) * storyPanDistance;
        Vector2 containerSize = containerRect.rect.size;
        Vector2 maxOffset = new Vector2(
            Mathf.Max(0f, (containerSize.x * (storyZoomScale - 1f)) * 0.5f),
            Mathf.Max(0f, (containerSize.y * (storyZoomScale - 1f)) * 0.5f));
        Vector2 endPosition = new Vector2(
            Mathf.Clamp(rawEndPosition.x, -maxOffset.x, maxOffset.x),
            Mathf.Clamp(rawEndPosition.y, -maxOffset.y, maxOffset.y));

        float elapsed = 0f;
        while (elapsed < storyZoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / Mathf.Max(0.01f, storyZoomDuration));
            rect.localScale = Vector3.Lerp(startScale, endScale, t);
            rect.anchoredPosition = Vector2.Lerp(startPosition, endPosition, t);
            yield return null;
        }

        rect.localScale = endScale;
        rect.anchoredPosition = endPosition;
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
