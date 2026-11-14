using Template.Traps.Net;
using UnityEditor;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(WeightSource))]
    public sealed class WeightSourceInspector : UnityEditor.Editor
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
