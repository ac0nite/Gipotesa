using Template.Traps.Core;
using Template.Traps.Net;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private void TickClient()
        {
            if (!MirrorFacade.ClientActive)
            {
                if (_time > _timeout)
                {
                    Finish(false);
                }

                return;
            }

            if (_time >= _diagAt)
            {
                _diagAt = _time + 2f;
                Log($"connected={Mirror.NetworkClient.isConnected} ready={Mirror.NetworkClient.ready} spawned={MirrorFacade.ClientSpawned().Count} trapId={_trap?.netId} actId={_activator?.netId}");
            }

            if (_trap == null || _activator == null)
            {
                FindSpawned();
            }
            else
            {
                TickConnected();
            }

            if (_time > _timeout)
            {
                Finish(false);
            }
        }

        private void TickConnected()
        {
            if (_trap.netId == 0 || _activator.netId == 0)
            {
                return;
            }

            if (_role == "late")
            {
                TickLate();
                return;
            }

            TickMain();
        }

        private void TickLate()
        {
            if (HasLink())
            {
                Finish(true);
            }
        }

        private void TickMain()
        {
            if (!_linkSent)
            {
                _linkSent = true;
                _trap.CmdLink(_activator.netId);
                Log("link sent");
            }

            if (_trap.SyncedState != TrapState.Triggered)
            {
                return;
            }

            if (_trap.LastVisualTriggerId > 0)
            {
                Log($"visual id={_trap.LastVisualTriggerId}");
                Finish(true);
            }
        }

        private bool HasLink()
        {
            foreach (var sourceId in _trap.LinkSourceIds)
            {
                if (sourceId == _activator.netId)
                {
                    return true;
                }
            }

            return false;
        }

        private void FindSpawned()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                if (_trap == null)
                {
                    _trap = identity.GetComponent<NetworkTrap>();
                }

                if (_activator == null)
                {
                    _activator = identity.GetComponent<NetworkActivator>();
                }
            }
        }
    }
}
