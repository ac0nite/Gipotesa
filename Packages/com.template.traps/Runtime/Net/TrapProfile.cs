using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [CreateAssetMenu(fileName = "TrapProfile", menuName = "Template/Traps/Trap Profile")]
    public sealed class TrapProfile : ScriptableObject
    {
        [SerializeField] private float _cooldownDuration = 2f;
        [SerializeField] private float _effectDuration = 1f;
        [SerializeField] private LinkRuleKind _linkRule = LinkRuleKind.Any;
        [SerializeField] private int _maxLinks = 8;
        [SerializeField] private float _triggerDuration = 0.25f;
        [SerializeField] private float _damageAmount;
        [SerializeField] [NotEmpty] private string _effectId;
        [SerializeField] private float _effectTickInterval;
        [SerializeField] private HeldSignalPolicy _heldSignalPolicy;
        [SerializeField] private bool _keepOwnSensor;

        public float TriggerDuration => _triggerDuration;

        public float CooldownDuration => _cooldownDuration;

        public bool KeepOwnSensor => _keepOwnSensor;

        public LinkRuleKind LinkRule => _linkRule;

        public int MaxLinks => _maxLinks;

        public HeldSignalPolicy HeldSignalPolicy => _heldSignalPolicy;

        public float DamageAmount => _damageAmount;

        public string EffectId => _effectId;

        public float EffectDuration => _effectDuration;

        public float EffectTickInterval => _effectTickInterval;
    }
}
