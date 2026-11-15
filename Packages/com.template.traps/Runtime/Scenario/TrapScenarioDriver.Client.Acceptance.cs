using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private const int RateBurstCount = 25;
        private const float RateRecoverWait = 1.5f;
        private const float WalkInWaitSeconds = 6f;

        private void StepRateBurst()
        {
            if (_burstSent < RateBurstCount)
            {
                _trap.CmdUnlink(_act1NetId);
                _burstSent++;
                return;
            }

            if (_time - _stepSince < RateRecoverWait)
            {
                return;
            }

            if (SendWindowOpen())
            {
                _trap.CmdLink(_act1NetId);
                MarkSent();
            }

            if (HasLink(_act1NetId))
            {
                Check("rate window recovered");
                NextStep();
                return;
            }

            if (_time - _stepSince >= DespawnWaitSeconds)
            {
                Finish(false);
            }
        }

        private void StepLinkMotion()
        {
            if (SendWindowOpen())
            {
                _linkedTrap.CmdLink(_motionNetId);
                MarkSent();
            }

            if (LinkedTrapHasMotion())
            {
                Check("motion linked");
                NextStep();
                return;
            }

            if (_time - _stepSince >= DespawnWaitSeconds)
            {
                Finish(false);
            }
        }

        private void StepWalkIn()
        {
            if (!_walkedIn)
            {
                _player.transform.position = WalkEntryPosition;
                _walkedIn = true;
                return;
            }

            WalkOrbit(_player.transform, ref _walkOrbit, ref _walkPhase);

            if (_motion.IsOn)
            {
                Check("walk in: motion on");
                NextStep();
                return;
            }

            if (_time - _stepSince >= WalkInWaitSeconds)
            {
                Finish(false);
            }
        }

        private static void WalkOrbit(Transform subject, ref bool orbit, ref float phase)
        {
            if (!orbit)
            {
                subject.position = Vector3.MoveTowards(subject.position, WalkInPosition, WalkSpeed * Time.deltaTime);
                orbit = (subject.position - WalkInPosition).sqrMagnitude < 0.04f;
                return;
            }

            phase += WalkOrbitSpeed * Time.deltaTime;
            subject.position = WalkInPosition +
                new Vector3(Mathf.Cos(phase), 0f, Mathf.Sin(phase)) * WalkOrbitRadius;
        }

        private void StepWaitTrigger()
        {
            if (_linkedTrap.LastVisualTriggerId > 0 && _dmgSeen && _gasSeen)
            {
                Check($"ac08 triggered visual={_linkedTrap.LastVisualTriggerId}");
                Finish(true);
                return;
            }

            if (_time - _stepSince >= TriggerRetrySeconds)
            {
                _step = 8;
                _sentAt = -1f;
                _stepSince = _time;
                Log("retry link cycle");
            }
        }
    }
}
