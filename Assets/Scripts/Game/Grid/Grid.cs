using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    public int columns = 0;
    public int rows = 0;
    public float squaresGap = 0.1f;
    public GameObject gridSquare;
    public Vector2 startPosition = new Vector2(0.0f, 0.0f);
    public float squareScale = 0.5f;
    public float everySquareOffset = 0.0f;
    public SquareTextureData squareTextureData;

    private Vector2 _offset = new Vector2(0.0f, 0.0f);
    private List<GameObject> _gridSquares = new List<GameObject>();
    private LineIndicator _lineIndicator;
    private Config.SquareColor _currentActiveSquareColor = Config.SquareColor.NotSet;
    private List<Config.SquareColor> _colorsInTheGrid = new List<Config.SquareColor>();

    private void Start()
    {
        _lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();
        _currentActiveSquareColor = squareTextureData.activeSquareTextures[0].squareColor;
    }

    private void CreateGrid()
    {
        SpawnGridSquares();
        SetGridSquaresPositions();
    }

    private void SpawnGridSquares()
    {
        int square_index = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject squareObj = Instantiate(gridSquare, transform);
                squareObj.transform.localScale = Vector3.one * squareScale;

                GridSquare gridSquareComp = squareObj.GetComponent<GridSquare>();
                gridSquareComp.SquareIndex = square_index;
                gridSquareComp.SetImage(_lineIndicator.GetGridSquareIndex(square_index) % 2 == 0);

                _gridSquares.Add(squareObj);
                square_index++;
            }
        }
    }

    private void SetGridSquaresPositions()
    {
        int column_number = 0;
        int row_number = 0;
        Vector2 square_gap_number = new Vector2(0.0f, 0.0f);
        bool row_moved = false;

        var square_rect = _gridSquares[0].GetComponent<RectTransform>();

        _offset.x = square_rect.rect.width * square_rect.transform.localScale.x + everySquareOffset;
        _offset.y = square_rect.rect.height * square_rect.transform.localScale.y + everySquareOffset;

        foreach (GameObject square in _gridSquares)
        {
            if (column_number + 1 > columns)
            {
                square_gap_number.x = 0;
                column_number = 0;
                row_number++;
                row_moved = false;
            }

            var pos_x_offset = _offset.x * column_number + (square_gap_number.x * squaresGap);
            var pos_y_offset = _offset.y * row_number + (square_gap_number.y * squaresGap);

            if (column_number > 0 && column_number % 3 == 0)
            {
                square_gap_number.x++;
                pos_x_offset += squaresGap;
            }

            if (row_number > 0 && row_number % 3 == 0 && row_moved == false)
            {
                row_moved = true;
                square_gap_number.y++;
                pos_y_offset += squaresGap;
            }

            square.GetComponent<RectTransform>().anchoredPosition = new Vector2(startPosition.x + pos_x_offset, startPosition.y - pos_y_offset);
            square.GetComponent<RectTransform>().localPosition = new Vector3(startPosition.x + pos_x_offset, startPosition.y - pos_y_offset, 0.0f);

            column_number++;
        }
    }
    
    private void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor += OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost += CheckIfPlayerLost;
    }

    private void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor -= OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost -= CheckIfPlayerLost;
    }

    private void CheckIfShapeCanBePlaced()
    {
        List<int> squareIndexes = new List<int>();

        foreach (GameObject square in _gridSquares)
        {
            GridSquare gridSquare = square.GetComponent<GridSquare>();

            if (gridSquare.Selected && !gridSquare.SquareOccupied)
            {
                squareIndexes.Add(gridSquare.SquareIndex);
                gridSquare.Selected = false;
            }
        }

        Shape currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return;

        if (currentSelectedShape.TotalSquareNumber == squareIndexes.Count)
        {
            foreach (int squareIndex in squareIndexes)
            {
                _gridSquares[squareIndex].GetComponent<GridSquare>().PlaceShapeOnBoard(_currentActiveSquareColor);
            }

            SoundManager.Instance?.PlayPlace();
            GameFeelManager.Instance?.OnBlockPlaced();

            int shapesLeft = 0;

            foreach (Shape shape in shapeStorage.shapeList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapesLeft++;
                }
            }

            if (shapesLeft == 0)
            {
                GameEvents.RequestNewShapes?.Invoke();
            }
            else
            {
                GameEvents.SetShapeInactive?.Invoke();
            }

            CheckIfAnyLineIsCompleted();
        }
        else
        {
            SoundManager.Instance?.PlayInvalid();
            GameEvents.MoveShapeToStartPosition?.Invoke();
        }
    }
    
    private void CheckIfAnyLineIsCompleted()
    {
        List<int[]> lines = new List<int[]>();

        foreach (int column in _lineIndicator.columnIndexes)
        {
            lines.Add(_lineIndicator.GetVerticalLine(column));
        }

        for (int row = 0; row < 9; row++)
        {
            int[] rowData = new int[9];
            for (int col = 0; col < 9; col++)
            {
                rowData[col] = _lineIndicator.line_data[row, col];
            }
            lines.Add(rowData);
        }

        for (int square = 0; square < 9; square++)
        {
            int[] squareData = new int[9];
            for (int index = 0; index < 9; index++)
            {
                squareData[index] = _lineIndicator.square_data[square, index];
            }
            lines.Add(squareData);
        }

        _colorsInTheGrid = GetAllSquareColorsInTheGrid();
        int completedLines = CheckIfSquaresAreCompleted(lines);

        if (completedLines > 0)
        {
            SoundManager.Instance?.PlayLineClear(completedLines);
            GameFeelManager.Instance?.OnLinesCleared(completedLines);
        }
        else
        {
            SoundManager.Instance?.ResetCombo();
        }

        if (completedLines >= 2)
        {
            GameEvents.ShowCongratulationWritings?.Invoke();
        }

        int totalScores = 10 * completedLines;
        int bonusScores = ShouldPlayColorBonusAnimation();

        if (bonusScores > 0)
        {
            SoundManager.Instance?.PlayBonus();
            GameFeelManager.Instance?.OnColorBonus();
        }

        int finalScore = totalScores + bonusScores;
        if (finalScore > 0)
        {
            GameEvents.AddScores?.Invoke(finalScore);
        }

        GameEvents.CheckIfPlayerLost?.Invoke();
    }

    private int CheckIfSquaresAreCompleted(List<int[]> data)
    {
        List<int[]> completedLines = new List<int[]>();
        int linesCompleted = 0;

        foreach (int[] line in data)
        {
            bool lineCompleted = true;
            foreach (int squareIndex in line)
        {
            GridSquare comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
            if (!comp.SquareOccupied)
            {
                lineCompleted = false;
                break;
            }
        }

        if (lineCompleted)
        {
            completedLines.Add(line);
        }
    }

    foreach (int[] line in completedLines)
    {
        bool completed = false;
        foreach (int squareIndex in line)
        {
            GridSquare comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
            GameFeelManager.Instance?.SpawnSquareBurst(comp.transform.position, comp.GetCurrentColor());
            comp.Deactivate();
            comp.ClearOccupied();
            completed = true;
        }

        if (completed)
        {
            linesCompleted++;
        }
    }
    return linesCompleted;
    }

    private void CheckIfPlayerLost()
    {
        int validShapes = 0;

        for (int i = 0; i < shapeStorage.shapeList.Count; i++)
        {
            Shape shape = shapeStorage.shapeList[i];
            bool isShapeActive = shape.IsAnyOfShapeSquareActive();

            if (isShapeActive && CheckIfShapeCanBePlacedOnGrid(shape))
            {
                shape.ActivateShape();
                validShapes++;
            }
        }

        if (validShapes == 0)
        {
            SoundManager.Instance?.PlayGameOver();
            GameEvents.GameOver?.Invoke(false);
            Debug.Log("GAME OVER");
        }
    }

    private bool CheckIfShapeCanBePlacedOnGrid(Shape currentShape)
    {
        ShapeData shapeData = currentShape.CurrentShapeData;
        int shapeRows = shapeData.rows;
        int shapeCols = shapeData.columns;

        for (int startRow = 0; startRow <= rows - shapeRows; startRow++)
        {
            for (int startCol = 0; startCol <= columns - shapeCols; startCol++)
            {
                if (CanShapeFitAt(shapeData, startRow, startCol))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool CanShapeFitAt(ShapeData shapeData, int startRow, int startCol)
    {
        for (int r = 0; r < shapeData.rows; r++)
        {
            for (int c = 0; c < shapeData.columns; c++)
            {
                if (!shapeData.board[r].column[c]) continue;

                int gridIndex = _lineIndicator.line_data[startRow + r, startCol + c];
                if (_gridSquares[gridIndex].GetComponent<GridSquare>().SquareOccupied)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void OnUpdateSquareColor(Config.SquareColor color)
    {
        _currentActiveSquareColor = color;
    }

    private List<Config.SquareColor> GetAllSquareColorsInTheGrid()
    {
        List<Config.SquareColor> colors = new List<Config.SquareColor>();

        foreach (GameObject square in _gridSquares)
        {
            GridSquare gridSquare = square.GetComponent<GridSquare>();
            if (gridSquare.SquareOccupied)
            {
                Config.SquareColor color = gridSquare.GetCurrentColor();
                if (!colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
        }

        return colors;
    }

    private int ShouldPlayColorBonusAnimation()
    {
        List<Config.SquareColor> colorsAfterRemoved = GetAllSquareColorsInTheGrid();
        Config.SquareColor colorToPlayBonusFor = Config.SquareColor.NotSet;

        foreach (Config.SquareColor squareColor in _colorsInTheGrid)
        {
            if (!colorsAfterRemoved.Contains(squareColor))
            {
                colorToPlayBonusFor = squareColor;
            }
        }

        if (colorToPlayBonusFor == Config.SquareColor.NotSet || colorToPlayBonusFor == _currentActiveSquareColor)
        {
            return 0;
        }

        GameEvents.ShowBonusScreen?.Invoke(colorToPlayBonusFor);
        return 50;
    }
}