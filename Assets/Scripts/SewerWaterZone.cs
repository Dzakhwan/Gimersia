using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SewerWaterZone : MonoBehaviour
{
    [SerializeField] private float currentMultiplier = 0.75f;
    [SerializeField] private string zoneLabel = "Selokan";
    [SerializeField] private bool setsCheckpoint = true;

    private Collider2D zoneCollider;

    public float CurrentMultiplier => currentMultiplier;
    public string ZoneLabel => zoneLabel;

    private void Awake()
    {
        zoneCollider = GetComponent<Collider2D>();
        zoneCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out TopdownPlayerController player))
        {
            player.EnterWaterZone(this);
        }

        if (setsCheckpoint && other.TryGetComponent(out UpstreamHealth health))
        {
            Vector3 cp = other.transform.position;
            if (zoneCollider != null)
            {
                cp.x = zoneCollider.bounds.center.x;
                cp.y = Mathf.Clamp(cp.y, zoneCollider.bounds.min.y + 0.6f, zoneCollider.bounds.max.y - 0.6f);
            }
            health.SetCheckpoint(cp);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out TopdownPlayerController player))
        {
            player.ExitWaterZone(this);
        }
    }
}
