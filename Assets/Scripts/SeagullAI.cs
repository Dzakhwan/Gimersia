using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SeagullAI : MonoBehaviour
{
    public enum SeagullState
    {
        Patrol,
        Telegraph,
        Dive,
        Recover,
        ScaredRetreat
    }

    [Header("Animation")]
    [SerializeField] private Sprite[] flyFrames;
    [SerializeField] private float flapFps = 9f;
    [SerializeField] private float scaredFlapMultiplier = 1.9f;
    [SerializeField] private bool spriteFacesLeft = true;

    [Header("Patrol")]
    [SerializeField] private float patrolMinX = -6f;
    [SerializeField] private float patrolMaxX = 6f;
    [SerializeField] private float patrolHeightY = 3.2f;
    [SerializeField] private float patrolSpeed = 3.4f;
    [SerializeField] private float hoverBobAmplitude = 0.28f;
    [SerializeField] private float hoverBobFrequency = 2.2f;

    [Header("Peck / Dive Attack")]
    [SerializeField] private float detectRangeX = 6.2f;
    [SerializeField] private float detectMaxY = 1.6f;
    [SerializeField] private float telegraphDuration = 0.78f;
    [SerializeField] private float diveSpeed = 11.2f;
    [SerializeField] private float recoverSpeed = 5.4f;
    [SerializeField] private float attackCooldown = 2.2f;
    [SerializeField] private float scaredCooldown = 4.6f;
    [SerializeField] private float hitRadius = 0.72f;
    [SerializeField] private float minDiveY = -2.25f;

    [Header("Visual Feedback")]
    [SerializeField] private GameObject alertIndicator;
    [SerializeField] private Transform targetMarker;
    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private Color scaredTint = new Color(1f, 0.72f, 0.72f, 1f);

    [Header("Audio")]
    [SerializeField] private AudioClip gullCallClip;
    [SerializeField] private float callVolume = 0.72f;

    public SeagullState CurrentState { get; private set; } = SeagullState.Patrol;
    public bool IsAttacking => CurrentState == SeagullState.Telegraph || CurrentState == SeagullState.Dive;

    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private PlayerMove targetPlayer;
    private PlayerHealth targetHealth;
    private float patrolDirection = -1f;
    private float stateTimer;
    private float cooldownTimer = 0.8f;
    private float nextCallAllowedTime;
    private float animTimer;
    private float phaseOffset;
    private Vector3 diveTarget;
    private Vector3 retreatTarget;
    private bool dealtDamageThisDive;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        phaseOffset = Mathf.Abs(transform.position.x) * 0.45f;
        CachePlayerReferences();

        if (alertIndicator != null)
        {
            alertIndicator.SetActive(false);
        }

        if (targetMarker != null)
        {
            targetMarker.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (targetPlayer == null || targetHealth == null)
        {
            CachePlayerReferences();
        }

        UpdateFlapAnimation();
        UpdateShadowVisual();

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        switch (CurrentState)
        {
            case SeagullState.Patrol:
                UpdatePatrol();
                break;
            case SeagullState.Telegraph:
                UpdateTelegraph();
                break;
            case SeagullState.Dive:
                UpdateDive();
                break;
            case SeagullState.Recover:
                UpdateRecover();
                break;
            case SeagullState.ScaredRetreat:
                UpdateScaredRetreat();
                break;
        }
    }

    /// <summary>
    /// Called by a friendly crab when it intercepts this seagull to protect the fish.
    /// </summary>
    public void RepelByCrab(Vector3 crabPosition)
    {
        if (CurrentState == SeagullState.ScaredRetreat)
        {
            return;
        }

        CurrentState = SeagullState.ScaredRetreat;
        cooldownTimer = scaredCooldown;
        dealtDamageThisDive = false;
        SetAttackIndicators(false);
        PlayGullCall(1.12f, 0.65f);

        float awayDir = transform.position.x >= crabPosition.x ? 1f : -1f;
        if (Mathf.Approximately(transform.position.x, crabPosition.x))
        {
            awayDir = patrolDirection;
        }

        float targetX = Mathf.Clamp(transform.position.x + awayDir * 4.5f, patrolMinX, patrolMaxX);
        retreatTarget = new Vector3(targetX, patrolHeightY + 1.4f, transform.position.z);
        stateTimer = 0.95f;
    }

    private void CachePlayerReferences()
    {
        targetPlayer = FindAnyObjectByType<PlayerMove>();
        if (targetPlayer != null)
        {
            targetHealth = targetPlayer.GetComponent<PlayerHealth>();
        }
    }

    private void UpdatePatrol()
    {
        spriteRenderer.color = Color.white;
        SetAttackIndicators(false);

        Vector3 pos = transform.position;
        pos.x += patrolDirection * patrolSpeed * Time.deltaTime;

        if (pos.x <= patrolMinX)
        {
            pos.x = patrolMinX;
            patrolDirection = 1f;
        }
        else if (pos.x >= patrolMaxX)
        {
            pos.x = patrolMaxX;
            patrolDirection = -1f;
        }

        float desiredY = patrolHeightY + Mathf.Sin(Time.time * hoverBobFrequency + phaseOffset) * hoverBobAmplitude;
        pos.y = Mathf.MoveTowards(pos.y, desiredY, recoverSpeed * Time.deltaTime);
        transform.position = pos;

        ApplyFacing(patrolDirection);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, 8f * Time.deltaTime);

        if (CanEngagePlayer())
        {
            StartTelegraph();
        }
    }

    private bool CanEngagePlayer()
    {
        if (cooldownTimer > 0f || targetPlayer == null || targetHealth == null || targetHealth.CurrentLives <= 0)
        {
            return false;
        }

        Vector3 p = targetPlayer.transform.position;
        if (p.y > detectMaxY)
        {
            return false;
        }

        bool withinTerritory = p.x >= patrolMinX - 0.8f && p.x <= patrolMaxX + 0.8f;
        bool closeHorizontally = Mathf.Abs(p.x - transform.position.x) <= detectRangeX;
        return withinTerritory && closeHorizontally;
    }

    private void StartTelegraph()
    {
        CurrentState = SeagullState.Telegraph;
        stateTimer = telegraphDuration;
        dealtDamageThisDive = false;
        diveTarget = ResolveDiveTarget();
        SetAttackIndicators(true);
        PlayGullCall(Random.Range(0.94f, 1.06f), callVolume);
    }

    private void PlayGullCall(float pitch, float volume)
    {
        if (gullCallClip == null || audioSource == null || Time.time < nextCallAllowedTime)
        {
            return;
        }

        nextCallAllowedTime = Time.time + 1.1f;
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(gullCallClip, volume);
    }

    private void UpdateTelegraph()
    {
        stateTimer -= Time.deltaTime;

        if (targetPlayer != null)
        {
            // Keep telegraph marker tracking slightly ahead until the final moment
            if (stateTimer > 0.22f)
            {
                diveTarget = ResolveDiveTarget();
            }

            float dirToPlayer = diveTarget.x - transform.position.x;
            if (Mathf.Abs(dirToPlayer) > 0.05f)
            {
                ApplyFacing(dirToPlayer);
            }
        }

        if (targetMarker != null)
        {
            targetMarker.position = new Vector3(diveTarget.x, Mathf.Max(diveTarget.y - 0.15f, minDiveY), -0.05f);
        }

        if (alertIndicator != null)
        {
            bool pulse = Mathf.FloorToInt(Time.time * 12f) % 2 == 0;
            alertIndicator.SetActive(pulse);
        }

        Vector3 hoverPos = transform.position;
        hoverPos.y += Mathf.Sin(Time.time * 14f) * 0.45f * Time.deltaTime;
        transform.position = hoverPos;

        if (stateTimer <= 0f)
        {
            CurrentState = SeagullState.Dive;
            stateTimer = 0.2f;
            if (alertIndicator != null)
            {
                alertIndicator.SetActive(true);
            }
        }
    }

    private void UpdateDive()
    {
        if (CrabHelper.TryInterceptSeagull(this))
        {
            return;
        }

        Vector3 toTarget = diveTarget - transform.position;
        float dist = toTarget.magnitude;

        if (dist > 0.05f)
        {
            ApplyFacing(toTarget.x);
            float tiltAngle = spriteRenderer.flipX ? -28f : 28f;
            transform.localRotation = Quaternion.Euler(0f, 0f, tiltAngle);
            transform.position = Vector3.MoveTowards(transform.position, diveTarget, diveSpeed * Time.deltaTime);
        }
        else
        {
            stateTimer -= Time.deltaTime;
        }

        TryPeckPlayer();

        if (dealtDamageThisDive || (dist <= 0.05f && stateTimer <= 0f))
        {
            EnterRecover();
        }
    }

    private void UpdateRecover()
    {
        SetAttackIndicators(false);
        spriteRenderer.color = Color.white;
        transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, 8f * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.y = Mathf.MoveTowards(pos.y, patrolHeightY, recoverSpeed * Time.deltaTime);
        pos.x += patrolDirection * (patrolSpeed * 0.8f) * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, patrolMinX, patrolMaxX);
        transform.position = pos;
        ApplyFacing(patrolDirection);

        if (Mathf.Abs(pos.y - patrolHeightY) <= 0.08f)
        {
            CurrentState = SeagullState.Patrol;
        }
    }

    private void UpdateScaredRetreat()
    {
        stateTimer -= Time.deltaTime;
        spriteRenderer.color = scaredTint;

        Vector3 dir = retreatTarget - transform.position;
        if (Mathf.Abs(dir.x) > 0.05f)
        {
            ApplyFacing(dir.x);
        }

        float tiltAngle = spriteRenderer.flipX ? 22f : -22f;
        transform.localRotation = Quaternion.Euler(0f, 0f, tiltAngle);
        transform.position = Vector3.MoveTowards(transform.position, retreatTarget, recoverSpeed * 1.45f * Time.deltaTime);

        if (stateTimer <= 0f || Vector3.Distance(transform.position, retreatTarget) <= 0.15f)
        {
            spriteRenderer.color = Color.white;
            CurrentState = SeagullState.Patrol;
        }
    }

    private void TryPeckPlayer()
    {
        if (dealtDamageThisDive || targetPlayer == null || targetHealth == null)
        {
            return;
        }

        float dist = Vector2.Distance(transform.position, targetPlayer.transform.position);
        if (dist <= hitRadius)
        {
            if (CrabHelper.IsPositionProtectedByCrab(targetPlayer.transform.position))
            {
                RepelByCrab(targetPlayer.transform.position);
                return;
            }

            dealtDamageThisDive = true;
            targetHealth.TakeDamage();
        }
    }

    private void EnterRecover()
    {
        CurrentState = SeagullState.Recover;
        cooldownTimer = attackCooldown;
        SetAttackIndicators(false);
    }

    private Vector3 ResolveDiveTarget()
    {
        if (targetPlayer == null)
        {
            return new Vector3(transform.position.x, minDiveY, transform.position.z);
        }

        Vector3 p = targetPlayer.transform.position;
        float clampedX = Mathf.Clamp(p.x, patrolMinX - 2.5f, patrolMaxX + 2.5f);
        float clampedY = Mathf.Max(p.y + 0.08f, minDiveY);
        return new Vector3(clampedX, clampedY, transform.position.z);
    }

    private void ApplyFacing(float horizontalDir)
    {
        if (Mathf.Abs(horizontalDir) < 0.01f)
        {
            return;
        }

        spriteRenderer.flipX = spriteFacesLeft ? (horizontalDir > 0f) : (horizontalDir < 0f);
    }

    private void SetAttackIndicators(bool visible)
    {
        if (alertIndicator != null)
        {
            alertIndicator.SetActive(visible);
        }

        if (targetMarker != null)
        {
            targetMarker.gameObject.SetActive(visible);
        }
    }

    private void UpdateFlapAnimation()
    {
        if (flyFrames == null || flyFrames.Length == 0)
        {
            return;
        }

        if (CurrentState == SeagullState.Dive)
        {
            spriteRenderer.sprite = flyFrames[0];
            return;
        }

        float fps = CurrentState == SeagullState.ScaredRetreat ? flapFps * scaredFlapMultiplier : flapFps;
        animTimer += Time.deltaTime * fps;

        if (flyFrames.Length == 1)
        {
            spriteRenderer.sprite = flyFrames[0];
            return;
        }

        int cycleLen = flyFrames.Length * 2 - 2;
        int idx = Mathf.FloorToInt(animTimer) % cycleLen;
        if (idx >= flyFrames.Length)
        {
            idx = cycleLen - idx;
        }

        spriteRenderer.sprite = flyFrames[idx];
    }

    private void UpdateShadowVisual()
    {
        if (shadowRenderer == null)
        {
            return;
        }

        Transform shadowTr = shadowRenderer.transform;
        shadowTr.position = new Vector3(transform.position.x, minDiveY - 0.14f, 0.1f);
        float heightFactor = Mathf.Clamp01(1f - (transform.position.y - minDiveY) / 7f);
        float s = Mathf.Lerp(0.45f, 1.15f, heightFactor);
        shadowTr.localScale = new Vector3(s, s * 0.25f, 1f);
        Color c = shadowRenderer.color;
        c.a = Mathf.Lerp(0.18f, 0.55f, heightFactor);
        shadowRenderer.color = c;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (CurrentState == SeagullState.Dive && other.TryGetComponent(out PlayerHealth _))
        {
            TryPeckPlayer();
        }
    }
}
