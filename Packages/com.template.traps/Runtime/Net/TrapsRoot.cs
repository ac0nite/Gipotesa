using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class TrapsRoot : MonoBehaviour
    {
        [SerializeField] private bool _setupPhase = true;
        [SerializeField] private int _maxCommandsPerSecond = 8;
        [SerializeField] private float _maxCommandDistance = 10f;

        private TrapSetupGate _gate;

        public ITrapEventBus Events { get; private set; }

        public float MaxCommandDistance => _maxCommandDistance;

        private void Awake()
        {
            Events = new TrapEventBus();
            _gate = new TrapSetupGate(_setupPhase, Mathf.Max(1, _maxCommandsPerSecond));
        }

        private void OnEnable()
        {
            MirrorFacade.ServerDisconnected += OnServerDisconnected;
        }

        private void OnDisable()
        {
            MirrorFacade.ServerDisconnected -= OnServerDisconnected;
        }

        public void ServerSetSetupPhase(bool enabled)
        {
            _gate.SetPhase(enabled);
        }

        public bool ServerAllowCommand(NetworkConnectionToClient sender)
        {
            return sender != null && _gate.TryConsume(sender.connectionId, Time.time);
        }

        public bool ServerPlayerWithin(NetworkConnectionToClient sender, Vector3 point)
        {
            var identity = sender != null ? sender.identity : null;
            return identity != null
                && (identity.transform.position - point).sqrMagnitude <= _maxCommandDistance * _maxCommandDistance;
        }

        public void ServerUnlinkSource(uint sourceNetId)
        {
            foreach (var identity in MirrorFacade.ServerSpawned())
            {
                var trap = identity.GetComponent<NetworkTrap>();
                if (trap != null)
                {
                    trap.ServerUnlink(sourceNetId);
                }
            }
        }

        private void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            _gate.Remove(connection.connectionId);
        }
    }
}
