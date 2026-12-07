using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public class ShowIfDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ShowIfAttribute showIf = attribute as ShowIfAttribute;
        SerializedProperty conditionField = property.serializedObject.FindProperty(showIf.conditionFieldName);

        if (conditionField == null)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        bool shouldShow = false;

        // Check if condition is met based on field type
        if (conditionField.propertyType == SerializedPropertyType.Enum)
        {
            int currentValue = conditionField.enumValueIndex;
            int compareValue = Convert.ToInt32(showIf.compareValue);
            shouldShow = currentValue != compareValue;
        }
        else if (conditionField.propertyType == SerializedPropertyType.Boolean)
        {
            shouldShow = conditionField.boolValue == (bool)showIf.compareValue;
        }

        if (shouldShow)
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        ShowIfAttribute showIf = attribute as ShowIfAttribute;
        SerializedProperty conditionField = property.serializedObject.FindProperty(showIf.conditionFieldName);

        if (conditionField == null)
            return EditorGUI.GetPropertyHeight(property, label);

        bool shouldShow = false;

        if (conditionField.propertyType == SerializedPropertyType.Enum)
        {
            int currentValue = conditionField.enumValueIndex;
            int compareValue = Convert.ToInt32(showIf.compareValue);
            shouldShow = currentValue != compareValue;
        }
        else if (conditionField.propertyType == SerializedPropertyType.Boolean)
        {
            shouldShow = conditionField.boolValue == (bool)showIf.compareValue;
        }

        return shouldShow ? EditorGUI.GetPropertyHeight(property, label) : 0;
    }
}
