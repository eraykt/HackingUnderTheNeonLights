using UnityEditor;
using UnityEngine;

public class LEDRotation : EditorWindow
{
    [MenuItem("Tools/Invert Position")]
    public static void ShowWindow()
    {
        GetWindow<LEDRotation>("Invert Position");
    }

    private void OnGUI()
    {
        GUILayout.Label("Invert Selected Object's Position", EditorStyles.boldLabel);

        if (Selection.activeTransform == null)
        {
            EditorGUILayout.HelpBox("Lütfen sahnede bir obje seçin.", MessageType.Info);
            return;
        }

        GUILayout.BeginHorizontal();
        
        if (GUILayout.Button("X"))
        {
            Undo.RecordObject(Selection.activeTransform, "Invert X Position");
            Vector3 pos = Selection.activeTransform.localPosition;
            pos.x *= -1;
            Selection.activeTransform.localPosition = pos;
        }

        if (GUILayout.Button("Z"))
        {
            Undo.RecordObject(Selection.activeTransform, "Invert Z Position");
            Vector3 pos = Selection.activeTransform.localPosition;
            pos.z *= -1;
            Selection.activeTransform.localPosition = pos;
        }
        
        GUILayout.EndHorizontal();
    }
}