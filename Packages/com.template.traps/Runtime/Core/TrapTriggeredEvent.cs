namespace Template.Traps.Core
{
    public readonly struct TrapTriggeredEvent
    {
        public Trap Trap { get; }

        public TrapTriggeredEvent(Trap trap)
        {
            Trap = trap;
        }
    }
}
