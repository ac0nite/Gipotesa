using Mirror;
using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    [CustomEditor(typeof(NetworkActivator))]
    public sealed class NetworkActivatorInspector : NetworkBehaviourInspector
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            TrapInspectorSections.Draw((Component)target);
        }

        public override bool RequiresConstantRepaint()
        {
            return TrapInspectorSections.NeedsRepaint();
        }
    }
}
