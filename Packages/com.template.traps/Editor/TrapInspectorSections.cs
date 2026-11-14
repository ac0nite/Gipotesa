using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    internal static class TrapInspectorSections
    {
        private static readonly List<TrapIssue> Issues = new List<TrapIssue>();

        public static void Draw(Component target)
        {
            DrawIssues(target);

            if (!Application.isPlaying)
            {
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("State", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(TrapStateReport.Build(target), MessageType.None);
        }

        public static bool NeedsRepaint()
        {
            return Application.isPlaying;
        }

        private static void DrawIssues(Component target)
        {
            TrapConfigValidator.Collect(target.gameObject, Issues);
            foreach (var issue in Issues)
            {
                EditorGUILayout.HelpBox(issue.Text, issue.Level);
            }
        }
    }
}
