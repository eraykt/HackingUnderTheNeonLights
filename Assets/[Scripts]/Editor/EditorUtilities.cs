#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class EditorUtilities : MonoBehaviour
{
    [MenuItem("Tools/Transform/Wrap with Identity Parent %g")] // Ctrl+G
    public static void WrapWithIdentityParent()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("Please select a GameObject.");
            return;
        }

        Transform selectedTransform = selected.transform;
        Quaternion worldRot = selectedTransform.localRotation;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();

        GameObject parent = new GameObject(selected.name + "_Parent");
        Undo.RegisterCreatedObjectUndo(parent, "Create Parent");

        parent.transform.position = selectedTransform.position;

        Undo.SetTransformParent(parent.transform, selectedTransform.parent, "Reparent With Identity");
        Undo.SetTransformParent(selectedTransform, parent.transform, "Reparent With Identity");
        Undo.RecordObject(selectedTransform, "Set Local Transform");
        selectedTransform.localPosition = Vector3.zero;
        selectedTransform.localRotation = worldRot;

        Selection.activeGameObject = parent;

        Undo.CollapseUndoOperations(group);
    }
}
#endif