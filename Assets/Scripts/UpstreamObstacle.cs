using UnityEngine;

public class UpstreamObstacle : MonoBehaviour
{
    [Header("Motion")]
    [SerializeField] private Vector2 driftVelocity;
    [SerializeField] private float swayAmplitude;
    [SerializeField] private float swayFrequency = 1.2f;
    [SerializeField] private float spinSpeed;
    [SerializeField] private float wrapBottomY;
    [SerializeField] private float wrapTopY;

    [Header("Hazard & Impact")]
    [SerializeField] private bool dealsDamage;
    [SerializeField] private float knockbackForce = 7.5f;
    [SerializeField] private float pullStrength;

    private Vector3 initialPosition;
    private float swayPhase;

    private void Awake()
    {
        initialPosition = transform.position;
        swayPhase = initialPosition.y * 0.7f;
    }

    private void Update()
    {
        if (Mathf.Abs(spinSpeed) > 0.01f)
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }

        Vector3 nextPos = transform.position + (Vector3)(driftVelocity * Time.deltaTime);

        if (swayAmplitude > 0.001f)
        {
            nextPos.x = initialPosition.x + Mathf.Sin((Time.time * swayFrequency) + swayPhase) * swayAmplitude;
        }

        if (wrapTopY > wrapBottomY && nextPos.y < wrapBottomY)
        {
            nextPos.y = wrapTopY;
        }

        transform.position = nextPos;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleContact(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleContact(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (pullStrength <= 0.01f)
        {
            return;
        }

        if (other.TryGetComponent(out Rigidbody2D targetRb))
        {
            Vector2 toCenter = ((Vector2)transform.position - targetRb.position).normalized;
            targetRb.AddForce(toCenter * pullStrength, ForceMode2D.Force);
        }
    }

    private void HandleContact(Collider2D other)
    {
        if (!dealsDamage || !other.TryGetComponent(out UpstreamHealth health))
        {
            return;
        }

        Vector2 pushDir = ((Vector2)other.transform.position - (Vector2)transform.position);
        pushDir.y = Mathf.Min(pushDir.y, -0.35f);
        if (pushDir.sqrMagnitude < 0.01f)
        {
            pushDir = Vector2.down;
        }

        health.TakeDamage(pushDir.normalized * knockbackForce);
    }
}
