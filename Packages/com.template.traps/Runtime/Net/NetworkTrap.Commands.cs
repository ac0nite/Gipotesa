using Mirror;
using Template.Traps.Core;
using UnityEngine;

namespace Template.Traps.Net
{
    public sealed partial class NetworkTrap
    {
        [Command(requiresAuthority = false)]
        public void CmdLink(uint sourceNetId, NetworkConnectionToClient sender = null)
        {
            if (_trap == null)
            {
                return;
            }

            if (!_root.ServerAllowCommand(sender, out var reason))
            {
                RejectLink(reason);
                return;
            }

            if (sourceNetId == netId)
            {
                RejectLink(RejectReason.SelfLoop);
                return;
            }

            if (!TryResolveSource(sourceNetId, out var identity, out var source))
            {
                return;
            }

            if (!PlayerWithinLink(sender, identity))
            {
                RejectLink(RejectReason.Distance);
                return;
            }

            ConnectSource(sourceNetId, source);
        }

        [Command(requiresAuthority = false)]
        public void CmdUnlink(uint sourceNetId, NetworkConnectionToClient sender = null)
        {
            if (_trap == null)
            {
                return;
            }

            if (!AllowUnlinkCommand(sender, sourceNetId))
            {
                return;
            }

            ServerUnlink(sourceNetId);
        }

        public bool ServerLink(uint sourceNetId)
        {
            if (_trap == null || sourceNetId == netId)
            {
                return false;
            }

            if (!TryResolveSource(sourceNetId, out _, out var source))
            {
                return false;
            }

            ConnectSource(sourceNetId, source);
            return _linksBySource.ContainsKey(sourceNetId);
        }

        public void ServerUnlink(uint sourceNetId)
        {
            if (_trap == null || !_linksBySource.TryGetValue(sourceNetId, out var link))
            {
                return;
            }

            _trap.Disconnect(link);
            _linksBySource.Remove(sourceNetId);
            _linkSourceIds.Remove(sourceNetId);
        }

        private void DisconnectSources()
        {
            if (_trap == null)
            {
                return;
            }

            _trap.Disable();

            foreach (var link in _linksBySource.Values)
            {
                _trap.Disconnect(link);
            }

            _linksBySource.Clear();
            _linkSourceIds.Clear();
        }

        private bool TryResolveSource(uint sourceNetId, out NetworkIdentity identity, out ISignalSource source)
        {
            identity = null;
            source = null;
            if (_linksBySource.ContainsKey(sourceNetId)
                || !MirrorFacade.TryGetServerSpawned(sourceNetId, out identity))
            {
                return false;
            }

            source = FindSignalSource(identity);
            return source != null;
        }

        private bool PlayerWithinLink(NetworkConnectionToClient sender, NetworkIdentity identity)
        {
            return _root.ServerPlayerWithin(sender, transform.position)
                   && _root.ServerPlayerWithin(sender, identity.transform.position);
        }

        private bool AllowUnlinkCommand(NetworkConnectionToClient sender, uint sourceNetId)
        {
            if (!_root.ServerAllowCommand(sender, out var reason))
            {
                RejectLink(RejectReason.UnlinkNested, reason);
                return false;
            }

            if (!_linksBySource.ContainsKey(sourceNetId))
            {
                return false;
            }

            if (!_root.ServerPlayerWithin(sender, transform.position))
            {
                RejectLink(RejectReason.UnlinkNested, RejectReason.Distance);
                return false;
            }

            return true;
        }

        private void ConnectSource(uint sourceNetId, ISignalSource source)
        {
            var link = new DirectLink(source, _trap);
            if (!_trap.Connect(link))
            {
                return;
            }

            _linksBySource[sourceNetId] = link;
            _linkSourceIds.Add(sourceNetId);
        }

        private void RejectLink(RejectReason reason, params RejectReason[] nested)
        {
            Debug.Log($"NetworkTrap {netId} rejected command: {RejectReasons.Format(reason, nested)}", this);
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
