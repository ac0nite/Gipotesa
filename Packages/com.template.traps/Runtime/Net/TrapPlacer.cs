using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class TrapPlacer : NetworkBehaviour
    {
        [SerializeField] [RequiredReference] private TrapsRoot _root;
        [SerializeField] [RequiredReference] private GameObject _trapPrefab;

        private void Awake()
        {
            RequiredReferences.Check(this);
        }

        [Command(requiresAuthority = false)]
        public void CmdPlaceTrap(Vector3 position, NetworkConnectionToClient sender = null)
        {
            if (_root == null || _trapPrefab == null)
            {
                Reject(RejectReason.NotConfigured);
                return;
            }

            if (!_root.ServerAllowCommand(sender, out var reason))
            {
                Reject(reason);
                return;
            }

            if (!_root.ServerPlayerWithin(sender, position))
            {
                Reject(RejectReason.Distance);
                return;
            }

            SpawnAt(position);
        }

        private void SpawnAt(Vector3 position)
        {
            var spawned = Instantiate(_trapPrefab, position, Quaternion.identity);
            var trap = spawned.GetComponent<NetworkTrap>();
            if (trap == null)
            {
                Debug.LogError($"{nameof(TrapPlacer)}: trap prefab has no {nameof(NetworkTrap)}", this);
                Destroy(spawned);
                return;
            }

            trap.ServerInit(_root);
            MirrorFacade.Spawn(spawned);
        }

        private void Reject(RejectReason reason)
        {
            Debug.Log($"TrapPlacer rejected place: {RejectReasons.Format(reason)}", this);
        }
    }
}
