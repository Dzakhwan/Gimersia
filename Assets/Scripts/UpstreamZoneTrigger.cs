using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class UpstreamZoneTrigger : MonoBehaviour
{
    public enum ZoneKind
    {
        Checkpoint,
        Goal,
        SweptAwayHazard
    }

    [SerializeField] private ZoneKind kind = ZoneKind.Checkpoint;
    [SerializeField] private Color activatedTint = new Color(0.35f, 1f, 0.65f, 1f);

    private bool activated;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out UpstreamHealth health))
        {
            return;
        }

        switch (kind)
        {
            case ZoneKind.Checkpoint:
                if (!activated)
                {
                    activated = true;
                    health.SetCheckpoint(transform.position);
                    if (TryGetComponent(out SpriteRenderer sr))
                    {
                        sr.color = activatedTint;
                    }
                }
                break;

            case ZoneKind.Goal:
                health.ReachGoal();
                break;

            case ZoneKind.SweptAwayHazard:
                health.TakeDamage(Vector2.zero, true);
                break;
        }
    }
}
