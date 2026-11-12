namespace Template.Traps.Core
{
    public sealed class DirectLink : ILink
    {
        public ISignalSource Source { get; }

        public ISignalReceiver Receiver { get; }

        public DirectLink(ISignalSource source, ISignalReceiver receiver)
        {
            Source = source ?? throw new System.ArgumentNullException(nameof(source));
            Receiver = receiver ?? throw new System.ArgumentNullException(nameof(receiver));
        }
    }
}
