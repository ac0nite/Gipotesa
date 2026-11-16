using System;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestSignalSource : ISignalSource
    {
        private Action<SignalChangedEvent> _handlers;

        public bool IsOn { get; private set; }

        public int SubscriberCount { get; private set; }

        public event Action<SignalChangedEvent> SignalChanged
        {
            add
            {
                SubscriberCount++;
                _handlers += value;
            }

            remove
            {
                SubscriberCount--;
                _handlers -= value;
            }
        }

        public void SetSignal(bool isOn)
        {
            if (IsOn == isOn)
            {
                return;
            }

            IsOn = isOn;
            _handlers?.Invoke(new SignalChangedEvent(this, isOn));
        }
    }
}
