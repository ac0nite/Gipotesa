using Template.Traps.Content;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(ZoneTargets))]
    public sealed class ZoneTargetsInspector : UnityEditor.Editor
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
