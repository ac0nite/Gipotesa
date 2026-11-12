namespace Template.Traps.Core
{
    public readonly struct DamageAppliedEvent
    {
        public Trap Trap { get; }

        public IDamageable Target { get; }

        public float Amount { get; }

        public DamageAppliedEvent(Trap trap, IDamageable target, float amount)
        {
            Trap = trap;
            Target = target;
            Amount = amount;
        }
    }
}
