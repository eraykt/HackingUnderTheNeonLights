#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class ShowIf : PropertyAttribute
{
    public string FieldName { get; }
    
    public ShowIf(string fieldName)
    {
        FieldName = fieldName;
    }
}

public class ShowIfDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ShowIf showIf = (ShowIf)attribute;
        SerializedProperty targetProperty = property.serializedObject.FindProperty(showIf.FieldName);
        
        if (targetProperty != null && IsTrue(targetProperty))
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }
    
    private bool IsTrue(SerializedProperty property)
    {
        return property.propertyType == SerializedPropertyType.Boolean && property.boolValue;
    }
}
#endif
