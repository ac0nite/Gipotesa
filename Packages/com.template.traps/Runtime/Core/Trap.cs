using System;
using System.Collections.Generic;

namespace Template.Traps.Core
{
    public sealed partial class Trap : ISignalSource, ISignalReceiver
    {
        private sealed class SourceState
        {
            public bool IsOn;
            public int LastTick = -1;
        }

        private readonly TrapConfig _config;
        private readonly ITrapEventBus _events;
        private readonly Dictionary<ISignalSource, SourceState> _sources = new Dictionary<ISignalSource, SourceState>();
        private readonly List<ILink> _links = new List<ILink>();
        private readonly List<IDamageable> _damageables = new List<IDamageable>();
        private readonly List<IEffectReceiver> _effectReceivers = new List<IEffectReceiver>();
        private ITriggerCondition _sensor;
        private float _timer;
        private int _tick;
        private bool _isOn;
        private bool _linksSatisfied;
        private bool _linksDirty;

        public TrapState State { get; private set; } = TrapState.Armed;

        public bool IsOn => _isOn;

        public event Action<SignalChangedEvent> SignalChanged;

        public ITriggerCondition Sensor
        {
            get => _sensor;
            set
            {
                if (_sensor != null)
                {
                    _sensor.Activated -= OnSensorActivated;
                }

                _sensor = value;

                if (_sensor != null)
                {
                    _sensor.Activated += OnSensorActivated;
                }
            }
        }

        public ITargetSelector Selector { get; set; }

        public IDamageModule Damage { get; set; }

        public IEffectModule Effect { get; set; }

        public Trap(TrapConfig config, ITrapEventBus events)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        public void Tick(float deltaTime)
        {
            _tick++;

            if (_linksDirty)
            {
                _linksDirty = false;
                EvaluateLinks();
            }

            _sensor?.Tick(deltaTime);
            AdvanceState(deltaTime);
        }

        private void AdvanceState(float deltaTime)
        {
            var remaining = deltaTime;
            while (State == TrapState.Triggered || State == TrapState.Cooldown)
            {
                _timer -= remaining;
                if (_timer > 0f)
                {
                    return;
                }

                remaining = -_timer;
                if (State == TrapState.Triggered)
                {
                    State = TrapState.Cooldown;
                    _timer = _config.CooldownDuration;
                    SetSignal(false);
                }
                else
                {
                    State = TrapState.Armed;
                    if ((_config.HeldSignalPolicy & HeldSignalPolicy.RetriggerWhileHeld) != 0 && AreLinksSatisfied())
                    {
                        TryTrigger();
                    }

                    return;
                }
            }
        }

        public void Disable()
        {
            if (State == TrapState.Disabled)
            {
                return;
            }

            State = TrapState.Disabled;
            _timer = 0f;
            SetSignal(false);
        }

        public void Enable()
        {
            if (State != TrapState.Disabled)
            {
                return;
            }

            State = TrapState.Armed;
            if ((_config.HeldSignalPolicy & HeldSignalPolicy.FireOnEnable) != 0 && AreLinksSatisfied())
            {
                TryTrigger();
            }
        }

        private void OnSensorActivated()
        {
            if (_sources.Count > 0 && !_config.KeepOwnSensor)
            {
                return;
            }

            TryTrigger();
        }

        private void TryTrigger()
        {
            if (State != TrapState.Armed)
            {
                return;
            }

            State = TrapState.Triggered;
            _timer = _config.TriggerDuration;
            _events.Publish(new TrapTriggeredEvent(this));
            ApplyModules();
            SetSignal(true);
        }

        private void ApplyModules()
        {
            if (Selector == null)
            {
                return;
            }

            _damageables.Clear();
            _effectReceivers.Clear();
            Selector.CollectDamageables(_damageables);
            Selector.CollectEffectReceivers(_effectReceivers);

            foreach (var damageable in _damageables)
            {
                Damage?.Apply(damageable, this, _events);
            }

            foreach (var receiver in _effectReceivers)
            {
                Effect?.Apply(receiver, this, _events);
            }
        }

        private void SetSignal(bool isOn)
        {
            if (_isOn == isOn)
            {
                return;
            }

            _isOn = isOn;
            var signal = new SignalChangedEvent(this, isOn);
            _events.Publish(signal);
            SignalChanged?.Invoke(signal);
        }
    }
}
