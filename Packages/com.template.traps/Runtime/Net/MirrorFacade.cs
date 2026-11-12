using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace Template.Traps.Net
{
    public static class MirrorFacade
    {
        public static event Action<NetworkConnectionToClient> ServerDisconnected
        {
            add { NetworkServer.OnDisconnectedEvent += value; }
            remove { NetworkServer.OnDisconnectedEvent -= value; }
        }

        public static bool ServerActive => NetworkServer.active;

        public static bool ClientActive => NetworkClient.active;

        public static bool TryGetServerSpawned(uint netId, out NetworkIdentity identity)
        {
            return NetworkServer.spawned.TryGetValue(netId, out identity);
        }

        public static bool TryGetClientSpawned(uint netId, out NetworkIdentity identity)
        {
            return NetworkClient.spawned.TryGetValue(netId, out identity);
        }

        public static ICollection<NetworkIdentity> ClientSpawned()
        {
            return NetworkClient.spawned.Values;
        }

        public static ICollection<NetworkIdentity> ServerSpawned()
        {
            return NetworkServer.spawned.Values;
        }

        public static void ServerDestroy(GameObject spawned)
        {
            NetworkServer.Destroy(spawned);
        }

        public static int ServerConnectionCount => NetworkServer.connections.Count;

        public static int ServerSpawnedCount => NetworkServer.spawned.Count;

        public static void Spawn(GameObject spawned)
        {
            NetworkServer.Spawn(spawned);
        }

    }
}
