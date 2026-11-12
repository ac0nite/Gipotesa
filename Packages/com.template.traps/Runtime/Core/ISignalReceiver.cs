namespace Template.Traps.Core
{
    public interface ISignalReceiver
    {
        bool Connect(ILink link);

        void Disconnect(ILink link);

        void OnSignal(SignalChangedEvent signal);
    }
}
