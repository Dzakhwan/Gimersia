using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SeaCheckpointZone : MonoBehaviour
{
    [SerializeField] private SpriteRenderer visualMarker;
    [SerializeField] private Color inactiveColor = new Color(0.25f, 0.78f, 1f, 0.45f);
    [SerializeField] private Color activeColor = new Color(0.3f, 1f, 0.65f, 0.78f);

    private bool activated;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (visualMarker != null)
        {
            visualMarker.color = inactiveColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.TryGetComponent(out PlayerHealth health))
        {
            return;
        }

        activated = true;
        health.SetCheckpoint(transform.position);
        if (visualMarker != null)
        {
            visualMarker.color = activeColor;
        }
    }
}
