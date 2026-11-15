using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    [CustomPropertyDrawer(typeof(RequiredReferenceAttribute))]
    public sealed class RequiredReferenceDrawer : PropertyDrawer
    {
        private static readonly Color Missing = new(1f, 0.55f, 0.55f);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var missing = property.propertyType == SerializedPropertyType.ObjectReference
                          && property.objectReferenceValue == null;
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
