using System;
using System.Collections.Generic;
using Template.Traps.Core;
using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed partial class NetworkTrap : NetworkBehaviour
    {
        [SerializeField] private TrapsRoot _root;
        [SerializeField] private TrapProfile _profile;
        [SerializeField] private NetworkIdentity[] _initialSources;

        [SyncVar] private TrapState _syncedState = TrapState.Armed;
        [SyncVar] private bool _isOn;

        private readonly SyncList<uint> _linkSourceIds = new SyncList<uint>();
        private readonly Dictionary<uint, ILink> _linksBySource = new Dictionary<uint, ILink>();
        private Trap _trap;
        private int _triggerSerial;
        private bool _linksInitialized;
        private float _linkDeadline;

        public TrapState SyncedState => _syncedState;

        public bool IsOn => _isOn;

        public IReadOnlyList<uint> LinkSourceIds => _linkSourceIds;

        public ISignalSource SignalSource => _trap;

        public TrapProfile Profile => _profile;

        public int LastVisualTriggerId { get; private set; }

        public event Action<int> VisualTriggered;

        public void ServerInit(TrapsRoot root)
        {
            _root = root;
        }

        public override void OnStartServer()
        {
            if (_root == null)
            {
                Debug.LogError($"{nameof(NetworkTrap)} on {name}: {nameof(TrapsRoot)} is not set", this);
                return;
            }

            _trap = new Trap(BuildConfig(), _root.Events);
            _trap.Sensor = GetComponent<ITriggerCondition>();
            _trap.Selector = GetComponent<ITargetSelector>();
            _trap.Damage = GetComponent<IDamageModule>();
            _trap.Effect = GetComponent<IEffectModule>();
            _root.Events.Subscribe<TrapTriggeredEvent>(OnTrapTriggered);
            _syncedState = _trap.State;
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

        private void Update()
        {
            if (!isServer || _trap == null)
            {
                return;
            }

            if (!_linksInitialized)
            {
                LinkInitialSources();
            }

            _trap.Tick(Time.deltaTime);

            if (_syncedState != _trap.State)
            {
                _syncedState = _trap.State;
            }

            if (_isOn != _trap.IsOn)
            {
                _isOn = _trap.IsOn;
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
                    Debug.LogWarning($"{nameof(NetworkTrap)} on {name}: failed to link {failed} initial source(s)", this);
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
            if (_profile == null)
            {
                return new TrapConfig(0.25f, 2f, false, new AnyLinkRule(8));
            }

            ILinkRule rule;
            switch (_profile.LinkRule)
            {
                case LinkRuleKind.All:
                    rule = new AllLinkRule(_profile.MaxLinks);
                    break;
                case LinkRuleKind.Single:
                    rule = new SingleLinkRule();
                    break;
                default:
                    rule = new AnyLinkRule(_profile.MaxLinks);
                    break;
            }

            return new TrapConfig(_profile.TriggerDuration, _profile.CooldownDuration,
                _profile.KeepOwnSensor, rule, _profile.HeldSignalPolicy);
        }
    }
}
