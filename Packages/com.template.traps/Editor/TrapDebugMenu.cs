using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    public static class TrapDebugMenu
    {
        [MenuItem("CONTEXT/NetworkTrap/Log Trap State")]
        private static void LogTrap(MenuCommand command)
        {
            Log(command);
        }

        [MenuItem("CONTEXT/NetworkActivator/Log Trap State")]
        private static void LogActivator(MenuCommand command)
        {
            Log(command);
        }

        [MenuItem("CONTEXT/SensorVolume/Log Trap State")]
        private static void LogVolume(MenuCommand command)
        {
            Log(command);
        }

        [MenuItem("CONTEXT/TrapTarget/Log Trap State")]
        private static void LogTarget(MenuCommand command)
        {
            Log(command);
        }

        private static void Log(MenuCommand command)
        {
            var component = command.context as Component;
            if (component != null)
            {
                Debug.Log($"{component.name}: {TrapStateReport.Build(component)}", component);
            }
        }
    }
}
