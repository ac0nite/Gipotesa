using System;
using System.Collections.Generic;

namespace Template.Traps.Core
{
    public sealed class TrapEventBus : ITrapEventBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        public void Publish<TEvent>(TEvent evt) where TEvent : struct
        {
            if (_handlers.TryGetValue(typeof(TEvent), out var handler))
            {
                ((Action<TEvent>)handler)(evt);
            }
        }

        public void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            _handlers.TryGetValue(typeof(TEvent), out var existing);
            _handlers[typeof(TEvent)] = existing == null
                ? handler
                : Delegate.Combine(existing, handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (_handlers.TryGetValue(typeof(TEvent), out var existing))
            {
                var remaining = Delegate.Remove(existing, handler);
                if (remaining == null)
                {
                    _handlers.Remove(typeof(TEvent));
                }
                else
                {
                    _handlers[typeof(TEvent)] = remaining;
                }
            }
        }
    }
}
