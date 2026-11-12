using System;

namespace Template.Traps.Core
{
    public interface ITriggerCondition
    {
        event Action Activated;

        void Tick(float deltaTime);

        void Stimulate();
    }
}
