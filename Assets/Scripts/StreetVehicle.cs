using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class StreetVehicle : MonoBehaviour
{
    [SerializeField] private float speedY = 9f;
    [SerializeField] private float wrapMinY = -10f;
    [SerializeField] private float wrapMaxY = 72f;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        pos.y += speedY * Time.deltaTime;

        if (speedY > 0f && pos.y > wrapMaxY)
        {
            pos.y = wrapMinY;
        }
        else if (speedY < 0f && pos.y < wrapMinY)
        {
            pos.y = wrapMaxY;
        }

        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out UpstreamHealth health))
        {
            health.TakeDamage(Vector2.zero, true);
        }
    }
}
