using System;

namespace Template.Traps.Core
{
    public sealed class TrapActivator : ISignalSource
    {
        private readonly ITrapEventBus _events;

        public TrapActivator(ITrapEventBus events)
        {
            _events = events;
        }

        public bool IsOn { get; private set; }

        public event Action<SignalChangedEvent> SignalChanged;

        public void SetSignal(bool isOn)
        {
            if (IsOn == isOn)
            {
                return;
            }

            IsOn = isOn;
            var signal = new SignalChangedEvent(this, isOn);
            _events.Publish(signal);
            SignalChanged?.Invoke(signal);
        }
    }
}
