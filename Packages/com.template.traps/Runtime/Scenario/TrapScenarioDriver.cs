using Mirror;
using Template.Traps.Core;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver : MonoBehaviour
    {
        [SerializeField] private NetworkManager _manager;
        [SerializeField] private TrapsRoot _root;
        [SerializeField] private GameObject _trapPrefab;
        [SerializeField] private GameObject _activatorPrefab;
        [SerializeField] private float _spawnAt = 1f;
        [SerializeField] private float _signalAt = 5f;
        [SerializeField] private float _phaseOnAt = 4f;
        [SerializeField] private float _duration = 20f;
        [SerializeField] private float _timeout = 12f;

        private string _role;
        private float _time;
        private bool _done;
        private bool _triggered;
        private bool _spawned;
        private bool _signalled;
        private bool _despawned;
        private bool _phaseOff;
        private bool _phaseOn;
        private bool _ready;
        private bool _placed;
        private int _step;
        private float _sentAt = -1f;
        private float _stepSince;
        private uint _act1NetId;
        private uint _act2NetId;
        private uint _farNetId;
        private float _diagAt;
        private NetworkTrap _trap;
        private NetworkActivator _activator;
        private NetworkActivator _activator2;
        private TrapPlacer _placer;

        private void Awake()
        {
            _role = ScenarioArgs.Get("-trapRole", "");
            if (_role.Length == 0)
            {
                enabled = false;
                return;
            }

            _spawnAt = ScenarioArgs.Get("-trapSpawnAt", _spawnAt);
            _signalAt = ScenarioArgs.Get("-trapSignalAt", _signalAt);
            _phaseOnAt = ScenarioArgs.Get("-trapPhaseOnAt", _phaseOnAt);
            _duration = ScenarioArgs.Get("-trapDuration", _duration);
            _timeout = ScenarioArgs.Get("-trapTimeout", _timeout);
            ApplyLatency();
        }

        private void Start()
        {
            Log("role " + _role);
            switch (_role)
            {
                case "host":
                    _manager.StartHost();
                    break;
                case "client":
                case "late":
                    _manager.networkAddress = ScenarioArgs.Get("-trapAddress", _manager.networkAddress);
                    _manager.StartClient();
                    break;
                default:
                    Finish(false);
                    break;
            }
        }

        private void Update()
        {
            if (_done)
            {
                return;
            }

            _time += Time.deltaTime;
            if (_role == "host")
            {
                TickHost();
            }
            else
            {
                TickClient();
            }
        }

        private Vector3 FarPlace => new Vector3(_root.MaxCommandDistance * 3f, 0f, 0f);

        private float FarX => _root.MaxCommandDistance * 1.5f;

        private GameObject Spawn(GameObject prefab, Vector3 position)
        {
            var spawned = Instantiate(prefab, position, Quaternion.identity);
            var network = spawned.GetComponent<NetworkBehaviour>();
            if (network is NetworkTrap trap)
            {
                trap.ServerInit(_root);
            }
            else if (network is NetworkActivator activator)
            {
                activator.ServerInit(_root);
            }

            MirrorFacade.Spawn(spawned);
            return spawned;
        }

        private void ApplyLatency()
        {
            var latency = ScenarioArgs.Get("-trapLatency", 0f);
            var jitter = ScenarioArgs.Get("-trapJitter", 0f);
            var loss = ScenarioArgs.Get("-trapLoss", 0f);
            if (latency <= 0f && jitter <= 0f && loss <= 0f)
            {
                return;
            }

            var simulation = gameObject.AddComponent<LatencySimulation>();
            simulation.wrap = _manager.transport;
            simulation.latency = latency;
            simulation.jitter = jitter;
            simulation.unreliableLoss = loss;
            simulation.unreliableScramble = 0f;
            _manager.transport = simulation;
            Log($"latency={latency} jitter={jitter} loss={loss}");
        }

        private void Log(string message)
        {
            Debug.Log($"TRAPSCEN|{_role}|{message}");
        }

        private void Finish(bool passed)
        {
            if (_done)
            {
                return;
            }

            _done = true;
            Debug.Log($"TRAPSCEN|{_role}|RESULT {(passed ? "PASS" : "FAIL")}");
            Application.Quit(passed ? 0 : 1);
        }
    }
}
