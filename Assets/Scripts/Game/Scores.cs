using System.Collections;
using TMPro;
using UnityEngine;

[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public TMP_Text scoreText;
    public SquareTextureData squareTextureData;

    private bool _newBestScore = false;
    private BestScoreData _bestScore = new BestScoreData();
    private int _currentScores;
    public int CurrentScore => _currentScores;

    private const string BestScoreKey = "bsdata";

    private void Awake()
    {
        if (BinaryDataStream.Exist(BestScoreKey))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    private void Start()
    {
        _currentScores = 0;
        _newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();
    }

    private void OnEnable()
    {
        GameEvents.AddScores += AddScores;
        GameEvents.GameOver += SaveBestScores;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= AddScores;
        GameEvents.GameOver -= SaveBestScores;
    }

    public void SaveBestScores(bool newBestScores)
    {
        if (_newBestScore)
        {
            BinaryDataStream.Save<BestScoreData>(_bestScore, BestScoreKey);
        }
    }

    private IEnumerator ReadDataFile()
    {
        _bestScore = BinaryDataStream.Read<BestScoreData>(BestScoreKey);
        yield return new WaitForEndOfFrame();
        GameEvents.UpdateBestScoreBar?.Invoke(_currentScores, _bestScore.score);
    }

    private void AddScores(int scores)
    {
        _currentScores += scores;

        if (_currentScores > _bestScore.score)
        {
            _newBestScore = true;
            _bestScore.score = _currentScores;
            SaveBestScores(true);
        }
        UpdateSquareColor();
        GameEvents.UpdateBestScoreBar?.Invoke(_currentScores, _bestScore.score);
        UpdateScoreText();
    }

    private void UpdateSquareColor()
    {
        if (GameEvents.UpdateSquareColor != null && squareTextureData != null && _currentScores >= squareTextureData.thresholdVal)
        {
            squareTextureData.UpdateColors(_currentScores);
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = _currentScores.ToString();
    }
}