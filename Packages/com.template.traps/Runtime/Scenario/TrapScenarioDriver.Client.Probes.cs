using Template.Traps.Net;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver
    {
        private void StepRejectProbe()
        {
            if (SendWindowOpen())
            {
                _placer.CmdPlaceTrap(FarPlace);
                _trap.CmdLink(_trap.netId);
                MarkSent();
            }

            if (_time - _stepSince >= RejectProbeSeconds)
            {
                Log("reject probe done");
                NextStep();
            }
        }

        private void StepDistanceProbe()
        {
            if (_farNetId == 0)
            {
                var far = FindFarActivator();
                if (far != null)
                {
                    _farNetId = far.netId;
                }
            }
            else if (SendWindowOpen())
            {
                _placer.CmdPlaceTrap(FarPlace);
                _trap.CmdLink(_farNetId);
                _trap.CmdLink(_trap.netId);
                MarkSent();
            }

            if (_time - _stepSince < RejectProbeSeconds)
            {
                return;
            }

            if (_farNetId == 0 || HasLink(_farNetId))
            {
                Finish(false);
                return;
            }

            Log("distance probe done");
            NextStep();
        }
    }
}
