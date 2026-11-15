using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private bool HasLink(uint sourceId)
        {
            foreach (var id in _trap.LinkSourceIds)
            {
                if (id == sourceId)
                {
                    return true;
                }
            }

            return false;
        }

        private bool FarSpawnVisible()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var trap = identity.GetComponent<NetworkTrap>();
                if (trap != null && Mathf.Abs(trap.transform.position.x) > FarX)
                {
                    return true;
                }
            }

            return false;
        }

        private int TrapCount()
        {
            var count = 0;
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                if (identity.GetComponent<NetworkTrap>() != null)
                {
                    count++;
                }
            }

            return count;
        }

        private NetworkActivator FindFarActivator()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var activator = identity.GetComponent<NetworkActivator>();
                if (activator != null && Mathf.Abs(activator.transform.position.x) > FarX)
                {
                    return activator;
                }
            }

            return null;
        }

        private bool LinkedTrapHasMotion()
        {
            foreach (var id in _linkedTrap.LinkSourceIds)
            {
                if (id == _motionNetId)
                {
                    return true;
                }
            }

            return false;
        }

        private bool LateLinked()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var trap = identity.GetComponent<NetworkTrap>();
                if (trap == null)
                {
                    continue;
                }

                foreach (var id in trap.LinkSourceIds)
                {
                    if (MirrorFacade.TryGetClientSpawned(id, out var source)
                        && source.GetComponent<NetworkActivator>() != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool AnyActivatorOn()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var activator = identity.GetComponent<NetworkActivator>();
                if (activator != null && activator.IsOn)
                {
                    return true;
                }
            }

            return false;
        }

        private bool AnyTargetDamaged()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var target = identity.GetComponent<TrapTarget>();
                if (target != null && target.Health < 99.5f)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
