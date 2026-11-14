using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class EffectSpec : MonoBehaviour, IEffectModule
    {
        [SerializeField] private TrapProfile _profile;
        private EffectModule _module;

        private void Awake()
        {
            if (_profile == null || string.IsNullOrEmpty(_profile.EffectId))
            {
                Debug.LogError($"{nameof(EffectSpec)} on {name}: effect is not configured", this);
                return;
            }

            if (_profile.EffectDuration <= 0f || _profile.EffectTickInterval < 0f)
            {
                Debug.LogError($"{nameof(EffectSpec)} on {name}: effect duration and tick interval are invalid", this);
                return;
            }

            _module = new EffectModule(_profile.EffectId, _profile.EffectDuration, _profile.EffectTickInterval);
        }

        public void Apply(IEffectReceiver receiver, Trap trap, ITrapEventBus events)
        {
            _module?.Apply(receiver, trap, events);
        }
    }
}
