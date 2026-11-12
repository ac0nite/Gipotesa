using System;

namespace Template.Traps.Core
{
    public interface ISignalSource
    {
        bool IsOn { get; }

        event Action<SignalChangedEvent> SignalChanged;
    }
}
