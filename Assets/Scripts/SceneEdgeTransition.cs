using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class SceneEdgeTransition : MonoBehaviour
{
    [SerializeField] private string targetScene = "Level1_Taman";
    [SerializeField] private float armDelay = 0.4f;

    private bool isLoading;
    private float armedAt;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        armedAt = Time.time + armDelay;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading || Time.time < armedAt)
        {
            return;
        }

        if (!other.TryGetComponent(out PlayerMove _) && !other.TryGetComponent(out TopdownPlayerController _))
        {
            return;
        }

        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(targetScene);
    }
}
