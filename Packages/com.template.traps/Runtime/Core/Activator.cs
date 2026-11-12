using System;

namespace Template.Traps.Core
{
    public sealed class Activator : ISignalSource
    {
        private readonly ITrapEventBus _events;
        private bool _isOn;

        public bool IsOn => _isOn;

        public event Action<SignalChangedEvent> SignalChanged;

        public Activator(ITrapEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        public void SetSignal(bool isOn)
        {
            if (_isOn == isOn)
            {
                return;
            }

            _isOn = isOn;
            var signal = new SignalChangedEvent(this, isOn);
            _events.Publish(signal);
            SignalChanged?.Invoke(signal);
        }
    }
}
