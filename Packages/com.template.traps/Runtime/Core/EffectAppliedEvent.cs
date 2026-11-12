namespace Template.Traps.Core
{
    public readonly struct EffectAppliedEvent
    {
        public Trap Trap { get; }

        public IEffectReceiver Target { get; }

        public string EffectId { get; }

        public float Duration { get; }

        public EffectAppliedEvent(Trap trap, IEffectReceiver target, string effectId, float duration)
        {
            Trap = trap;
            Target = target;
            EffectId = effectId;
            Duration = duration;
        }
    }
}
