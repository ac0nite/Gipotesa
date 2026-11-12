using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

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

            TickPhase();
            SpawnAllWhenDue();
            DespawnSecondWhenLinked();
            SignalWhenDue();
            ObserveTrigger();
            LogHostDiag();

            if (_time >= _duration)
            {
                Finish(_triggered && _trap.LinkSourceIds.Count > 0);
            }
        }

        private void SpawnAllWhenDue()
        {
            if (_spawned || _time < _spawnAt)
            {
                return;
            }

            _activator = Spawn(_activatorPrefab, Vector3.zero).GetComponent<NetworkActivator>();
            _activator2 = Spawn(_activatorPrefab, Vector3.zero).GetComponent<NetworkActivator>();
            _trap = Spawn(_trapPrefab, Vector3.zero).GetComponent<NetworkTrap>();
            Spawn(_activatorPrefab, FarPlace);
            _spawned = true;
            Log($"spawned trap={_trap.netId} act1={_activator.netId} act2={_activator2.netId}");
        }

        private void DespawnSecondWhenLinked()
        {
            if (!_spawned || _despawned || _trap.LinkSourceIds.Count < 2)
            {
                return;
            }

            _despawned = true;
            Log($"despawn act2={_activator2.netId}");
            MirrorFacade.ServerDestroy(_activator2.gameObject);
        }

        private void SignalWhenDue()
        {
            if (!_spawned || _signalled || _time < _signalAt)
            {
                return;
            }

            _signalled = true;
            _activator.ServerSetSignal(true);
            Log("signal on");
        }

        private void ObserveTrigger()
        {
            if (!_spawned || _triggered || _trap.SyncedState != TrapState.Triggered)
            {
                return;
            }

            _triggered = true;
            Log($"triggered links={_trap.LinkSourceIds.Count}");
        }

        private void LogHostDiag()
        {
            if (_time < _diagAt)
            {
                return;
            }

            _diagAt = _time + 2f;
            Log($"conns={MirrorFacade.ServerConnectionCount} spawned={MirrorFacade.ServerSpawnedCount} trapState={_trap?.SyncedState}");
        }

        private void TickPhase()
        {
            if (_phaseOnAt < 0f || _phaseOn)
            {
                return;
            }

            if (!_phaseOff)
            {
                _phaseOff = true;
                _root.ServerSetSetupPhase(false);
                Log("phase off");
                return;
            }

            if (_time >= _phaseOnAt)
            {
                _phaseOn = true;
                _root.ServerSetSetupPhase(true);
                Log("phase on");
            }
        }
    }
}
