using System.Collections;
using TMPro;
using UnityEngine;

public class GameOverPopup : MonoBehaviour
{
    public GameObject gameOverPopup;
    public GameObject loosePopup;
    public GameObject newBestScorePopup;
    public TMP_Text finalScoreText;

    private void Start()
    {
        gameOverPopup.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.GameOver -= OnGameOver;
    }

    private void OnGameOver(bool newBestScore)
    {
        gameOverPopup.SetActive(true);
        loosePopup.SetActive(!newBestScore);
        newBestScorePopup.SetActive(newBestScore);

        if (finalScoreText != null)
        {
            Scores scores = FindFirstObjectByType<Scores>();
            if (scores != null)
            {
                finalScoreText.text = scores.CurrentScore.ToString();
            }
        }

        StartCoroutine(PopInPopup());
    }

    private IEnumerator PopInPopup()
    {
        Transform panel = gameOverPopup.transform;
        float elapsed = 0f;
        float duration = 0.25f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float s = Mathf.Lerp(0.75f, 1f, t) + Mathf.Sin(t * Mathf.PI) * 0.08f;
            panel.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        panel.localScale = Vector3.one;
    }
}