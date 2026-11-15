using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Content
{
    public sealed class EffectSpec : MonoBehaviour, IEffectModule
    {
        private EffectModule _module;

        [Tooltip("Тот же Trap Profile, что и у NetworkTrap на этом объекте: "
            + "валидатор ловит расхождение. Используются Effect Id, Effect Duration, "
            + "Effect Tick Interval.")]
        [SerializeField] [RequiredReference] private TrapProfile _profile;

        public void Apply(IEffectReceiver receiver, Trap trap, ITrapEventBus events)
        {
            _module?.Apply(receiver, trap, events);
        }

        private void Awake()
        {
            if (!RequiredReferences.Check(this)
                || !RequiredReferences.CheckStrings(_profile, this))
            {
                return;
            }

            if (_profile.EffectDuration <= 0f || _profile.EffectTickInterval < 0f)
            {
                Debug.LogError($"{nameof(EffectSpec)} on {name}: effect duration and tick interval are invalid", this);
                return;
            }

            _module = new EffectModule(_profile.EffectId, _profile.EffectDuration, _profile.EffectTickInterval);
        }
    }
}
