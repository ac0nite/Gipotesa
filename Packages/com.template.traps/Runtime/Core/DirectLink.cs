namespace Template.Traps.Core
{
    public sealed class DirectLink : ILink
    {
        public DirectLink(ISignalSource source, ISignalReceiver receiver)
        {
            Source = source;
            Receiver = receiver;
        }

        public ISignalSource Source { get; }

        public ISignalReceiver Receiver { get; }
    }
}
