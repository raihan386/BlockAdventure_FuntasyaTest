using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private const string MutePrefKey = "SoundMuted";

    private AudioSource _sfxSource;
    private bool _isMuted;
    private int _comboStep;

    private AudioClip _pickupClip;
    private AudioClip _placeClip;
    private AudioClip _invalidClip;
    private AudioClip _clearClip;
    private AudioClip _bonusClip;
    private AudioClip _gameOverClip;
    private AudioClip _clickClip;

    public bool IsMuted => _isMuted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
        _isMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;

        GenerateAllClips();
    }

    public void ToggleMute()
    {
        _isMuted = !_isMuted;
        PlayerPrefs.SetInt(MutePrefKey, _isMuted ? 1 : 0);
        PlayerPrefs.Save();

        if (!_isMuted) PlayClick();
    }

    public void PlayPickup() => PlayOneShot(_pickupClip, 0.45f, Random.Range(0.96f, 1.05f));
    public void PlayPlace() => PlayOneShot(_placeClip, 0.6f, Random.Range(0.95f, 1.05f));
    public void PlayInvalid() => PlayOneShot(_invalidClip, 0.5f, 1f);
    public void PlayClick() => PlayOneShot(_clickClip, 0.45f, 1f);
    public void PlayBonus() => PlayOneShot(_bonusClip, 0.7f, 1f);
    public void PlayGameOver() => PlayOneShot(_gameOverClip, 0.65f, 1f);

    public void ResetCombo() => _comboStep = 0;

    public void PlayLineClear(int linesCleared)
    {
        _comboStep = Mathf.Min(_comboStep + 1, 8);
        float pitch = 1f + (_comboStep - 1) * 0.08f + (linesCleared > 1 ? 0.1f : 0f);
        PlayOneShot(_clearClip, 0.75f, pitch);
    }

    private void PlayOneShot(AudioClip clip, float volume, float pitch)
    {
        if (_isMuted || clip == null || _sfxSource == null) return;
        _sfxSource.pitch = pitch;
        _sfxSource.PlayOneShot(clip, volume);
    }

    private void GenerateAllClips()
    {
        _pickupClip = CreateSweepClip("Pickup", 0.07f, 420f, 680f);
        _placeClip = CreateSweepClip("Place", 0.09f, 260f, 150f);
        _invalidClip = CreateSweepClip("Invalid", 0.14f, 190f, 110f);
        _clickClip = CreateSweepClip("Click", 0.05f, 600f, 820f);
        _clearClip = CreateChordClip("Clear", 0.28f, new[] { 523.25f, 659.25f, 783.99f });
        _bonusClip = CreateArpeggioClip("Bonus", 0.45f, new[] { 523.25f, 659.25f, 783.99f, 1046.5f });
        _gameOverClip = CreateArpeggioClip("GameOver", 0.55f, new[] { 392f, 349.23f, 311.13f, 261.63f });
    }

    private AudioClip CreateSweepClip(string name, float duration, float startFreq, float endFreq)
    {
        int sampleRate = 44100;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += 2f * Mathf.PI * freq / sampleRate;
            float env = Mathf.Sin(t * Mathf.PI) * (1f - t);
            data[i] = Mathf.Sin(phase) * env;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip CreateChordClip(string name, float duration, float[] freqs)
    {
        int sampleRate = 44100;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Pow(1f - t, 1.5f);
            float val = 0f;
            foreach (float f in freqs)
            {
                val += Mathf.Sin(2f * Mathf.PI * f * ((float)i / sampleRate));
            }
            data[i] = (val / freqs.Length) * env;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip CreateArpeggioClip(string name, float duration, float[] freqs)
    {
        int sampleRate = 44100;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        float[] data = new float[samples];
        int stepSamples = samples / freqs.Length;

        for (int i = 0; i < samples; i++)
        {
            int noteIdx = Mathf.Min(i / stepSamples, freqs.Length - 1);
            float localT = (float)(i % stepSamples) / stepSamples;
            float env = Mathf.Sin(localT * Mathf.PI) * (1f - localT * 0.5f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freqs[noteIdx] * ((float)i / sampleRate)) * env;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}