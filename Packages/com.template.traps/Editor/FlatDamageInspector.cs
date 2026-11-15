using Template.Traps.Content;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(FlatDamage))]
    public sealed class FlatDamageInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            TrapInspectorSections.Draw((Component)target);
        }

        public override bool RequiresConstantRepaint()
        {
            return TrapInspectorSections.NeedsRepaint();
        }
    }
}
