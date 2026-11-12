using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private const float RetryInterval = 0.75f;
        private const float RejectProbeSeconds = 1.5f;
        private const float DespawnWaitSeconds = 6f;
        private const float TriggerRetrySeconds = 4f;

        private static readonly Vector3 NearPlacePosition = new Vector3(1f, 0f, 0f);

        private void StepTick()
        {
            switch (_step)
            {
                case 0:
                    StepRejectProbe();
                    break;
                case 1:
                    StepLinkBoth();
                    break;
                case 2:
                    StepDistanceProbe();
                    break;
                case 3:
                    StepWaitDespawnCleanup();
                    break;
                case 4:
                    StepUnlink();
                    break;
                case 5:
                    StepRelink();
                    break;
                case 6:
                    StepPlaceNear();
                    break;
                default:
                    StepWaitTrigger();
                    break;
            }
        }

        private void StepLinkBoth()
        {
            if (SendWindowOpen())
            {
                _trap.CmdLink(_act1NetId);
                _trap.CmdLink(_act2NetId);
                MarkSent();
            }

            if (!MirrorFacade.TryGetClientSpawned(_act2NetId, out _))
            {
                Log("act2 despawned");
                NextStep();
                return;
            }

            if (_time - _stepSince >= DespawnWaitSeconds)
            {
                Finish(false);
            }
        }

        private void StepWaitDespawnCleanup()
        {
            if (HasLink(_act1NetId) && !HasLink(_act2NetId))
            {
                Log("despawn cleanup ok");
                NextStep();
                return;
            }

            if (_time - _stepSince >= DespawnWaitSeconds)
            {
                Finish(false);
            }
        }

        private void StepUnlink()
        {
            if (SendWindowOpen())
            {
                _trap.CmdUnlink(_act1NetId);
                MarkSent();
            }

            if (_trap.LinkSourceIds.Count == 0)
            {
                Log("unlink ok");
                NextStep();
            }
        }

        private void StepRelink()
        {
            if (SendWindowOpen())
            {
                _trap.CmdLink(_act1NetId);
                MarkSent();
            }

            if (HasLink(_act1NetId))
            {
                Log("relink ok");
                NextStep();
            }
        }

        private void StepPlaceNear()
        {
            if (_placed)
            {
                NextStep();
                return;
            }

            if (SendWindowOpen())
            {
                _placer.CmdPlaceTrap(NearPlacePosition);
                MarkSent();
            }

            if (TrapCount() >= 2)
            {
                _placed = true;
                Log("place ok");
                NextStep();
            }
        }

        private void StepWaitTrigger()
        {
            if (_trap.SyncedState == TrapState.Triggered && _trap.LastVisualTriggerId > 0)
            {
                Log($"triggered visual={_trap.LastVisualTriggerId}");
                Finish(true);
                return;
            }

            if (_time - _stepSince >= TriggerRetrySeconds)
            {
                _step = 4;
                _sentAt = -1f;
                _stepSince = _time;
                Log("retry link cycle");
            }
        }

        private bool SendWindowOpen()
        {
            return _sentAt < 0f || _time - _sentAt >= RetryInterval;
        }

        private void MarkSent()
        {
            _sentAt = _time;
        }

        private void NextStep()
        {
            _step++;
            _sentAt = -1f;
            _stepSince = _time;
        }
    }
}
