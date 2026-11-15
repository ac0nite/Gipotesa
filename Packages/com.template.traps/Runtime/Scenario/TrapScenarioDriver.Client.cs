using Mirror;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private void TickClient()
        {
            if (MirrorFacade.ClientActive)
            {
                LogClientDiag();
                LatchAc05();

                if (_role == "late")
                {
                    TickLateClient();
                }
                else if (!_ready)
                {
                    TryBegin();
                }
                else
                {
                    TickMain();
                }
            }

            if (_time > _timeout)
            {
                Finish(false);
            }
        }

        private void LatchAc05()
        {
            if (_dmgSeen && _gasSeen)
            {
                return;
            }

            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                var target = identity.GetComponent<TrapTarget>();
                if (target == null)
                {
                    continue;
                }

                if (!_dmgSeen && target.Health < 99.5f)
                {
                    _dmgSeen = true;
                    Check($"ac05 damage hp={target.Health}");
                }

                if (!_gasSeen && TargetHasEffect(target))
                {
                    _gasSeen = true;
                    Check("ac05 gas");
                }
            }
        }

        private void LogClientDiag()
        {
            if (_time < _diagAt)
            {
                return;
            }

            _diagAt = _time + 2f;
            Log(
                $"connected={NetworkClient.isConnected} ready={NetworkClient.ready} spawned={MirrorFacade.ClientSpawned().Count} trapId={_trap?.netId} actId={_activator?.netId}");
        }

        private void TickLateClient()
        {
            FindSpawned();

            if (LateLinked() && AnyActivatorOn() && AnyTargetDamaged())
            {
                Check("ac07 state: link + isOn + damage");
                Finish(true);
            }
        }

        private void TryBegin()
        {
            FindSpawned();
            if (_trap == null || _activator == null || _activator2 == null || _placer == null
                || _linkedTrap == null || _motion == null || _player == null
                || _trap.netId == 0 || _activator.netId == 0 || _activator2.netId == 0 || _placer.netId == 0
                || _linkedTrap.netId == 0 || _motion.netId == 0)
            {
                return;
            }

            _act1NetId = _activator.netId;
            _act2NetId = _activator2.netId;
            _motionNetId = _motion.netId;
            _ready = true;
            _stepSince = _time;
            Log(
                $"objects trap={_trap.netId} act1={_act1NetId} act2={_act2NetId} motion={_motionNetId} linked={_linkedTrap.netId} placer={_placer.netId}");
        }

        private void TickMain()
        {
            if (SelfLinkVisible() || FarSpawnVisible())
            {
                Finish(false);
                return;
            }

            StepTick();
        }

        private bool SelfLinkVisible()
        {
            return HasLink(_trap.netId);
        }

        private void FindSpawned()
        {
            foreach (var identity in MirrorFacade.ClientSpawned())
            {
                if (identity.isLocalPlayer)
                {
                    _player = identity;
                }

                var trap = identity.GetComponent<NetworkTrap>();
                if (trap != null)
                {
                    ConsiderTrap(trap);
                }

                if (_placer == null)
                {
                    _placer = identity.GetComponent<TrapPlacer>();
                }

                var activator = identity.GetComponent<NetworkActivator>();
                if (activator != null)
                {
                    ConsiderActivator(activator);
                }
            }
        }

        private void ConsiderTrap(NetworkTrap trap)
        {
            if (trap.GetComponent<SensorVolume>() == null)
            {
                _trap = _trap != null ? _trap : trap;
                return;
            }

            var position = trap.transform.position;
            if (Mathf.Abs(position.z - LinkedTrapPosition.z) < 1f && Mathf.Abs(position.x) < 1f)
            {
                _linkedTrap = _linkedTrap != null ? _linkedTrap : trap;
            }
        }

        private void ConsiderActivator(NetworkActivator activator)
        {
            if (activator.GetComponent<SensorVolume>() != null)
            {
                _motion = _motion != null ? _motion : activator;
                return;
            }

            if (_activator == null || activator.netId < _activator.netId)
            {
                _activator2 = _activator;
                _activator = activator;
                return;
            }

            if (_activator2 == null || activator.netId < _activator2.netId)
            {
                _activator2 = activator;
            }
        }
    }
}
