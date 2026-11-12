namespace Template.Traps.Core
{
    public sealed class TrapConfig
    {
        public float TriggerDuration { get; }

        public float CooldownDuration { get; }

        public bool KeepOwnSensor { get; }

        public ILinkRule LinkRule { get; }

        public HeldSignalPolicy HeldSignalPolicy { get; }

        public TrapConfig(float triggerDuration, float cooldownDuration, bool keepOwnSensor, ILinkRule linkRule,
            HeldSignalPolicy heldSignalPolicy = HeldSignalPolicy.None)
        {
            TriggerDuration = triggerDuration;
            CooldownDuration = cooldownDuration;
            KeepOwnSensor = keepOwnSensor;
            LinkRule = linkRule;
            HeldSignalPolicy = heldSignalPolicy;
        }
    }
}
