using UnityEditor;

namespace Template.Traps.Editor
{
    public readonly struct TrapIssue
    {
        public readonly MessageType Level;
        public readonly string Text;

        public TrapIssue(MessageType level, string text)
        {
            Level = level;
            Text = text;
        }
    }
}
