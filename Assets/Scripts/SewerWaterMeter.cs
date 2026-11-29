using System;
using UnityEngine;

public class SewerWaterMeter : MonoBehaviour
{
    [SerializeField] private TopdownPlayerController playerController;
    [SerializeField] private UpstreamHealth health;
    [SerializeField] private float maxWater = 100f;
    [SerializeField] private float drainPerSecond = 14f;
    [SerializeField] private float refillPerSecond = 65f;

    public event Action<float> OnWaterChanged;

    public float CurrentWater { get; private set; }
    public float NormalizedWater => Mathf.Clamp01(CurrentWater / Mathf.Max(0.01f, maxWater));

    private void Awake()
    {
        if (playerController == null) playerController = GetComponent<TopdownPlayerController>();
        if (health == null) health = GetComponent<UpstreamHealth>();
        CurrentWater = maxWater;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnRespawned += RefillFull;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnRespawned -= RefillFull;
        }
    }

    private void Start()
    {
        OnWaterChanged?.Invoke(NormalizedWater);
    }

    private void Update()
    {
        if (playerController == null || (health != null && health.CurrentLives <= 0))
        {
            return;
        }

        float delta = playerController.IsInWater ? refillPerSecond : -drainPerSecond;
        float next = Mathf.Clamp(CurrentWater + delta * Time.deltaTime, 0f, maxWater);
        if (Mathf.Approximately(next, CurrentWater))
        {
            return;
        }

        CurrentWater = next;
        OnWaterChanged?.Invoke(NormalizedWater);

        if (CurrentWater <= 0f && health != null)
        {
            health.TakeDamage(Vector2.zero, true);
        }
    }

    public void RefillFull()
    {
        CurrentWater = maxWater;
        OnWaterChanged?.Invoke(NormalizedWater);
    }
}
