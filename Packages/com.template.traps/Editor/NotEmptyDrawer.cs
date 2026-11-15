using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    [CustomPropertyDrawer(typeof(NotEmptyAttribute))]
    public sealed class NotEmptyDrawer : PropertyDrawer
    {
        private static readonly Color Missing = new(1f, 0.55f, 0.55f);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var missing = property.propertyType == SerializedPropertyType.String
                          && string.IsNullOrEmpty(property.stringValue);
            var previous = GUI.backgroundColor;
            if (missing)
            {
                GUI.backgroundColor = Missing;
            }

            EditorGUI.PropertyField(position, property, label);
            GUI.backgroundColor = previous;
        }
    }
}
