using System;
using UnityEngine;

namespace Template.Traps.Net
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class NotEmptyAttribute : PropertyAttribute
    {
    }
}
