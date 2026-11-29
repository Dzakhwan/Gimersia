using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FishAudioController : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip[] flopClips;
    [SerializeField] private AudioClip enterWaterClip;
    [SerializeField] private AudioClip exitWaterClip;

    [Header("Timing & Mix")]
    [SerializeField] private float flopInterval = 0.58f;
    [SerializeField] private float minMoveSpeedForFlop = 0.35f;
    [SerializeField] private float flopVolume = 0.85f;
    [SerializeField] private float waterSplashVolume = 0.9f;
    [SerializeField] private float minPitch = 0.94f;
    [SerializeField] private float maxPitch = 1.06f;

    private AudioSource audioSource;
    private PlayerMove playerMove;
    private TopdownPlayerController topdownPlayer;

    private bool initialized;
    private float startupMuteTimer = 0.15f;
    private bool wasInWater;
    private float nextFlopAllowedTime;
    private float nextExitWaterAllowedTime;
    private int lastFlopIndex = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        playerMove = GetComponent<PlayerMove>();
        topdownPlayer = GetComponent<TopdownPlayerController>();
    }

    private void OnEnable()
    {
        if (playerMove != null)
        {
            playerMove.OnLandJump += HandleLandJump;
            playerMove.OnDolphinJump += HandleDolphinJump;
        }
    }

    private void OnDisable()
    {
        if (playerMove != null)
        {
            playerMove.OnLandJump -= HandleLandJump;
            playerMove.OnDolphinJump -= HandleDolphinJump;
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (startupMuteTimer > 0f)
        {
            startupMuteTimer -= Time.deltaTime;
            wasInWater = ReadIsInWater();
            return;
        }

        bool isInWater = ReadIsInWater();
        if (!initialized)
        {
            initialized = true;
            wasInWater = isInWater;
            return;
        }

        if (!wasInWater && isInWater)
        {
            PlaySplash(enterWaterClip);
        }
        else if (wasInWater && !isInWater)
        {
            TryPlayExitWater();
        }

        wasInWater = isInWater;

        if (ShouldPlayLandFlop(isInWater) && Time.time >= nextFlopAllowedTime)
        {
            PlayRandomFlop();
        }
    }

    private void HandleLandJump()
    {
        if (!initialized || Time.timeScale <= 0f)
        {
            return;
        }

        if (Time.time >= nextFlopAllowedTime)
        {
            PlayRandomFlop();
        }
    }

    private void HandleDolphinJump()
    {
        if (!initialized || Time.timeScale <= 0f)
        {
            return;
        }

        TryPlayExitWater();
    }

    private bool ReadIsInWater()
    {
        if (playerMove != null)
        {
            return playerMove.IsInWater;
        }

        if (topdownPlayer != null)
        {
            return topdownPlayer.IsInWater;
        }

        return false;
    }

    private bool ShouldPlayLandFlop(bool isInWater)
    {
        if (isInWater)
        {
            return false;
        }

        if (playerMove != null)
        {
            return playerMove.IsGrounded && Mathf.Abs(playerMove.Velocity.x) >= minMoveSpeedForFlop;
        }

        if (topdownPlayer != null)
        {
            return topdownPlayer.Velocity.magnitude >= minMoveSpeedForFlop;
        }

        return false;
    }

    private void TryPlayExitWater()
    {
        if (Time.time < nextExitWaterAllowedTime)
        {
            return;
        }

        nextExitWaterAllowedTime = Time.time + 0.25f;
        PlaySplash(exitWaterClip);
    }

    private void PlaySplash(AudioClip clip)
    {
        if (clip == null || audioSource == null)
        {
            return;
        }

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip, waterSplashVolume);
    }

    private void PlayRandomFlop()
    {
        if (flopClips == null || flopClips.Length == 0 || audioSource == null)
        {
            return;
        }

        int index = Random.Range(0, flopClips.Length);
        if (flopClips.Length > 1 && index == lastFlopIndex)
        {
            index = (index + 1 + Random.Range(0, flopClips.Length - 1)) % flopClips.Length;
        }

        lastFlopIndex = index;
        AudioClip clip = flopClips[index];
        if (clip == null)
        {
            return;
        }

        nextFlopAllowedTime = Time.time + flopInterval;
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip, flopVolume);
    }
}
