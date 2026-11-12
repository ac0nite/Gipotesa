using System;
using System.Globalization;

namespace Template.Traps.Scenario
{
    public static class ScenarioArgs
    {
        public static string Get(string name, string fallback)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return fallback;
        }

        public static float Get(string name, float fallback)
        {
            var raw = Get(name, null);
            return raw != null && float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                ? value
                : fallback;
        }
    }
}
