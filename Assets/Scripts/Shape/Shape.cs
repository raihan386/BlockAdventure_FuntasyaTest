using System.Collections.Generic;
using UnityEngine;

public class Shape : MonoBehaviour
{
    public GameObject squareShapeImage;

    // Akan di-hide di Inspector pada episode berikutnya setelah ShapeStorage dibuat
    public ShapeData CurrentShapeData;

    private List<GameObject> _currentShape = new List<GameObject>();

    private void Start()
    {
        if (CurrentShapeData != null)
        {
            RequestNewShape(CurrentShapeData);
        }
    }

    public void RequestNewShape(ShapeData shapeData)
    {
        CreateShape(shapeData);
    }

    public void CreateShape(ShapeData shapeData)
    {
        CurrentShapeData = shapeData;
        int totalSquareNumber = GetNumberOfSquares(shapeData);

        while (_currentShape.Count < totalSquareNumber)
        {
            _currentShape.Add(Instantiate(squareShapeImage, transform));
        }

        foreach (GameObject square in _currentShape)
        {
            square.transform.localPosition = Vector3.zero;
            square.SetActive(false);
        }

        RectTransform squareRect = squareShapeImage.GetComponent<RectTransform>();
        Vector2 moveDistance = new Vector2(
            squareRect.rect.width * squareRect.localScale.x,
            squareRect.rect.height * squareRect.localScale.y
        );

        int currentIndexInList = 0;

        for (int row = 0; row < shapeData.rows; row++)
        {
            for (int column = 0; column < shapeData.columns; column++)
            {
                if (shapeData.board[row].column[column])
                {
                    GameObject activeSquare = _currentShape[currentIndexInList];
                    activeSquare.SetActive(true);
                    activeSquare.GetComponent<RectTransform>().localPosition = new Vector2(
                        GetXPositionForShapeSquare(shapeData, column, moveDistance),
                        GetYPositionForShapeSquare(shapeData, row, moveDistance)
                    );

                    currentIndexInList++;
                }
            }
        }
    }

    private float GetXPositionForShapeSquare(ShapeData shapeData, int column, Vector2 moveDistance)
    {
        return (column - (shapeData.columns - 1) * 0.5f) * moveDistance.x;
    }

    private float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        return ((shapeData.rows - 1) * 0.5f - row) * moveDistance.y;
    }

    private int GetNumberOfSquares(ShapeData shapeData)
    {
        int count = 0;
        foreach (var rowData in shapeData.board)
        {
            foreach (bool active in rowData.column)
            {
                if (active) count++;
            }
        }
        return count;
    }
}