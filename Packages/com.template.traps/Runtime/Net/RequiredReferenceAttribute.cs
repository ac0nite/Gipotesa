using System;
using UnityEngine;

namespace Template.Traps.Net
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RequiredReferenceAttribute : PropertyAttribute
    {
        public bool RuntimeAssigned { get; set; }
    }
}
