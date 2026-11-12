namespace Template.Traps.Core
{
    public readonly struct EffectTickedEvent
    {
        public IEffectReceiver Receiver { get; }

        public string EffectId { get; }

        public EffectTickedEvent(IEffectReceiver receiver, string effectId)
        {
            Receiver = receiver;
            EffectId = effectId;
        }
    }
}
