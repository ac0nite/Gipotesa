using System.Collections.Generic;

namespace Template.Traps.Core
{
    public interface ITargetSelector
    {
        void CollectDamageables(ICollection<IDamageable> results);

        void CollectEffectReceivers(ICollection<IEffectReceiver> results);
    }
}
