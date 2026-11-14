using System.Collections.Generic;
using Template.Traps.Content;
using Template.Traps.Net;
using UnityEditor;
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
                && UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(host) == null;
            var trap = host.GetComponent<NetworkTrap>();
            var trapProfile = trap != null ? Field<TrapProfile>(trap, "_profile") : null;

            if (trap != null)
            {
                CheckRoot(trap, "_root", sceneObject, issues);
                if (trapProfile == null)
                {
                    Add(issues, MessageType.Warning,
                        $"{nameof(NetworkTrap)}: {nameof(TrapProfile)} is not set, built-in defaults are used");
                }
            }

            CheckRootedComponents(host, sceneObject, issues);
            CheckSensorVolume(host, issues);
            CheckModuleProfiles(host, trap, trapProfile, issues);
        }

        private static void CheckRootedComponents(GameObject host, bool sceneObject, List<TrapIssue> issues)
        {
            foreach (var activator in host.GetComponents<NetworkActivator>())
            {
                CheckRoot(activator, "_root", sceneObject, issues);
            }

            foreach (var target in host.GetComponents<TrapTarget>())
            {
                CheckRoot(target, "_root", sceneObject, issues);
            }

            var placer = host.GetComponent<TrapPlacer>();
            if (placer == null)
            {
                return;
            }

            CheckRoot(placer, "_root", sceneObject, issues);
            var prefab = Field<GameObject>(placer, "_trapPrefab");
            if (prefab == null)
            {
                Add(issues, MessageType.Error, $"{nameof(TrapPlacer)}: trap prefab is not set");
            }
            else if (prefab.GetComponent<NetworkTrap>() == null)
            {
                Add(issues, MessageType.Error,
                    $"{nameof(TrapPlacer)}: trap prefab has no {nameof(NetworkTrap)}");
            }
        }

        private static void CheckRoot(Component component, string field, bool sceneObject, List<TrapIssue> issues)
        {
            if (sceneObject && Field<TrapsRoot>(component, field) == null)
            {
                Add(issues, MessageType.Error,
                    $"{component.GetType().Name}: {nameof(TrapsRoot)} is not set on a scene object");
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

            if (Field<SensorProfile>(volume, "_profile") == null)
            {
                Add(issues, MessageType.Warning,
                    $"{nameof(SensorVolume)}: {nameof(SensorProfile)} is not set, every moving body qualifies");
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

                if (string.IsNullOrEmpty(profile.EffectId))
                {
                    Add(issues, MessageType.Error, $"{nameof(EffectSpec)}: effect id is empty");
                }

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
                Add(issues, MessageType.Error,
                    $"{module.GetType().Name}: {nameof(TrapProfile)} is not set");
                return null;
            }

            if (trap != null && trapProfile != null && profile != trapProfile)
            {
                Add(issues, MessageType.Error,
                    $"{module.GetType().Name}: {nameof(TrapProfile)} differs from the one on {nameof(NetworkTrap)}");
            }

            return profile;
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
