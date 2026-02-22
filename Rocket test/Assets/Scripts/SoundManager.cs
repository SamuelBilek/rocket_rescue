using UnityEngine;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioClip _ambiance;
    [SerializeField] private AudioClip _spookyAmbiance;
    [SerializeField] private AudioClip _menuMusic;

    private AudioSource _ambientSource;
    private AudioSource _musicSource;
    private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        _ambientSource = gameObject.AddComponent<AudioSource>();
        _musicSource = gameObject.AddComponent<AudioSource>();
        // Ensure looping as needed
        _musicSource.loop = true;
        _ambientSource.loop = true;
    }

    /// <summary>
    /// Plays the specified music track if it's not already playing.
    /// </summary>
    public void PlayMusic(AudioClip clip)
    {
        if (_musicSource.clip == clip && _musicSource.isPlaying)
            return;

        _musicSource.clip = clip;
        _musicSource.Play();
    }

    public void PlayMenuMusic()
    {
        PlayMusic(_menuMusic);
    }

    /// <summary>
    /// Stops music playback.
    /// </summary>
    public void StopMusic()
    {
        _musicSource.Stop();
    }

    /// <summary>
    /// Plays a one-shot sound effect.
    /// </summary>
    public void PlaySFX(AudioClip clip, AudioSource sfxSource)
    {
        sfxSource.PlayOneShot(clip);
    }

    /// <summary>
    /// Plays or continues a looping continuous sound. Won't restart if already playing.
    /// </summary>
    public void PlayContinuousSound(AudioClip clip, AudioSource sfxSource)
    {
        sfxSource.loop = true;
        if (sfxSource.clip == clip && sfxSource.isPlaying)
            return;

        sfxSource.clip = clip;
        sfxSource.Play();
    }

    public void PlayAmbiance()
    {
        PlayContinuousSound(_ambiance, _ambientSource);
    }

    public void PlaySpookyAmbiance()
    {
        PlayContinuousSound(_spookyAmbiance, _ambientSource);
    }

    public void StopAmbiance()
    {
        _ambientSource.Stop();
    }

    /// <summary>
    /// Stops the continuous sound.
    /// </summary>
    public void StopContinuousSound(AudioSource sfxSource)
    {
        sfxSource.Stop();
    }

    public void FadeOutContinuousSound(AudioSource sfxSource, float duration)
    {
        StartCoroutine(FadeOutRoutine(sfxSource, duration));
    }

    private IEnumerator FadeOutRoutine(AudioSource source, float duration)
    {
        if (!source.isPlaying)
            yield break;

        float startVolume = source.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (source.volume > startVolume)
            {
                yield break;
            }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curveValue = fadeCurve.Evaluate(t);
            source.volume = startVolume * curveValue;
            yield return null;
        }

        source.volume = 0f;
        source.Stop();
        source.volume = startVolume;
    }
}
