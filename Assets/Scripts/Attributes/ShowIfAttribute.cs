using UnityEngine;
using System;

[AttributeUsage(AttributeTargets.Field)]
public class ShowIfAttribute : PropertyAttribute
{
    public string conditionFieldName;
    public object compareValue;

    public ShowIfAttribute(string conditionFieldName, object compareValue)
    {
        this.conditionFieldName = conditionFieldName;
        this.compareValue = compareValue;
    }
}
