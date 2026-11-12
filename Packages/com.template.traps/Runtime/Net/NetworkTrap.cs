using System;
using System.Collections.Generic;
using Template.Traps.Core;
using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class NetworkTrap : NetworkBehaviour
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
            if (_root != null)
            {
                _root.Events.Unsubscribe<TrapTriggeredEvent>(OnTrapTriggered);
            }
        }

        [Command(requiresAuthority = false)]
        public void CmdLink(uint sourceNetId)
        {
            if (_trap == null || _linksBySource.ContainsKey(sourceNetId))
            {
                return;
            }

            if (!MirrorFacade.TryGetServerSpawned(sourceNetId, out var identity))
            {
                return;
            }

            var source = FindSignalSource(identity);
            if (source == null)
            {
                return;
            }

            var link = new DirectLink(source, _trap);
            if (!_trap.Connect(link))
            {
                return;
            }

            _linksBySource[sourceNetId] = link;
            _linkSourceIds.Add(sourceNetId);
        }

        [Command(requiresAuthority = false)]
        public void CmdUnlink(uint sourceNetId)
        {
            if (_trap == null || !_linksBySource.TryGetValue(sourceNetId, out var link))
            {
                return;
            }

            _trap.Disconnect(link);
            _linksBySource.Remove(sourceNetId);
            _linkSourceIds.Remove(sourceNetId);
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

        private static ISignalSource FindSignalSource(NetworkIdentity identity)
        {
            var activator = identity.GetComponent<NetworkActivator>();
            if (activator != null)
            {
                return activator.SignalSource;
            }

            var trap = identity.GetComponent<NetworkTrap>();
            return trap != null ? trap.SignalSource : null;
        }
    }
}
