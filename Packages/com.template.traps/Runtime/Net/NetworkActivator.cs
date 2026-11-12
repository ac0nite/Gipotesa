using Template.Traps.Core;
using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class NetworkActivator : NetworkBehaviour
    {
        [SerializeField] private TrapsRoot _root;
        [SyncVar] private bool _isOn;

        private TrapActivator _core;

        public bool IsOn => _isOn;

        public ISignalSource SignalSource => _core;

        public void ServerInit(TrapsRoot root)
        {
            _root = root;
        }

        public override void OnStartServer()
        {
            if (_root == null)
            {
                Debug.LogError($"{nameof(NetworkActivator)} on {name}: {nameof(TrapsRoot)} is not set", this);
                return;
            }

            _core = new TrapActivator(_root.Events);
        }

        public override void OnStopServer()
        {
            if (_root != null)
            {
                _root.ServerUnlinkSource(netId);
            }
        }

        public void ServerSetSignal(bool isOn)
        {
            _core?.SetSignal(isOn);
        }

        private void Update()
        {
            if (!isServer || _core == null || _isOn == _core.IsOn)
            {
                return;
            }

            _isOn = _core.IsOn;
        }
    }
}
