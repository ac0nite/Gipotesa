using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    [RequireComponent(typeof(NetworkIdentity))]
    public sealed class TrapPlacer : NetworkBehaviour
    {
        [SerializeField] private TrapsRoot _root;
        [SerializeField] private GameObject _trapPrefab;

        private void Awake()
        {
            if (_root == null || _trapPrefab == null)
            {
                Debug.LogError($"{nameof(TrapPlacer)} on {name}: {nameof(TrapsRoot)} or trap prefab is not set", this);
            }
        }

        [Command(requiresAuthority = false)]
        public void CmdPlaceTrap(Vector3 position, NetworkConnectionToClient sender = null)
        {
            if (_root == null || _trapPrefab == null)
            {
                Reject("not configured");
                return;
            }

            if (!_root.ServerAllowCommand(sender, out var reason))
            {
                Reject(reason);
                return;
            }

            if (!_root.ServerPlayerWithin(sender, position))
            {
                Reject("distance");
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

        private void Reject(string reason)
        {
            Debug.Log($"TrapPlacer rejected place: {reason}", this);
        }
    }
}
