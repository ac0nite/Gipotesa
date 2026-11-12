using System;
using Template.Traps.Core;

namespace Template.Traps.Tests
{
    public sealed class TestCondition : ITriggerCondition
    {
        public event Action Activated;

        public void Tick(float deltaTime)
        {
        }

        public void Stimulate()
        {
            Activated?.Invoke();
        }
    }
}
