using System;
using UnityEngine;

public class UpstreamHealth : MonoBehaviour
{
    [SerializeField] private TopdownPlayerController playerController;
    [SerializeField] private TopdownVisualController visualController;
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityDuration = 1.1f;
    [SerializeField] private float startY = 0f;
    [SerializeField] private float goalY = 76f;

    public event Action<int, int> OnLivesChanged;
    public event Action<float> OnProgressChanged;
    public event Action OnRespawned;
    public event Action OnGameOver;
    public event Action OnLevelCompleted;

    public int CurrentLives { get; private set; }
    public int MaxLives => maxLives;
    public float ProgressRatio { get; private set; }

    private Vector3 checkpointPosition;
    private float invulnerableUntil;
    private bool isFinished;

    private void Awake()
    {
        if (playerController == null)
        {
            playerController = GetComponent<TopdownPlayerController>();
        }

        if (visualController == null)
        {
            visualController = GetComponentInChildren<TopdownVisualController>();
        }

        CurrentLives = maxLives;
        checkpointPosition = transform.position;
    }

    private void Start()
    {
        OnLivesChanged?.Invoke(CurrentLives, maxLives);
        UpdateProgress();
    }

    private void Update()
    {
        if (!isFinished)
        {
            UpdateProgress();
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        checkpointPosition = position;
    }

    public void TakeDamage(Vector2 knockback, bool forceRespawn = false)
    {
        if (isFinished || CurrentLives <= 0 || (!forceRespawn && Time.time < invulnerableUntil))
        {
            return;
        }

        CurrentLives = Mathf.Max(0, CurrentLives - 1);
        OnLivesChanged?.Invoke(CurrentLives, maxLives);

        if (CurrentLives <= 0)
        {
            isFinished = true;
            DisableControls();
            OnGameOver?.Invoke();
            return;
        }

        invulnerableUntil = Time.time + invulnerabilityDuration;

        if (visualController != null)
        {
            visualController.TriggerDamageFlash(invulnerabilityDuration);
        }

        if (forceRespawn)
        {
            playerController?.ResetController(checkpointPosition);
            OnRespawned?.Invoke();
            return;
        }

        playerController?.ApplyKnockback(knockback, 0.25f);
    }

    public void ReachGoal()
    {
        if (isFinished || CurrentLives <= 0)
        {
            return;
        }

        isFinished = true;
        ProgressRatio = 1f;
        OnProgressChanged?.Invoke(1f);
        DisableControls();
        OnLevelCompleted?.Invoke();
    }

    private void UpdateProgress()
    {
        float span = Mathf.Max(1f, goalY - startY);
        float next = Mathf.Clamp01((transform.position.y - startY) / span);
        if (Mathf.Abs(next - ProgressRatio) > 0.002f)
        {
            ProgressRatio = next;
            OnProgressChanged?.Invoke(ProgressRatio);
        }
    }

    private void DisableControls()
    {
        if (playerController != null)
        {
            playerController.ResetController(transform.position);
            playerController.enabled = false;
        }
    }
}
