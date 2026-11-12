namespace Template.Traps.Core
{
    public struct ActiveEffect
    {
        internal float NextTick;

        public string EffectId { get; }

        public float Duration { get; }

        public float TickInterval { get; }

        public float Remaining { get; internal set; }

        internal ActiveEffect(string effectId, float duration, float tickInterval)
        {
            EffectId = effectId;
            Duration = duration;
            TickInterval = tickInterval;
            Remaining = duration;
            NextTick = tickInterval;
        }
    }
}
