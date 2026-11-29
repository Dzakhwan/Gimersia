using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LevelMusicController : MonoBehaviour
{
    [Header("Music Clips")]
    [SerializeField] private AudioClip gameplayBgmClip;
    [SerializeField] private AudioClip loseMusicClip;
    [SerializeField] private AudioClip winMusicClip;

    [Header("Volumes")]
    [SerializeField] private float bgmVolume = 0.52f;
    [SerializeField] private float pausedBgmVolume = 0.16f;
    [SerializeField] private float endMusicVolume = 0.8f;

    public bool IsEnded { get; private set; }
    public AudioSource AudioSource => audioSource;

    private AudioSource audioSource;
    private PlayerHealth playerHealth;
    private UpstreamHealth upstreamHealth;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        upstreamHealth = FindAnyObjectByType<UpstreamHealth>();

        if (playerHealth != null)
        {
            playerHealth.OnGameOver += HandleGameOver;
            playerHealth.OnLevelCompleted += HandleLevelCompleted;
        }

        if (upstreamHealth != null)
        {
            upstreamHealth.OnGameOver += HandleGameOver;
            upstreamHealth.OnLevelCompleted += HandleLevelCompleted;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnGameOver -= HandleGameOver;
            playerHealth.OnLevelCompleted -= HandleLevelCompleted;
        }

        if (upstreamHealth != null)
        {
            upstreamHealth.OnGameOver -= HandleGameOver;
            upstreamHealth.OnLevelCompleted -= HandleLevelCompleted;
        }
    }

    private void Start()
    {
        PlayGameplayBgm();
    }

    private void Update()
    {
        if (IsEnded || audioSource == null || !audioSource.isPlaying)
        {
            return;
        }

        audioSource.volume = Time.timeScale <= 0.01f ? pausedBgmVolume : bgmVolume;
    }

    private void PlayGameplayBgm()
    {
        if (gameplayBgmClip == null || audioSource == null)
        {
            return;
        }

        IsEnded = false;
        audioSource.Stop();
        audioSource.clip = gameplayBgmClip;
        audioSource.loop = true;
        audioSource.volume = bgmVolume;
        audioSource.Play();
    }

    private void HandleGameOver()
    {
        PlayEndTrack(loseMusicClip);
    }

    private void HandleLevelCompleted()
    {
        PlayEndTrack(winMusicClip);
    }

    private void PlayEndTrack(AudioClip clip)
    {
        if (IsEnded || audioSource == null)
        {
            return;
        }

        IsEnded = true;
        audioSource.Stop();

        if (clip == null)
        {
            return;
        }

        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.volume = endMusicVolume;
        audioSource.Play();
    }
}
