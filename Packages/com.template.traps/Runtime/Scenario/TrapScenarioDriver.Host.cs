using Template.Traps.Core;
using Template.Traps.Net;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private void TickHost()
        {
            if (!MirrorFacade.ServerActive)
            {
                return;
            }

            if (!_spawned && _time >= _spawnAt)
            {
                _activator = Spawn(_activatorPrefab).GetComponent<NetworkActivator>();
                _trap = Spawn(_trapPrefab).GetComponent<NetworkTrap>();
                _spawned = true;
                Log($"spawned trap={_trap.netId} activator={_activator.netId}");
            }

            if (_spawned && !_signalled && _time >= _signalAt)
            {
                _signalled = true;
                _activator.ServerSetSignal(true);
                Log("signal on");
            }

            if (_spawned && !_triggered && _trap.SyncedState == TrapState.Triggered)
            {
                _triggered = true;
                Log($"triggered links={_trap.LinkSourceIds.Count}");
            }

            if (_time >= _diagAt)
            {
                _diagAt = _time + 2f;
                Log($"conns={MirrorFacade.ServerConnectionCount} spawned={MirrorFacade.ServerSpawnedCount} trapState={_trap?.SyncedState}");
            }

            if (_time >= _duration)
            {
                Finish(_triggered && _trap.LinkSourceIds.Count > 0);
            }
        }
    }
}
