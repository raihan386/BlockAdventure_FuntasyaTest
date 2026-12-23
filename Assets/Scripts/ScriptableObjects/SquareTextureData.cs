using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class SquareTextureData : ScriptableObject
{
    [System.Serializable]
    public class TextureData
    {
        public Sprite texture;
        public Config.SquareColor squareColor;
    }

    public int thresholdVal = 10;
    private const int StartThresholdVal = 100;

    public List<TextureData> activeSquareTextures = new List<TextureData>();

    public Config.SquareColor currentColor;
    private Config.SquareColor _nextColor;

    public int GetCurrentColorIndex()
    {
        for (int index = 0; index < activeSquareTextures.Count; index++)
        {
            if (activeSquareTextures[index].squareColor == currentColor)
            {
                return index;
            }
        }
        return 0;
    }

    public void UpdateColors(int currentScore)
    {
        if (activeSquareTextures == null || activeSquareTextures.Count == 0) return;

        currentColor = _nextColor;
        int currentColorIndex = GetCurrentColorIndex();

        if (currentColorIndex == activeSquareTextures.Count - 1)
        {
            _nextColor = activeSquareTextures[0].squareColor;
        }
        else
        {
            _nextColor = activeSquareTextures[currentColorIndex + 1].squareColor;
        }

        thresholdVal = StartThresholdVal + currentScore;
    }

    public void SetStartColor()
    {
        thresholdVal = StartThresholdVal;

        if (activeSquareTextures == null || activeSquareTextures.Count < 2) return;

        currentColor = activeSquareTextures[0].squareColor;
        _nextColor = activeSquareTextures[1].squareColor;
    }

    private void Awake()
    {
        SetStartColor();
    }

    private void OnEnable()
    {
        SetStartColor();
    }
}