using System;
using System.Collections.Generic;
using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed partial class NetworkTrap : NetworkBehaviour
    {
        [Tooltip("Стартовые связи для сценовых ловушек: NetworkIdentity активаторов или других "
                 + "ловушек. Сервер линкует их при старте с дедлайном 5 секунд.")]
        [SerializeField]
        private NetworkIdentity[] _initialSources;

        [Tooltip("Настройки типа ловушки: тайминги, правило связей, урон, эффект.")]
        [SerializeField]
        [RequiredReference]
        private TrapProfile _profile;

        [Tooltip("На сценовых объектах заполняется вручную. У спавненных приходит через "
                 + "ServerInit до спавна, в префабе не заполняется.")]
        [SerializeField]
        [RequiredReference(RuntimeAssigned = true)]
        private TrapsRoot _root;

        private readonly Dictionary<uint, ILink> _linksBySource = new();
        private float _linkDeadline;
        private bool _linksInitialized;

        private readonly SyncList<uint> _linkSourceIds = new();

        private Trap _trap;
        private int _triggerSerial;

        [field: SyncVar] public TrapState SyncedState { get; private set; } = TrapState.Armed;

        [field: SyncVar] public bool IsOn { get; private set; }

        public IReadOnlyList<uint> LinkSourceIds => _linkSourceIds;

        public ISignalSource SignalSource => _trap;

        public TrapProfile Profile => _profile;

        public int LastVisualTriggerId { get; private set; }

        private void Update()
        {
            if (!isServer)
            {
                return;
            }

            if (!_linksInitialized)
            {
                LinkInitialSources();
            }

            _trap.Tick(Time.deltaTime);

            if (SyncedState != _trap.State)
            {
                SyncedState = _trap.State;
            }

            if (IsOn != _trap.IsOn)
            {
                IsOn = _trap.IsOn;
            }
        }

        public event Action<int> VisualTriggered;

        public void ServerInit(TrapsRoot root)
        {
            _root = root;
        }

        public override void OnStartServer()
        {
            if (!RequiredReferences.Check(this))
            {
                return;
            }

            _trap = new Trap(BuildConfig(), _root.Events);
            _trap.Sensor = GetComponent<ITriggerCondition>();
            _trap.Selector = GetComponent<ITargetSelector>();
            _trap.Damage = GetComponent<IDamageModule>();
            _trap.Effect = GetComponent<IEffectModule>();
            _root.Events.Subscribe<TrapTriggeredEvent>(OnTrapTriggered);
            SyncedState = _trap.State;
        }

        public override void OnStopServer()
        {
            DisconnectSources();

            if (_root != null)
            {
                _root.ServerUnlinkSource(netId);
                _root.Events.Unsubscribe<TrapTriggeredEvent>(OnTrapTriggered);
            }
        }

        private void LinkInitialSources()
        {
            if (_initialSources == null || _initialSources.Length == 0)
            {
                _linksInitialized = true;
                return;
            }

            if (_linkDeadline == 0f)
            {
                _linkDeadline = Time.time + 5f;
            }

            var done = true;
            var failed = 0;
            foreach (var source in _initialSources)
            {
                if (source != null && !ServerLink(source.netId))
                {
                    done = false;
                    failed++;
                }
            }

            if (done || Time.time >= _linkDeadline)
            {
                if (!done)
                {
                    Debug.LogWarning($"{nameof(NetworkTrap)} on {name}: failed to link {failed} initial source(s)",
                        this);
                }

                _linksInitialized = true;
            }
        }

        private void OnTrapTriggered(TrapTriggeredEvent evt)
        {
            if (!ReferenceEquals(evt.Trap, _trap))
            {
                return;
            }

            _triggerSerial++;
            RpcTrapTriggered(_triggerSerial);
        }

        [ClientRpc(channel = Channels.Reliable)]
        private void RpcTrapTriggered(int triggerId)
        {
            LastVisualTriggerId = triggerId;
            VisualTriggered?.Invoke(triggerId);
        }

        private TrapConfig BuildConfig()
        {
            ILinkRule rule = _profile.LinkRule switch
            {
                LinkRuleKind.All => new AllLinkRule(_profile.MaxLinks),
                LinkRuleKind.Single => new SingleLinkRule(),
                _ => new AnyLinkRule(_profile.MaxLinks)
            };

            return new TrapConfig(_profile.TriggerDuration, _profile.CooldownDuration,
                _profile.KeepOwnSensor, rule, _profile.HeldSignalPolicy);
        }
    }
}
