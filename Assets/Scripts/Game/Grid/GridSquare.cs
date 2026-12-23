using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    public Image hoverImage;
    public Image activeImage;
    public Image normalImage;
    public List<Sprite> normalImages;

    public bool Selected { get; set; }
    public int SquareIndex { get; set; }
    public bool SquareOccupied { get; set; }
    
    private Config.SquareColor _currentSquareColor = Config.SquareColor.NotSet;

    public Config.SquareColor GetCurrentColor()
    {
        return _currentSquareColor;
    }

    private void Start()
    {
        Selected = false;
        SquareOccupied = false;
    }

    public bool CanWeUseThisSquare()
    {
        return hoverImage.gameObject.activeSelf;
    }

    public void ActivateSquare()
    {
        hoverImage.gameObject.SetActive(false);
        activeImage.gameObject.SetActive(true);
        Selected = true;
        SquareOccupied = true;

        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(PopBounceActiveImage());
        }
    }
    public void Deactivate()
    {
        activeImage.gameObject.SetActive(false);
        _currentSquareColor = Config.SquareColor.NotSet;
    }

    public void ClearOccupied()
    {
        Selected = false;
        SquareOccupied = false;
        _currentSquareColor = Config.SquareColor.NotSet;
    }

    public void SetImage(bool setFirstImage)
    {
        normalImage.GetComponent<Image>().sprite = setFirstImage ? normalImages[1] : normalImages[0];
    }

    public void PlaceShapeOnBoard(Config.SquareColor color)
    {
        _currentSquareColor = color;
        ActivateSquare();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!SquareOccupied)
        {
            Selected = true;
            hoverImage.gameObject.SetActive(true);
        }
        else if (collision.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.SetOccupied();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Selected = true;

        if (!SquareOccupied)
        {
            hoverImage.gameObject.SetActive(true);
        }
        else if (collision.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.SetOccupied();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!SquareOccupied)
        {
            Selected = false;
            if (hoverImage != null) hoverImage.gameObject.SetActive(false);
        }
        else if (collision.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.UnSetOccupied();
        }
    }

    private IEnumerator PopBounceActiveImage()
    {
        Transform t = activeImage.transform;
        float elapsed = 0f;
        float duration = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / duration);
            float scale = Mathf.Lerp(0.55f, 1f, p) + Mathf.Sin(p * Mathf.PI) * 0.16f;
            t.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        t.localScale = Vector3.one;
    }
}