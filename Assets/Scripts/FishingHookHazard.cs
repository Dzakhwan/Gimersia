using UnityEngine;

public class FishingHookHazard : MonoBehaviour
{
    public enum HookMotionMode
    {
        GentleBob,
        DropAndReel
    }

    [Header("Motion")]
    [SerializeField] private HookMotionMode motionMode = HookMotionMode.GentleBob;
    [SerializeField] private float bobAmplitude = 0.35f;
    [SerializeField] private float bobFrequency = 1.4f;
    [SerializeField] private float swayAngle = 3.5f;
    [SerializeField] private float swayFrequency = 1.1f;

    [Header("Drop and Reel Motion")]
    [SerializeField] private float topRestY = 4.6f;
    [SerializeField] private float bottomDepthY = -2.6f;
    [SerializeField] private float dropSpeed = 3.4f;
    [SerializeField] private float reelSpeed = 2.6f;
    [SerializeField] private float holdDuration = 0.9f;
    [SerializeField] private float cyclePhaseOffset = 0f;

    private float baseX;
    private float baseY;
    private float baseZ;
    private float phaseOffset;
    private float cycleDuration;
    private float dropTime;
    private float reelTime;

    private void Awake()
    {
        Vector3 p = transform.position;
        baseX = p.x;
        baseY = p.y;
        baseZ = p.z;
        phaseOffset = cyclePhaseOffset > 0f ? cyclePhaseOffset : Mathf.Abs(baseX) * 0.43f;

        if (motionMode == HookMotionMode.DropAndReel)
        {
            float travel = Mathf.Max(0.2f, topRestY - bottomDepthY);
            dropTime = travel / Mathf.Max(0.2f, dropSpeed);
            reelTime = travel / Mathf.Max(0.2f, reelSpeed);
            cycleDuration = dropTime + holdDuration + reelTime + holdDuration;
        }
    }

    private void Update()
    {
        float y = baseY;
        if (motionMode == HookMotionMode.GentleBob)
        {
            y = baseY + Mathf.Sin(Time.time * bobFrequency + phaseOffset) * bobAmplitude;
        }
        else if (cycleDuration > 0f)
        {
            float t = (Time.time + phaseOffset) % cycleDuration;
            if (t < dropTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / dropTime);
                y = Mathf.Lerp(topRestY, bottomDepthY, u);
            }
            else if (t < dropTime + holdDuration)
            {
                y = bottomDepthY;
            }
            else if (t < dropTime + holdDuration + reelTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, (t - dropTime - holdDuration) / reelTime);
                y = Mathf.Lerp(bottomDepthY, topRestY, u);
            }
            else
            {
                y = topRestY;
            }
        }

        transform.position = new Vector3(baseX, y, baseZ);
        float angle = Mathf.Sin(Time.time * swayFrequency + phaseOffset) * swayAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeDamage();
        }
    }
}
