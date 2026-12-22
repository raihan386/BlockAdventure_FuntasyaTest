using UnityEngine;
using UnityEngine.UI;

public class ShapeSquare : MonoBehaviour
{
    public Image occupiedImage;

    private void Start()
    {
        if (occupiedImage != null)
        {
            occupiedImage.gameObject.SetActive(false);
        }
    }
}