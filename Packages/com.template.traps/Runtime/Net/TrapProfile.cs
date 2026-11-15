using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [CreateAssetMenu(fileName = "TrapProfile", menuName = "Template/Traps/Trap Profile")]
    public sealed class TrapProfile : ScriptableObject
    {
        [Tooltip("Сколько секунд ловушка держит сигнал после срабатывания, затем уходит в перезарядку.")]
        [SerializeField]
        private float _triggerDuration = 0.25f;

        [Tooltip("Перезарядка после срабатывания, секунд. С флагом RetriggerWhileHeld ловушка "
                 + "пересрабатывает после каждого кулдауна, пока держится сигнал связи.")]
        [SerializeField]
        private float _cooldownDuration = 2f;

        [Tooltip("Собственный датчик ловушки работает и при наличии связей. "
                 + "Без флага ловушка со связями срабатывает только от сигналов источников.")]
        [SerializeField]
        private bool _keepOwnSensor;

        [Tooltip("Правило сочетания сигналов связей: Any - активен хотя бы один источник, "
                 + "All - активны все, Single - ровно одна связь, Max Links игнорируется.")]
        [SerializeField]
        private LinkRuleKind _linkRule = LinkRuleKind.Any;

        [Tooltip("Максимум входящих связей. При Link Rule = Single всегда одна, поле игнорируется.")] [SerializeField]
        private int _maxLinks = 8;

        [Tooltip("Поведение при удержанном сигнале связи. Без флагов: срабатывание только по фронту "
                 + "правила. FireOnEnable: сработать при включении ловушки под удержанным сигналом. "
                 + "RetriggerWhileHeld: пересрабатывать после каждого кулдауна, пока сигнал держится "
                 + "(замкнутая цепочка в этом режиме крутится по кулдауну).")]
        [SerializeField]
        private HeldSignalPolicy _heldSignalPolicy;

        [Tooltip("Урон за срабатывание, читается модулем FlatDamage. 0 и меньше: урон не наносится.")] [SerializeField]
        private float _damageAmount;

        [Tooltip("Идентификатор эффекта, который EffectSpec вешает на цели. "
                 + "Пустой: модуль EffectSpec не активируется.")]
        [SerializeField]
        [NotEmpty]
        private string _effectId;

        [Tooltip("Длительность эффекта в секундах. Должна быть больше 0, "
                 + "иначе EffectSpec пишет ошибку и не работает.")]
        [SerializeField]
        private float _effectDuration = 1f;

        [Tooltip("Интервал тика эффекта в секундах (события EffectTickedEvent). 0: без тиков.")] [SerializeField]
        private float _effectTickInterval;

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
