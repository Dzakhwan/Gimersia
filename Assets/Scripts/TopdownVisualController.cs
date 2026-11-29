using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class TopdownVisualController : MonoBehaviour
{
    [SerializeField] private TopdownPlayerController player;
    [SerializeField] private ParticleSystem wakeParticles;
    [SerializeField] private bool alwaysFaceUpstream = true;
    [SerializeField] private float maxSteerTiltAngle = 42f;
    [SerializeField] private float rotationSpeed = 480f;
    [SerializeField] private float idleAnimationSpeed = 0.55f;
    [SerializeField] private float activeAnimationSpeed = 1.35f;
    [SerializeField] private float surgeAnimationSpeed = 2.4f;
    [SerializeField] private float baseWakeRate = 6f;
    [SerializeField] private float activeWakeRate = 24f;
    [SerializeField] private float surgeWakeRate = 60f;

    private static readonly int IsMovingTopdown = Animator.StringToHash("IsMovingTopdown");

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float currentZAngle;
    private float flashTimer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            player = GetComponentInParent<TopdownPlayerController>();
        }
    }

    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        UpdateAnimation();
        UpdateRotation();
        UpdateWakeParticles();
        UpdateDamageFlash();
    }

    public void TriggerDamageFlash(float duration)
    {
        flashTimer = Mathf.Max(flashTimer, duration);
    }

    private void UpdateAnimation()
    {
        bool isActivelySwimming = player.SwimEffort > 0.05f || player.IsSurging;
        animator.SetBool(IsMovingTopdown, isActivelySwimming);

        if (player.IsSurging)
        {
            animator.speed = surgeAnimationSpeed;
        }
        else
        {
            animator.speed = Mathf.Lerp(idleAnimationSpeed, activeAnimationSpeed, player.SwimEffort);
        }
    }

    private void UpdateRotation()
    {
        float targetAngle = ResolveTargetAngle();
        currentZAngle = Mathf.MoveTowardsAngle(currentZAngle, targetAngle, rotationSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0f, 0f, currentZAngle);
    }

    private float ResolveTargetAngle()
    {
        if (alwaysFaceUpstream && player.IsInWater)
        {
            float steerX = Mathf.Abs(player.MoveInput.x) > 0.01f
                ? player.MoveInput.x
                : Mathf.Clamp(player.Velocity.x / 6f, -1f, 1f);
            return -steerX * maxSteerTiltAngle;
        }

        Vector2 dir = player.MoveInput.sqrMagnitude > 0.01f ? player.MoveInput : player.Velocity;
        if (dir.sqrMagnitude < 0.02f)
        {
            return currentZAngle;
        }

        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
    }

    private void UpdateWakeParticles()
    {
        if (wakeParticles == null)
        {
            return;
        }

        ParticleSystem.EmissionModule emission = wakeParticles.emission;
        if (!player.IsInWater)
        {
            emission.rateOverTimeMultiplier = 0f;
            return;
        }

        if (player.IsSurging)
        {
            emission.rateOverTimeMultiplier = surgeWakeRate;
        }
        else
        {
            emission.rateOverTimeMultiplier = Mathf.Lerp(baseWakeRate, activeWakeRate, player.SwimEffort);
        }
    }

    private void UpdateDamageFlash()
    {
        if (flashTimer <= 0f)
        {
            if (spriteRenderer.color != Color.white)
            {
                spriteRenderer.color = Color.white;
            }
            return;
        }

        flashTimer = Mathf.Max(0f, flashTimer - Time.deltaTime);
        bool blink = Mathf.FloorToInt(flashTimer * 16f) % 2 == 0;
        spriteRenderer.color = blink ? new Color(1f, 0.45f, 0.45f, 0.7f) : Color.white;
    }
}
