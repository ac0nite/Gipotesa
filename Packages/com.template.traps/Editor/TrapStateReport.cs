using Mirror;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Editor
{
    public static class TrapStateReport
    {
        public static bool HasState(Component component)
        {
            return component is NetworkTrap || component is NetworkActivator
                                            || component is SensorVolume || component is TrapTarget
                                            || component is NetworkBehaviour;
        }

        public static string Build(Component component)
        {
            if (component == null)
            {
                return "no component";
            }

            var known = BuildKnown(component);
            if (known != null)
            {
                return known;
            }

            return component is NetworkBehaviour net ? NetSide(net) : "no runtime state";
        }

        private static string BuildKnown(Component component)
        {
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

            return null;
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
