using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class GameFeelManager : MonoBehaviour
{
    public static GameFeelManager Instance { get; private set; }

    [Header("References")]
    public RectTransform scoreWindow;
    public Transform particleParent;

    private Camera _mainCamera;
    private Vector3 _cameraStartPos;
    private Coroutine _shakeRoutine;

    private Bloom _bloom;
    private float _baseBloomIntensity = 0.4f;
    private Coroutine _bloomRoutine;

    private Coroutine _scorePunchRoutine;
    private Vector3 _scoreBaseScale = Vector3.one;

    private void Awake()
    {
        Instance = this;
        _mainCamera = Camera.main;
        if (_mainCamera != null) _cameraStartPos = _mainCamera.transform.localPosition;
        if (scoreWindow != null) _scoreBaseScale = scoreWindow.localScale;

        Volume globalVol = FindFirstObjectByType<Volume>();
        if (globalVol != null && globalVol.profile != null && globalVol.profile.TryGet(out Bloom bloom))
        {
            _bloom = bloom;
            _baseBloomIntensity = _bloom.intensity.value;
        }
    }

    private void OnEnable()
    {
        GameEvents.AddScores += OnScoreAdded;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= OnScoreAdded;
        if (_bloom != null) _bloom.intensity.value = _baseBloomIntensity;
    }

    private void OnScoreAdded(int _)
    {
        PunchScore();
    }

    public void OnBlockPlaced()
    {
        ShakeCamera(0.04f, 0.08f);
    }

    public void OnLinesCleared(int linesCleared)
    {
        if (linesCleared >= 2)
        {
            ShakeCamera(0.22f, 0.26f);
            PulseBloom(1.35f, 0.35f);
        }
        else
        {
            ShakeCamera(0.12f, 0.18f);
            PulseBloom(0.95f, 0.25f);
        }
    }

    public void OnColorBonus()
    {
        ShakeCamera(0.28f, 0.32f);
        PulseBloom(1.6f, 0.45f);
    }

    public void ShakeCamera(float intensity, float duration)
    {
        if (_mainCamera == null) return;
        if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
        _shakeRoutine = StartCoroutine(ShakeRoutine(intensity, duration));
    }

    private IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * (intensity * damper);
            _mainCamera.transform.localPosition = _cameraStartPos + new Vector3(offset.x, offset.y, 0f);
            yield return null;
        }
        _mainCamera.transform.localPosition = _cameraStartPos;
    }

    public void PulseBloom(float peakIntensity, float duration)
    {
        if (_bloom == null) return;
        if (_bloomRoutine != null) StopCoroutine(_bloomRoutine);
        _bloomRoutine = StartCoroutine(BloomPulseRoutine(peakIntensity, duration));
    }

    private IEnumerator BloomPulseRoutine(float peak, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _bloom.intensity.value = Mathf.Lerp(peak, _baseBloomIntensity, t * t);
            yield return null;
        }
        _bloom.intensity.value = _baseBloomIntensity;
    }

    public void PunchScore()
    {
        if (scoreWindow == null) return;
        if (_scorePunchRoutine != null) StopCoroutine(_scorePunchRoutine);
        _scorePunchRoutine = StartCoroutine(ScorePunchRoutine());
    }

    private IEnumerator ScorePunchRoutine()
    {
        float elapsed = 0f;
        float duration = 0.22f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scaleBoost = 1f + Mathf.Sin(t * Mathf.PI) * 0.22f;
            scoreWindow.localScale = _scoreBaseScale * scaleBoost;
            yield return null;
        }
        scoreWindow.localScale = _scoreBaseScale;
    }

    public void SpawnSquareBurst(Vector3 worldPos, Config.SquareColor squareColor)
    {
        Transform parent = particleParent != null ? particleParent : transform;
        Color burstColor = MapSquareColor(squareColor);

        for (int i = 0; i < 5; i++)
        {
            GameObject pObj = new GameObject("BurstParticle", typeof(RectTransform), typeof(Image));
            pObj.transform.SetParent(parent, false);
            pObj.transform.position = worldPos;

            RectTransform rt = pObj.GetComponent<RectTransform>();
            float size = Random.Range(16f, 28f);
            rt.sizeDelta = new Vector2(size, size);

            Image img = pObj.GetComponent<Image>();
            img.color = burstColor;
            img.raycastTarget = false;

            Vector2 vel = Random.insideUnitCircle.normalized * Random.Range(160f, 340f);
            StartCoroutine(AnimateParticle(rt, img, vel, Random.Range(0.32f, 0.5f)));
        }
    }

    private IEnumerator AnimateParticle(RectTransform rt, Image img, Vector2 velocity, float duration)
    {
        float elapsed = 0f;
        float rotSpeed = Random.Range(-360f, 360f);
        Color startColor = img.color;

        while (elapsed < duration && rt != null)
        {
            float dt = Time.deltaTime;
            elapsed += dt;
            float t = Mathf.Clamp01(elapsed / duration);

            velocity.y -= 500f * dt;
            rt.anchoredPosition += velocity * dt;
            rt.Rotate(0f, 0f, rotSpeed * dt);
            rt.localScale = Vector3.one * (1f - t);

            Color c = startColor;
            c.a = 1f - t;
            img.color = c;

            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private Color MapSquareColor(Config.SquareColor color)
    {
        switch (color)
        {
            case Config.SquareColor.Blue: return new Color(0.2f, 0.6f, 1f);
            case Config.SquareColor.Orange: return new Color(1f, 0.58f, 0.15f);
            case Config.SquareColor.Mint: return new Color(0.18f, 0.72f, 0.68f);
            case Config.SquareColor.Yellow: return new Color(1f, 0.85f, 0.2f);
            case Config.SquareColor.Green: return new Color(0.45f, 0.85f, 0.25f);
            case Config.SquareColor.Pink: return new Color(1f, 0.42f, 0.7f);
            case Config.SquareColor.Purple: return new Color(0.68f, 0.35f, 0.95f);
            default: return Color.white;
        }
    }
}