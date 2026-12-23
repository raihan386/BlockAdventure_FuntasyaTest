using TMPro;
using UnityEngine;

public class Scores : MonoBehaviour
{
    public TMP_Text scoreText;

    private int _currentScores;

    private void Start()
    {
        _currentScores = 0;
        UpdateScoreText();
    }

    private void OnEnable()
    {
        GameEvents.AddScores += AddScores;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= AddScores;
    }

    private void AddScores(int scores)
    {
        _currentScores += scores;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = _currentScores.ToString();
        }
    }
}