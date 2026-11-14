using Template.Traps.Content;
using UnityEditor;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(NearestTarget))]
    public sealed class NearestTargetInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            TrapInspectorSections.Draw((UnityEngine.Component)target);
        }

        public override bool RequiresConstantRepaint()
        {
            return TrapInspectorSections.NeedsRepaint();
        }
    }
}
