using System;

namespace Template.Traps.Core
{
    [Flags]
    public enum HeldSignalPolicy
    {
        None = 0,
        FireOnEnable = 1,
        RetriggerWhileHeld = 2,
    }
}
