using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Source Settings")]
    public AudioSource musicSource;

    [Header("Music Tracks")]
    public float startVolume = 0.5f;
    public AudioClip[] backgroundTracks;


    private int currentTrackIndex = -1;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (backgroundTracks.Length > 0)
            PlayRandomTrack(volume: startVolume);
    }

    public void PlayRandomTrack(float fadeDuration = 1f, float volume = 1f)
    {
        if (backgroundTracks.Length == 0) return;

        int newIndex;
        do
        {
            newIndex = Random.Range(0, backgroundTracks.Length);
        } while (newIndex == currentTrackIndex && backgroundTracks.Length > 1);

        currentTrackIndex = newIndex;
        AudioClip newTrack = backgroundTracks[newIndex];

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeToTrack(newTrack, fadeDuration, volume));
    }

    private IEnumerator FadeToTrack(AudioClip newTrack, float duration, float volume)
    {
        if (musicSource.isPlaying)
        {
            float startVol = musicSource.volume;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                musicSource.volume = Mathf.Lerp(startVol, 0, t / duration);
                yield return null;
            }
        }

        musicSource.clip = newTrack;
        musicSource.volume = volume;
        musicSource.Play();

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0, 1, t / duration);
            yield return null;
        }
        musicSource.volume = 1;
    }

    public void StopMusic(float fadeDuration = 1f)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        StartCoroutine(FadeOut(fadeDuration));
    }

    private IEnumerator FadeOut(float duration)
    {
        float startVol = musicSource.volume;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVol, 0, t / duration);
            yield return null;
        }
        musicSource.Stop();
    }
}

