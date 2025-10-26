#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class ShowIfNotNull : PropertyAttribute
{
    public string FieldName { get; }

    public ShowIfNotNull(string fieldName)
    {
        FieldName = fieldName;
    }
}

[CustomPropertyDrawer(typeof(ShowIfNotNull))]
public class ShowIfNotNullDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ShowIfNotNull showIfNotNull = (ShowIfNotNull)attribute;
        SerializedProperty targetProperty = property.serializedObject.FindProperty(showIfNotNull.FieldName);
        
        if (targetProperty != null && IsNull(targetProperty))
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }
    
    private bool IsNull(SerializedProperty property)
    {
        switch (property.propertyType)
        {
            case SerializedPropertyType.ObjectReference:
                return property.objectReferenceValue == null;
            case SerializedPropertyType.ManagedReference:
                return property.managedReferenceValue == null;
            default:
                return false;
        }
    }
}
#endif