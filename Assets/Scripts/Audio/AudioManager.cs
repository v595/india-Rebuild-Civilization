using UnityEngine;

// SFX are synthesized at runtime (sine-wave tones) so no external audio assets are
// required. Assign backgroundMusic in the Inspector to loop your own royalty-free
// track once you have one — this script won't fetch or generate music itself.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float musicVolume = 0.4f;
    [Range(0f, 1f)] public float sfxVolume = 0.6f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private AudioClip buildClip;
    private AudioClip disasterClip;
    private AudioClip electionClip;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;

        buildClip = GenerateTone(660f, 0.08f);
        disasterClip = GenerateSiren();
        electionClip = GenerateChime();
    }

    void Start()
    {
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }

    public void PlayBuildSound() => sfxSource.PlayOneShot(buildClip, sfxVolume);
    public void PlayDisasterAlert() => sfxSource.PlayOneShot(disasterClip, sfxVolume);
    public void PlayElectionChime() => sfxSource.PlayOneShot(electionClip, sfxVolume);

    AudioClip GenerateTone(float frequency, float duration, int sampleRate = 44100)
    {
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (t / duration);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope;
        }

        AudioClip clip = AudioClip.Create("tone", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerateSiren(int sampleRate = 44100)
    {
        float duration = 0.6f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float freq = 440f + Mathf.Sin(t * 12f) * 120f;
            float envelope = 1f - (t / duration);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope;
        }

        AudioClip clip = AudioClip.Create("siren", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerateChime(int sampleRate = 44100)
    {
        float[] notes = { 523.25f, 659.25f, 783.99f };
        float noteLength = 0.15f;
        int sampleCount = Mathf.CeilToInt(sampleRate * noteLength * notes.Length);
        float[] samples = new float[sampleCount];

        for (int n = 0; n < notes.Length; n++)
        {
            int noteSamples = Mathf.CeilToInt(sampleRate * noteLength);
            for (int i = 0; i < noteSamples; i++)
            {
                int idx = n * noteSamples + i;
                if (idx >= sampleCount) break;
                float t = (float)i / sampleRate;
                float envelope = 1f - (t / noteLength);
                samples[idx] = Mathf.Sin(2f * Mathf.PI * notes[n] * t) * envelope;
            }
        }

        AudioClip clip = AudioClip.Create("chime", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
