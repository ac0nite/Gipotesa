using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestDamageable : IDamageable
    {
        public float TotalDamage { get; private set; }

        public int Hits { get; private set; }

        public void ApplyDamage(float amount)
        {
            TotalDamage += amount;
            Hits++;
        }
    }
}
