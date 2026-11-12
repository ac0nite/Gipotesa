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
        [SerializeField] private float _triggerDuration = 0.25f;
        [SerializeField] private float _cooldownDuration = 2f;
        [SerializeField] private bool _keepOwnSensor;
        [SerializeField] private LinkRuleKind _linkRule = LinkRuleKind.Any;
        [SerializeField] private int _maxLinks = 8;
        [SerializeField] private HeldSignalPolicy _heldSignalPolicy;

        [SyncVar] private TrapState _syncedState = TrapState.Armed;
        [SyncVar] private bool _isOn;

        private readonly SyncList<uint> _linkSourceIds = new SyncList<uint>();
        private readonly Dictionary<uint, ILink> _linksBySource = new Dictionary<uint, ILink>();
        private Trap _trap;
        private int _triggerSerial;

        public TrapState SyncedState => _syncedState;

        public bool IsOn => _isOn;

        public IReadOnlyList<uint> LinkSourceIds => _linkSourceIds;

        public ISignalSource SignalSource => _trap;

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
            ILinkRule rule;
            switch (_linkRule)
            {
                case LinkRuleKind.All:
                    rule = new AllLinkRule(_maxLinks);
                    break;
                case LinkRuleKind.Single:
                    rule = new SingleLinkRule();
                    break;
                default:
                    rule = new AnyLinkRule(_maxLinks);
                    break;
            }

            return new TrapConfig(_triggerDuration, _cooldownDuration, _keepOwnSensor, rule, _heldSignalPolicy);
        }
    }
}
