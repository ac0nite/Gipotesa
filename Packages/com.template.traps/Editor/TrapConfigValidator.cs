using System.Collections.Generic;
using System.Reflection;
using Template.Traps.Content;
using Template.Traps.Net;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Template.Traps.Editor
{
    public static class TrapConfigValidator
    {
        public static void Collect(GameObject host, List<TrapIssue> issues)
        {
            issues.Clear();
            if (host == null)
            {
                return;
            }

            var sceneObject = !EditorUtility.IsPersistent(host)
                              && PrefabStageUtility.GetPrefabStage(host) == null;
            var trap = host.GetComponent<NetworkTrap>();
            var trapProfile = trap != null ? Field<TrapProfile>(trap, "_profile") : null;

            CheckRequiredReferences(host, sceneObject, issues);
            CheckTrapPrefab(host, issues);
            CheckSensorVolume(host, issues);
            CheckModuleProfiles(host, trap, trapProfile, issues);
        }

        private static void CheckRequiredReferences(GameObject host, bool sceneObject, List<TrapIssue> issues)
        {
            foreach (var component in host.GetComponents<Behaviour>())
            {
                if (component == null)
                {
                    continue;
                }

                foreach (var field in component.GetType().GetFields(
                             BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
                {
                    var required = field.GetCustomAttribute<RequiredReferenceAttribute>();
                    if (required == null || (!sceneObject && required.RuntimeAssigned))
                    {
                        continue;
                    }

                    if (field.GetValue(component) as Object == null)
                    {
                        Add(issues, MessageType.Error,
                            $"{component.GetType().Name}: {field.Name.TrimStart('_')}"
                            + $" ({field.FieldType.Name}) is not set");
                    }
                }
            }
        }

        private static void CheckTrapPrefab(GameObject host, List<TrapIssue> issues)
        {
            var placer = host.GetComponent<TrapPlacer>();
            if (placer == null)
            {
                return;
            }

            var prefab = Field<GameObject>(placer, "_trapPrefab");
            if (prefab != null && prefab.GetComponent<NetworkTrap>() == null)
            {
                Add(issues, MessageType.Error,
                    $"{nameof(TrapPlacer)}: trap prefab has no {nameof(NetworkTrap)}");
            }
        }

        private static void CheckSensorVolume(GameObject host, List<TrapIssue> issues)
        {
            var volume = host.GetComponent<SensorVolume>();
            var needsVolume = host.GetComponent<ZoneTargets>() != null
                              || host.GetComponent<NearestTarget>() != null;

            if (volume == null)
            {
                if (needsVolume)
                {
                    Add(issues, MessageType.Error,
                        $"target selector requires a {nameof(SensorVolume)} on the same object");
                }

                return;
            }

            var box = host.GetComponent<BoxCollider>();
            var sphere = host.GetComponent<SphereCollider>();
            var hasTriggerVolume = (box != null && box.isTrigger) || (sphere != null && sphere.isTrigger);
            if (!hasTriggerVolume)
            {
                Add(issues, MessageType.Error,
                    $"{nameof(SensorVolume)}: needs a trigger {nameof(BoxCollider)} "
                    + $"or {nameof(SphereCollider)} on the same object");
            }
        }

        private static void CheckModuleProfiles(GameObject host, NetworkTrap trap, TrapProfile trapProfile,
            List<TrapIssue> issues)
        {
            foreach (var damage in host.GetComponents<FlatDamage>())
            {
                CheckModuleProfile(damage, trap, trapProfile, issues);
            }

            foreach (var spec in host.GetComponents<EffectSpec>())
            {
                var profile = CheckModuleProfile(spec, trap, trapProfile, issues);
                if (profile == null)
                {
                    continue;
                }

                CheckNotEmptyStrings(spec, profile, issues);

                if (profile.EffectDuration <= 0f || profile.EffectTickInterval < 0f)
                {
                    Add(issues, MessageType.Error,
                        $"{nameof(EffectSpec)}: effect duration and tick interval are invalid");
                }
            }
        }

        private static TrapProfile CheckModuleProfile(Component module, NetworkTrap trap,
            TrapProfile trapProfile, List<TrapIssue> issues)
        {
            var profile = Field<TrapProfile>(module, "_profile");
            if (profile == null)
            {
                return null;
            }

            if (trap != null && trapProfile != null && profile != trapProfile)
            {
                Add(issues, MessageType.Error,
                    $"{module.GetType().Name}: {nameof(TrapProfile)} differs from the one on {nameof(NetworkTrap)}");
            }

            return profile;
        }

        private static void CheckNotEmptyStrings(Component module, TrapProfile profile, List<TrapIssue> issues)
        {
            foreach (var field in profile.GetType().GetFields(
                         BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (field.FieldType != typeof(string)
                    || field.GetCustomAttribute<NotEmptyAttribute>() == null)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(field.GetValue(profile) as string))
                {
                    Add(issues, MessageType.Error,
                        $"{module.GetType().Name}: {field.Name.TrimStart('_')} is empty");
                }
            }
        }

        private static T Field<T>(Component component, string name) where T : Object
        {
            var property = new SerializedObject(component).FindProperty(name);
            return property != null ? property.objectReferenceValue as T : null;
        }

        private static void Add(List<TrapIssue> issues, MessageType level, string text)
        {
            issues.Add(new TrapIssue(level, text));
        }
    }
}
