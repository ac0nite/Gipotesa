using System;
using System.Collections.Generic;

namespace Template.Traps.Core
{
    public sealed partial class Trap : ISignalSource, ISignalReceiver
    {
        private readonly TrapConfig _config;
        private readonly List<IDamageable> _damageables = new();
        private readonly List<IEffectReceiver> _effectReceivers = new();
        private readonly ITrapEventBus _events;
        private readonly List<ILink> _links = new();
        private readonly Dictionary<ISignalSource, SourceState> _sources = new();
        private bool _linksDirty;
        private bool _linksSatisfied;
        private ITriggerCondition _sensor;
        private int _tick;
        private float _timer;

        public Trap(TrapConfig config, ITrapEventBus events)
        {
            _config = config;
            _events = events;
        }

        public TrapState State { get; private set; } = TrapState.Armed;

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

        public bool IsOn { get; private set; }

        public event Action<SignalChangedEvent> SignalChanged;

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
            while (State is TrapState.Triggered or TrapState.Cooldown)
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
            if (IsOn == isOn)
            {
                return;
            }

            IsOn = isOn;
            var signal = new SignalChangedEvent(this, isOn);
            _events.Publish(signal);
            SignalChanged?.Invoke(signal);
        }

        private sealed class SourceState
        {
            public bool IsOn;
            public int LastTick = -1;
        }
    }
}
