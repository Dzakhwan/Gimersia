using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class TopdownPlayerController : MonoBehaviour
{
    [Header("Upstream Movement")]
    [SerializeField] private float baseStreamSpeed = 2.6f;
    [SerializeField] private float upstreamSwimSpeed = 6.4f;
    [SerializeField] private float downstreamSwimSpeed = 3.8f;
    [SerializeField] private float strafeSpeed = 5.8f;
    [SerializeField] private float velocityAcceleration = 24f;

    [Header("Upstream Surge")]
    [SerializeField] private float surgeSpeedBonus = 6.2f;
    [SerializeField] private float surgeDuration = 0.28f;
    [SerializeField] private float surgeCooldown = 1.4f;

    public event Action<float> OnSurgeChanged;
    public event Action<string, float> OnCurrentChanged;

    public Vector2 Velocity => rb != null ? rb.linearVelocity : Vector2.zero;
    public Vector2 MoveInput => moveInput;
    public bool IsSurging => surgeTimer > 0f;
    public float CurrentMultiplier { get; private set; } = 1f;
    public float SwimEffort { get; private set; }
    public float SurgeReadyRatio => 1f - Mathf.Clamp01(surgeCooldownTimer / Mathf.Max(0.01f, surgeCooldown));

    private readonly List<UpstreamCurrentZone> activeZones = new List<UpstreamCurrentZone>();
    private InputSystem playerInput;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float surgeTimer;
    private float surgeCooldownTimer;
    private float stunTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        playerInput = new InputSystem();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        playerInput.Player.Move.performed += OnMovePerformed;
        playerInput.Player.Move.canceled += OnMoveCanceled;
        playerInput.Player.Jump.performed += OnSurgePerformed;
        playerInput.Player.Sprint.performed += OnSurgePerformed;
    }

    private void OnDisable()
    {
        playerInput.Player.Move.performed -= OnMovePerformed;
        playerInput.Player.Move.canceled -= OnMoveCanceled;
        playerInput.Player.Jump.performed -= OnSurgePerformed;
        playerInput.Player.Sprint.performed -= OnSurgePerformed;
        playerInput.Player.Disable();
        moveInput = Vector2.zero;
    }

    private void OnDestroy()
    {
        playerInput?.Dispose();
    }

    private void Start()
    {
        RefreshCurrentZoneState();
        OnSurgeChanged?.Invoke(SurgeReadyRatio);
    }

    private void Update()
    {
        if (surgeTimer > 0f)
        {
            surgeTimer = Mathf.Max(0f, surgeTimer - Time.deltaTime);
        }

        if (surgeCooldownTimer > 0f)
        {
            surgeCooldownTimer = Mathf.Max(0f, surgeCooldownTimer - Time.deltaTime);
            OnSurgeChanged?.Invoke(SurgeReadyRatio);
        }

        if (stunTimer > 0f)
        {
            stunTimer = Mathf.Max(0f, stunTimer - Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        Vector2 streamFlow = ResolveStreamFlow();

        if (stunTimer > 0f)
        {
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, streamFlow, velocityAcceleration * 0.45f * Time.fixedDeltaTime);
            SwimEffort = 0.25f;
            return;
        }

        float verticalSwim = moveInput.y >= 0f
            ? moveInput.y * upstreamSwimSpeed
            : moveInput.y * downstreamSwimSpeed;

        if (IsSurging)
        {
            verticalSwim += surgeSpeedBonus;
        }

        Vector2 swimVelocity = new Vector2(moveInput.x * strafeSpeed, verticalSwim);
        Vector2 desiredVelocity = streamFlow + swimVelocity;
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desiredVelocity, velocityAcceleration * Time.fixedDeltaTime);

        SwimEffort = ComputeSwimEffort();
    }

    public void EnterCurrentZone(UpstreamCurrentZone zone)
    {
        if (zone != null && !activeZones.Contains(zone))
        {
            activeZones.Add(zone);
            RefreshCurrentZoneState();
        }
    }

    public void ExitCurrentZone(UpstreamCurrentZone zone)
    {
        if (zone != null && activeZones.Remove(zone))
        {
            RefreshCurrentZoneState();
        }
    }

    public void ApplyKnockback(Vector2 impulse, float duration = 0.24f)
    {
        stunTimer = Mathf.Max(stunTimer, duration);
        surgeTimer = 0f;
        if (rb != null)
        {
            rb.linearVelocity = impulse;
        }
    }

    public void ResetController(Vector3 spawnPosition)
    {
        moveInput = Vector2.zero;
        surgeTimer = 0f;
        surgeCooldownTimer = 0f;
        stunTimer = 0f;
        activeZones.Clear();
        RefreshCurrentZoneState();

        transform.position = spawnPosition;
        if (rb != null)
        {
            rb.position = spawnPosition;
            rb.linearVelocity = Vector2.zero;
        }

        OnSurgeChanged?.Invoke(1f);
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        moveInput = Vector2.ClampMagnitude(context.ReadValue<Vector2>(), 1f);
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void OnSurgePerformed(InputAction.CallbackContext context)
    {
        if (surgeCooldownTimer > 0f || stunTimer > 0f || !enabled)
        {
            return;
        }

        surgeTimer = surgeDuration;
        surgeCooldownTimer = surgeCooldown;
        OnSurgeChanged?.Invoke(0f);
    }

    private Vector2 ResolveStreamFlow()
    {
        UpstreamCurrentZone dominantZone = GetDominantZone();
        if (dominantZone == null)
        {
            return Vector2.down * baseStreamSpeed;
        }

        return dominantZone.FlowDirection.normalized * (baseStreamSpeed * dominantZone.CurrentMultiplier);
    }

    private void RefreshCurrentZoneState()
    {
        UpstreamCurrentZone dominantZone = GetDominantZone();
        if (dominantZone == null)
        {
            CurrentMultiplier = 1f;
            OnCurrentChanged?.Invoke("Normal", CurrentMultiplier);
            return;
        }

        CurrentMultiplier = dominantZone.CurrentMultiplier;
        OnCurrentChanged?.Invoke(dominantZone.ZoneLabel, CurrentMultiplier);
    }

    private UpstreamCurrentZone GetDominantZone()
    {
        for (int i = activeZones.Count - 1; i >= 0; i--)
        {
            if (activeZones[i] == null)
            {
                activeZones.RemoveAt(i);
            }
        }

        return activeZones.Count > 0 ? activeZones[activeZones.Count - 1] : null;
    }

    private float ComputeSwimEffort()
    {
        if (IsSurging)
        {
            return 1.8f;
        }

        float upward = Mathf.Max(0f, moveInput.y);
        float lateral = Mathf.Abs(moveInput.x) * 0.65f;
        return Mathf.Clamp01(Mathf.Max(upward, lateral));
    }
}
