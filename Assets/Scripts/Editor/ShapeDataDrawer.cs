using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShapeData))]
[CanEditMultipleObjects]
public class ShapeDataDrawer : Editor
{
    private ShapeData TargetData => (ShapeData)target;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (GUILayout.Button("Clear Board"))
        {
            TargetData.Clear();
            EditorUtility.SetDirty(TargetData);
        }

        EditorGUILayout.Space();

        int prevCols = TargetData.columns;
        int prevRows = TargetData.rows;

        TargetData.columns = Mathf.Max(0, EditorGUILayout.IntField("Columns", TargetData.columns));
        TargetData.rows = Mathf.Max(0, EditorGUILayout.IntField("Rows", TargetData.rows));

        if ((TargetData.columns != prevCols || TargetData.rows != prevRows)
            && TargetData.columns > 0 && TargetData.rows > 0)
        {
            TargetData.CreateNewBoard();
            EditorUtility.SetDirty(TargetData);
        }

        EditorGUILayout.Space();

        if (TargetData.board != null && TargetData.board.Length == TargetData.rows && TargetData.columns > 0)
        {
            DrawGridButtons();
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(TargetData);
        }
    }

    private void DrawGridButtons()
    {
        GUIStyle cellStyle = new GUIStyle(GUI.skin.button)
        {
            fixedWidth = 32,
            fixedHeight = 32,
            margin = new RectOffset(2, 2, 2, 2)
        };

        Color originalBg = GUI.backgroundColor;

        for (int r = 0; r < TargetData.rows; r++)
        {
            if (TargetData.board[r] == null || TargetData.board[r].column == null) continue;

            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            for (int c = 0; c < TargetData.columns; c++)
            {
                bool isActive = TargetData.board[r].column[c];
                GUI.backgroundColor = isActive ? Color.green : Color.gray;

                if (GUILayout.Button(isActive ? "■" : "", cellStyle))
                {
                    TargetData.board[r].column[c] = !isActive;
                    EditorUtility.SetDirty(TargetData);
                }
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        GUI.backgroundColor = originalBg;
    }
}