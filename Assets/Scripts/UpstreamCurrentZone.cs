using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class UpstreamCurrentZone : MonoBehaviour
{
    [SerializeField] private float currentMultiplier = 1.85f;
    [SerializeField] private Vector2 flowDirection = Vector2.down;
    [SerializeField] private string zoneLabel = "RAPIDS";

    public float CurrentMultiplier => currentMultiplier;
    public Vector2 FlowDirection => flowDirection;
    public string ZoneLabel => zoneLabel;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out TopdownPlayerController player))
        {
            player.EnterCurrentZone(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out TopdownPlayerController player))
        {
            player.ExitCurrentZone(this);
        }
    }
}
