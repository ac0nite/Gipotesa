namespace Template.Traps.Core
{
    public interface IEffectModule
    {
        void Apply(IEffectReceiver receiver, Trap trap, ITrapEventBus events);
    }
}
