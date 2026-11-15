using UnityEngine;

namespace Template.Traps.Content
{
    internal static class TargetRef
    {
        public static bool Alive<T>(T target, out Component component) where T : class
        {
            component = target as Component;
            return component != null;
        }
    }
}
