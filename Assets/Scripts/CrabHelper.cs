using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CrabHelper : MonoBehaviour
{
    private static readonly List<CrabHelper> ActiveCrabs = new List<CrabHelper>();

    [Header("Animation")]
    [SerializeField] private Sprite idleFrame0;
    [SerializeField] private Sprite idleFrame1;
    [SerializeField] private float idleSwapInterval = 0.35f;

    [Header("Patrol & Assistance")]
    [SerializeField] private float patrolHalfWidth = 2.1f;
    [SerializeField] private float walkSpeed = 2.0f;
    [SerializeField] private float interceptSpeed = 5.6f;
    [SerializeField] private float guardRadius = 1.65f;
    [SerializeField] private float interceptRadius = 2.45f;
    [SerializeField] private float followOffset = 0.95f;
    [SerializeField] private float waterSplashAmount = 25f;
    [SerializeField] private float waterSplashCooldown = 5.0f;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer guardAura;
    [SerializeField] private GameObject pinchBadge;
    [SerializeField] private Color normalAuraColor = new Color(0.25f, 0.85f, 1f, 0.28f);
    [SerializeField] private Color activeAuraColor = new Color(0.25f, 1f, 0.55f, 0.52f);

    private SpriteRenderer spriteRenderer;
    private PlayerMove playerMove;
    private WaterMeter playerWater;
    private Vector3 homePosition;
    private float patrolDir = 1f;
    private float animTimer;
    private float pinchAnimTimer;
    private float splashCooldownTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        homePosition = transform.position;
        if (pinchBadge != null)
        {
            pinchBadge.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (!ActiveCrabs.Contains(this))
        {
            ActiveCrabs.Add(this);
        }
    }

    private void OnDisable()
    {
        ActiveCrabs.Remove(this);
    }

    public static bool IsPositionProtectedByCrab(Vector3 worldPos)
    {
        for (int i = 0; i < ActiveCrabs.Count; i++)
        {
            CrabHelper crab = ActiveCrabs[i];
            if (crab == null || !crab.isActiveAndEnabled)
            {
                continue;
            }

            if (Vector2.Distance(crab.transform.position, worldPos) <= crab.guardRadius)
            {
                return true;
            }
        }

        return false;
    }

    public static bool TryInterceptSeagull(SeagullAI seagull)
    {
        if (seagull == null)
        {
            return false;
        }

        for (int i = 0; i < ActiveCrabs.Count; i++)
        {
            CrabHelper crab = ActiveCrabs[i];
            if (crab == null || !crab.isActiveAndEnabled)
            {
                continue;
            }

            if (Vector2.Distance(crab.transform.position, seagull.transform.position) <= crab.interceptRadius)
            {
                crab.TriggerPinch(seagull);
                return true;
            }
        }

        return false;
    }

    private void Update()
    {
        if (playerMove == null)
        {
            playerMove = FindAnyObjectByType<PlayerMove>();
            if (playerMove != null)
            {
                playerWater = playerMove.GetComponent<WaterMeter>();
            }
        }

        if (splashCooldownTimer > 0f)
        {
            splashCooldownTimer -= Time.deltaTime;
        }

        UpdateMovement();
        UpdateAnimation();
        TryRefreshPlayerWater();
    }

    private void UpdateMovement()
    {
        Vector3 pos = transform.position;
        float minX = homePosition.x - patrolHalfWidth;
        float maxX = homePosition.x + patrolHalfWidth;

        SeagullAI threateningGull = FindNearbyAttackingSeagull(interceptRadius + 2.2f);
        bool guardingPlayer = playerMove != null &&
                              Mathf.Abs(playerMove.transform.position.x - homePosition.x) <= patrolHalfWidth + guardRadius;

        if (threateningGull != null)
        {
            float targetX = Mathf.Clamp(threateningGull.transform.position.x, minX, maxX);
            pos.x = Mathf.MoveTowards(pos.x, targetX, interceptSpeed * Time.deltaTime);
            spriteRenderer.flipX = (threateningGull.transform.position.x < pos.x);
        }
        else if (guardingPlayer)
        {
            float side = transform.position.x >= playerMove.transform.position.x ? 1f : -1f;
            float desiredX = Mathf.Clamp(playerMove.transform.position.x + side * followOffset, minX, maxX);
            pos.x = Mathf.MoveTowards(pos.x, desiredX, walkSpeed * 1.45f * Time.deltaTime);
            float faceDir = playerMove.transform.position.x - pos.x;
            if (Mathf.Abs(faceDir) > 0.05f)
            {
                spriteRenderer.flipX = faceDir < 0f;
            }
        }
        else
        {
            pos.x += patrolDir * walkSpeed * Time.deltaTime;
            if (pos.x <= minX)
            {
                pos.x = minX;
                patrolDir = 1f;
            }
            else if (pos.x >= maxX)
            {
                pos.x = maxX;
                patrolDir = -1f;
            }

            spriteRenderer.flipX = patrolDir < 0f;
        }

        if (pinchAnimTimer > 0f)
        {
            float hop = Mathf.Sin((pinchAnimTimer / 0.55f) * Mathf.PI) * 0.42f;
            pos.y = homePosition.y + hop;
        }
        else
        {
            pos.y = homePosition.y;
        }

        transform.position = pos;

        if (guardAura != null)
        {
            bool playerInsideAura = playerMove != null &&
                                    Vector2.Distance(transform.position, playerMove.transform.position) <= guardRadius;
            guardAura.color = (playerInsideAura || pinchAnimTimer > 0f) ? activeAuraColor : normalAuraColor;
        }
    }

    private SeagullAI FindNearbyAttackingSeagull(float horizontalRange)
    {
        SeagullAI[] gulls = FindObjectsByType<SeagullAI>();
        SeagullAI best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < gulls.Length; i++)
        {
            SeagullAI g = gulls[i];
            if (g == null || !g.IsAttacking)
            {
                continue;
            }

            float d = Vector2.Distance(transform.position, g.transform.position);
            if (d <= horizontalRange && d < bestDist)
            {
                bestDist = d;
                best = g;
            }
        }

        return best;
    }

    private void TriggerPinch(SeagullAI seagull)
    {
        pinchAnimTimer = 0.55f;
        seagull.RepelByCrab(transform.position);

        if (pinchBadge != null)
        {
            pinchBadge.SetActive(true);
        }
    }

    private void TryRefreshPlayerWater()
    {
        if (playerMove == null || playerWater == null || splashCooldownTimer > 0f)
        {
            return;
        }

        if (!playerMove.IsInWater &&
            playerWater.NormalizedWater < 0.85f &&
            Vector2.Distance(transform.position, playerMove.transform.position) <= 1.45f)
        {
            playerWater.AddWater(waterSplashAmount);
            splashCooldownTimer = waterSplashCooldown;
            pinchAnimTimer = 0.35f;
        }
    }

    private void UpdateAnimation()
    {
        if (pinchAnimTimer > 0f)
        {
            pinchAnimTimer -= Time.deltaTime;
            if (idleFrame1 != null)
            {
                spriteRenderer.sprite = idleFrame1;
            }

            if (pinchAnimTimer <= 0f && pinchBadge != null)
            {
                pinchBadge.SetActive(false);
            }

            return;
        }

        animTimer += Time.deltaTime;
        bool useFrame1 = Mathf.FloorToInt(animTimer / Mathf.Max(0.08f, idleSwapInterval)) % 2 == 1;
        if (useFrame1 && idleFrame1 != null)
        {
            spriteRenderer.sprite = idleFrame1;
        }
        else if (idleFrame0 != null)
        {
            spriteRenderer.sprite = idleFrame0;
        }
    }
}
