namespace Template.Traps.Core
{
    public interface ILink
    {
        ISignalSource Source { get; }

        ISignalReceiver Receiver { get; }
    }
}
