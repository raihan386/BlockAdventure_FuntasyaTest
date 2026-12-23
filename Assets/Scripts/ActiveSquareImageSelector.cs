using UnityEngine;
using UnityEngine.UI;

public class ActiveSquareImageSelector : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public bool updateImageOnReachedThreshold = false;

    private void OnEnable()
    {
        UpdateSquareColorBasedOnCurrentPoints();

        if (updateImageOnReachedThreshold)
        {
            GameEvents.UpdateSquareColor += UpdateSquaresColor;
        }
    }

    private void OnDisable()
    {
        if (updateImageOnReachedThreshold)
        {
            GameEvents.UpdateSquareColor -= UpdateSquaresColor;
        }
    }

    private void UpdateSquareColorBasedOnCurrentPoints()
    {
        if (squareTextureData == null) return;

        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (squareTextureData.currentColor == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
                return;
            }
        }
    }

    private void UpdateSquaresColor(Config.SquareColor color)
    {
        if (squareTextureData == null) return;

        foreach (var squareTexture in squareTextureData.activeSquareTextures)
        {
            if (color == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
                return;
            }
        }
    }
}