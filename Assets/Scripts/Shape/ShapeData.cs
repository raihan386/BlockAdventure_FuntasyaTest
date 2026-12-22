using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Shape", menuName = "Block Adventure/Shape Data")]
[Serializable]
public class ShapeData : ScriptableObject
{
    [Serializable]
    public class Row
    {
        public bool[] column;

        public Row() { }

        public Row(int size)
        {
            CreateRow(size);
        }

        public void CreateRow(int size)
        {
            column = new bool[size];
            ClearRow();
        }

        public void ClearRow()
        {
            if (column == null) return;
            for (int i = 0; i < column.Length; i++)
            {
                column[i] = false;
            }
        }
    }

    public int columns;
    public int rows;
    public Row[] board;

    public void Clear()
    {
        if (board == null) return;
        foreach (var row in board)
        {
            row?.ClearRow();
        }
    }

    public void CreateNewBoard()
    {
        board = new Row[rows];
        for (int r = 0; r < rows; r++)
        {
            board[r] = new Row(columns);
        }
    }
}