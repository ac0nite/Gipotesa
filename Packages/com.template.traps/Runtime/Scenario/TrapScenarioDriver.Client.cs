using Template.Traps.Net;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private void TickClient()
        {
            if (MirrorFacade.ClientActive)
            {
                LogClientDiag();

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

        private void LogClientDiag()
        {
            if (_time < _diagAt)
            {
                return;
            }

            _diagAt = _time + 2f;
            Log($"connected={Mirror.NetworkClient.isConnected} ready={Mirror.NetworkClient.ready} spawned={MirrorFacade.ClientSpawned().Count} trapId={_trap?.netId} actId={_activator?.netId}");
        }

        private void TickLateClient()
        {
            if (_trap == null || _activator == null)
            {
                FindSpawned();
                return;
            }

            if (_trap.netId == 0 || _activator.netId == 0)
            {
                return;
            }

            if (AnyTrapHasLink(_activator.netId))
            {
                Finish(true);
            }
        }

        private void TryBegin()
        {
            FindSpawned();
            if (_trap == null || _activator == null || _activator2 == null || _placer == null
                || _trap.netId == 0 || _activator.netId == 0 || _activator2.netId == 0 || _placer.netId == 0)
            {
                return;
            }

            _act1NetId = _activator.netId;
            _act2NetId = _activator2.netId;
            _ready = true;
            _stepSince = _time;
            Log($"objects trap={_trap.netId} act1={_act1NetId} act2={_act2NetId} placer={_placer.netId}");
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
                if (_trap == null)
                {
                    _trap = identity.GetComponent<NetworkTrap>();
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

        private void ConsiderActivator(NetworkActivator activator)
        {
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
