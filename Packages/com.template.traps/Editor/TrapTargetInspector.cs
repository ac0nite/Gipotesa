using Template.Traps.Net;
using UnityEditor;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(TrapTarget))]
    public sealed class TrapTargetInspector : Mirror.NetworkBehaviourInspector
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            TrapInspectorSections.Draw((UnityEngine.Component)target);
        }

        public override bool RequiresConstantRepaint()
        {
            return TrapInspectorSections.NeedsRepaint();
        }
    }
}
