using UnityEngine;

public class UpstreamStreamVFX : MonoBehaviour
{
    [SerializeField] private TopdownPlayerController player;
    [SerializeField] private ParticleSystem[] streamSystems;
    [SerializeField] private float smoothRate = 5f;

    private float smoothedMultiplier = 1f;

    private void Update()
    {
        if (player == null || streamSystems == null)
        {
            return;
        }

        float target = Mathf.Clamp(player.CurrentMultiplier, 0.4f, 2.5f);
        smoothedMultiplier = Mathf.Lerp(smoothedMultiplier, target, smoothRate * Time.deltaTime);

        for (int i = 0; i < streamSystems.Length; i++)
        {
            ParticleSystem ps = streamSystems[i];
            if (ps == null)
            {
                continue;
            }

            ParticleSystem.MainModule main = ps.main;
            main.simulationSpeed = smoothedMultiplier;
        }
    }
}
