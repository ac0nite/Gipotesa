using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class NetworkActivator : NetworkBehaviour
    {
        [Tooltip("На сценовых объектах заполняется вручную. У спавненных приходит через "
                 + "ServerInit до спавна, в префабе не заполняется.")]
        [SerializeField]
        [RequiredReference(RuntimeAssigned = true)]
        private TrapsRoot _root;

        private TrapActivator _core;

        private SensorVolume _zone;

        [field: SyncVar] public bool IsOn { get; private set; }

        public ISignalSource SignalSource => _core;

        private void Update()
        {
            if (!isServer || IsOn == _core.IsOn)
            {
                return;
            }

            IsOn = _core.IsOn;
        }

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

            _core = new TrapActivator(_root.Events);

            _zone = GetComponent<SensorVolume>();
            if (_zone != null)
            {
                _zone.Entered += OnZoneEntered;
                _zone.Emptied += OnZoneEmptied;
            }
        }

        public override void OnStopServer()
        {
            if (_zone != null)
            {
                _zone.Entered -= OnZoneEntered;
                _zone.Emptied -= OnZoneEmptied;
            }

            if (_root != null)
            {
                _root.ServerUnlinkSource(netId);
            }
        }

        private void OnZoneEntered()
        {
            ServerSetSignal(true);
        }

        private void OnZoneEmptied()
        {
            ServerSetSignal(false);
        }

        public void ServerSetSignal(bool isOn)
        {
            _core?.SetSignal(isOn);
        }
    }
}
