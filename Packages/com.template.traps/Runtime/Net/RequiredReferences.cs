using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Template.Traps.Net
{
    public static class RequiredReferences
    {
        public static bool Check(Behaviour component)
        {
            var missing = new List<string>();
            foreach (var field in component.GetType().GetFields(
                         BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (field.GetCustomAttribute<RequiredReferenceAttribute>() == null)
                {
                    continue;
                }

                if (field.GetValue(component) as Object == null)
                {
                    missing.Add(field.Name.TrimStart('_'));
                }
            }

            if (missing.Count == 0)
            {
                return true;
            }

            Debug.LogError($"{component.GetType().Name} on {component.name}: "
                           + $"required reference(s) not set: {string.Join(", ", missing)}", component);
            component.enabled = false;
            return false;
        }

        public static bool CheckStrings(Object target, Object context)
        {
            var missing = new List<string>();
            foreach (var field in target.GetType().GetFields(
                         BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (field.FieldType != typeof(string)
                    || field.GetCustomAttribute<NotEmptyAttribute>() == null)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(field.GetValue(target) as string))
                {
                    missing.Add(field.Name.TrimStart('_'));
                }
            }

            if (missing.Count == 0)
            {
                return true;
            }

            Debug.LogError($"{target.GetType().Name} {target.name}: "
                           + $"required string(s) empty: {string.Join(", ", missing)}", context);
            return false;
        }
    }
}
