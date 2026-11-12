namespace Template.Traps.Core
{
    public readonly struct EffectRemovedEvent
    {
        public IEffectReceiver Receiver { get; }

        public string EffectId { get; }

        public EffectRemovedEvent(IEffectReceiver receiver, string effectId)
        {
            Receiver = receiver;
            EffectId = effectId;
        }
    }
}
