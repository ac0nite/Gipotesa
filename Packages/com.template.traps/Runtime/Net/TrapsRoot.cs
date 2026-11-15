using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed class TrapsRoot : MonoBehaviour
    {
        [Tooltip("Разрешить постановку и связывание ловушек на старте. "
                 + "Дальше фазой управляет режим игры через ServerSetSetupPhase.")]
        [SerializeField]
        private bool _setupPhase = true;

        [Tooltip("Лимит команд игрока (постановка, связь, отвязка) в секунду на соединение. "
                 + "Значения меньше 1 приводятся к 1.")]
        [SerializeField]
        private int _maxCommandsPerSecond = 8;

        [Tooltip("Максимальная дистанция от объекта игрока до точки постановки, "
                 + "ловушки и источника связи.")]
        [SerializeField]
        private float _maxCommandDistance = 10f;

        private TrapSetupGate _gate;

        public ITrapEventBus Events { get; } = new TrapEventBus();

        public float MaxCommandDistance => _maxCommandDistance;

        private TrapSetupGate Gate =>
            _gate ??= new TrapSetupGate(_setupPhase, Mathf.Max(1, _maxCommandsPerSecond));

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
            Gate.SetPhase(enabled);
        }

        public bool ServerAllowCommand(NetworkConnectionToClient sender, out RejectReason reason)
        {
            reason = RejectReason.None;
            if (sender == null)
            {
                reason = RejectReason.NoSender;
                return false;
            }

            if (!Gate.PhaseEnabled)
            {
                reason = RejectReason.PhaseOff;
                return false;
            }

            if (!Gate.TryConsume(sender.connectionId, Time.time))
            {
                reason = RejectReason.RateLimit;
                return false;
            }

            return true;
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
            Gate.Remove(connection.connectionId);
        }
    }
}
