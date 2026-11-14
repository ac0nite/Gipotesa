using System;
using System.Collections.Generic;
using Template.Traps.Editor;
using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Tests
{
    internal sealed class ValidationDoubles : IDisposable
    {
        public readonly List<TrapIssue> Issues = new List<TrapIssue>();
        private readonly List<UnityEngine.Object> _created = new List<UnityEngine.Object>();

        public T Create<T>(string name) where T : Component
        {
            var host = new GameObject(name);
            _created.Add(host);
            return host.AddComponent<T>();
        }

        public TrapProfile CreateProfile()
        {
            var profile = ScriptableObject.CreateInstance<TrapProfile>();
            _created.Add(profile);
            return profile;
        }

        public void Track(UnityEngine.Object obj)
        {
            _created.Add(obj);
        }

        public void Collect(GameObject host)
        {
            TrapConfigValidator.Collect(host, Issues);
        }

        public void Dispose()
        {
            foreach (var obj in _created)
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }

            _created.Clear();
            Issues.Clear();
        }

        public static Predicate<TrapIssue> Issue(MessageType level, string text)
        {
            return i => i.Level == level && i.Text.Contains(text);
        }

        public static void SetRef(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetValue(UnityEngine.Object target, string field, object value)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(field);
            if (value is float number)
            {
                property.floatValue = number;
            }
            else if (value is string text)
            {
                property.stringValue = text;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
