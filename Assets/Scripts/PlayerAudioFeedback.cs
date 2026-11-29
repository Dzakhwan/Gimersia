using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudioFeedback : MonoBehaviour
{
    [SerializeField] private AudioClip enterWaterSfx;
    [SerializeField] private AudioClip exitWaterSfx;
    [SerializeField] private AudioClip[] splashSfx = new AudioClip[3];
    [SerializeField] private bool randomizeSplashSfx = true;
    [SerializeField] private float splashPitch = 1.15f;

    private AudioSource audioSource;
    private PlayerMove playerMove;
    private int nextSplashIndex;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.pitch = splashPitch;
        playerMove = GetComponent<PlayerMove>();
    }

    private void Update()
    {
        if (playerMove == null || splashSfx == null || splashSfx.Length == 0)
        {
            return;
        }

        if (!playerMove.IsInWater)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.loop = true;
                audioSource.clip = GetSplashClip();
                audioSource.Play();
            }
        }
        else if (audioSource.loop)
        {
            audioSource.loop = false;
            audioSource.Stop();
            audioSource.clip = null;
        }
    }

    private AudioClip GetSplashClip()
    {
        return randomizeSplashSfx ? splashSfx[Random.Range(0, splashSfx.Length)] : splashSfx[nextSplashIndex++ % splashSfx.Length];
    }

    private void OnEnable()
    {
        if (playerMove == null) return;
        playerMove.OnEnteredWater += PlayEnterWater;
        playerMove.OnExitedWater += PlayExitWater;
        playerMove.OnDolphinJump += PlaySplash;
    }

    private void OnDisable()
    {
        if (playerMove == null) return;
        playerMove.OnEnteredWater -= PlayEnterWater;
        playerMove.OnExitedWater -= PlayExitWater;
        playerMove.OnDolphinJump -= PlaySplash;
    }

    public void PlayEnterWater() => Play(enterWaterSfx);
    public void PlayExitWater() => Play(exitWaterSfx);

    public void PlaySplash()
    {
        if (splashSfx == null || splashSfx.Length == 0) return;
        AudioClip clip = randomizeSplashSfx ? splashSfx[Random.Range(0, splashSfx.Length)] : splashSfx[nextSplashIndex++ % splashSfx.Length];
        Play(clip);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }
}
