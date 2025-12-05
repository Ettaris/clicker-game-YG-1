using UnityEngine;
using System.Collections.Generic;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(-3f, 3f)] public float pitch = 1f;
        public bool randomizePitch;
        [Range(0f, 0.3f)] public float pitchRange = 0.1f;
    }

    [Header("Sound Library")]
    public List<Sound> sounds = new List<Sound>();

    private AudioSource audioSource;

    void Awake()
    {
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

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlaySound(string soundName)
    {
        Sound s = sounds.Find(x => x.name == soundName);
        if (s == null)
        {
            Debug.LogWarning($"[SFXManager] Sound '{soundName}' not found!");
            return;
        }

        float pitch = s.pitch;
        if (s.randomizePitch)
            pitch += Random.Range(-s.pitchRange, s.pitchRange);

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(s.clip, s.volume);
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip, volume);
    }

    public void SetVolume(float newVolume)
    {
        audioSource.volume = Mathf.Clamp01(newVolume);
    }

    public void PlayRandom(AudioClip[] clips, float volume = 1f)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        Sound s = sounds.Find(x => x.clip == clip);
        audioSource.pitch = 1f + Random.Range(-s.pitchRange, s.pitchRange);
        audioSource.PlayOneShot(clip, volume);
    }
}
