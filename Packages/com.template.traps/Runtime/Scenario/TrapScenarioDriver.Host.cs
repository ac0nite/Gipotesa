using Mirror;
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
            KeepMotionAlive();
            LogHostDiag();

            if (_time >= _duration)
            {
                Finish(_linkedFired && _dmgSeen && _gasSeen && _trap.LinkSourceIds.Count > 0);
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
            _motion = Spawn(_motionPrefab, MotionPosition).GetComponent<NetworkActivator>();
            _linkedTrap = Spawn(_linkedTrapPrefab, LinkedTrapPosition).GetComponent<NetworkTrap>();
            Spawn(_damageTrapPrefab, DamageTrapPosition);
            _damageTarget = Spawn(_targetPrefab, DamageTrapPosition).GetComponent<TrapTarget>();
            Spawn(_gasTrapPrefab, GasTrapPosition);
            _gasTarget = Spawn(_targetPrefab, GasTrapPosition).GetComponent<TrapTarget>();
            _spawned = true;
            Log(
                $"spawned trap={_trap.netId} act1={_activator.netId} act2={_activator2.netId} motion={_motion.netId} linked={_linkedTrap.netId}");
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
            if (!_spawned || _signalled || _signalAt <= 0f || _time < _signalAt)
            {
                return;
            }

            _signalled = true;
            _activator.ServerSetSignal(true);
            Log("signal on (manual)");
        }

        private void ObserveTrigger()
        {
            if (!_spawned)
            {
                return;
            }

            if (!_motionSeen && _motion.IsOn)
            {
                _motionSeen = true;
                Check("ac08 motion signal on");
            }

            if (!_linkedFired && _linkedTrap.SyncedState == TrapState.Triggered)
            {
                _linkedFired = true;
                Check($"ac08 linked trap fired links={_linkedTrap.LinkSourceIds.Count}");
            }

            if (!_dmgSeen && _damageTarget.Health < 99.5f)
            {
                _dmgSeen = true;
                Check($"ac05 damage hp={_damageTarget.Health}");
            }

            if (!_gasSeen && TargetHasEffect(_gasTarget))
            {
                _gasSeen = true;
                Check("ac05 gas on target");
            }
        }

        private static bool TargetHasEffect(TrapTarget target)
        {
            foreach (var effect in target.ActiveEffects)
            {
                if (effect == "gas")
                {
                    return true;
                }
            }

            return false;
        }

        private void KeepMotionAlive()
        {
            if (!_linkedFired)
            {
                return;
            }

            if (_keeper == null)
            {
                var player = NetworkClient.localPlayer;
                if (player == null)
                {
                    return;
                }

                _keeper = player.transform;
            }

            WalkOrbit(_keeper, ref _keeperOrbit, ref _keeperPhase);
        }

        private void LogHostDiag()
        {
            if (_time < _diagAt)
            {
                return;
            }

            _diagAt = _time + 2f;
            Log(
                $"conns={MirrorFacade.ServerConnectionCount} spawned={MirrorFacade.ServerSpawnedCount} trapState={_trap?.SyncedState} linkedState={_linkedTrap?.SyncedState} motionOn={_motion?.IsOn}");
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
