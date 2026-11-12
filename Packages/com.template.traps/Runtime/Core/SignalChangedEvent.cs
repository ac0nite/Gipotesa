namespace Template.Traps.Core
{
    public readonly struct SignalChangedEvent
    {
        public ISignalSource Source { get; }

        public bool IsOn { get; }

        public SignalChangedEvent(ISignalSource source, bool isOn)
        {
            Source = source;
            IsOn = isOn;
        }
    }
}
