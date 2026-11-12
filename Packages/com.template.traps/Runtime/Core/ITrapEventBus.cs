using System;

namespace Template.Traps.Core
{
    public interface ITrapEventBus
    {
        void Publish<TEvent>(TEvent evt) where TEvent : struct;

        void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;

        void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;
    }
}
