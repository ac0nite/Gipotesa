using Mirror;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Editor
{
    public static class TrapStateReport
    {
        public static string Build(Component component)
        {
            if (component == null)
            {
                return "no component";
            }

            if (component is NetworkTrap trap)
            {
                return $"{NetSide(trap)} state={trap.SyncedState} on={trap.IsOn} "
                    + $"links={trap.LinkSourceIds.Count} visual={trap.LastVisualTriggerId}";
            }

            if (component is NetworkActivator activator)
            {
                return $"{NetSide(activator)} on={activator.IsOn}";
            }

            if (component is SensorVolume volume)
            {
                return $"occupied={volume.Occupied} occupants={volume.OccupantCount}";
            }

            if (component is TrapTarget target)
            {
                return $"{NetSide(target)} health={target.Health} effects={target.ActiveEffects.Count}";
            }

            if (component is NetworkBehaviour net)
            {
                return NetSide(net);
            }

            return "no runtime state";
        }

        private static string NetSide(NetworkBehaviour net)
        {
            if (net.netIdentity == null)
            {
                return "net=offline";
            }

            if (net.isServer && net.isClient)
            {
                return "net=host";
            }

            return $"net={(net.isServer ? "server" : net.isClient ? "client" : "offline")}";
        }
    }
}
