namespace Template.Traps.Core
{
    public interface IDamageModule
    {
        void Apply(IDamageable target, Trap trap, ITrapEventBus events);
    }
}
