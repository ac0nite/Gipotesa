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
        [SerializeField] private float _duration = 20f;
        [SerializeField] private float _timeout = 12f;

        private string _role;
        private float _time;
        private bool _done;
        private bool _triggered;
        private bool _spawned;
        private bool _signalled;
        private bool _linkSent;
        private float _diagAt;
        private NetworkTrap _trap;
        private NetworkActivator _activator;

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
            _duration = ScenarioArgs.Get("-trapDuration", _duration);
            _timeout = ScenarioArgs.Get("-trapTimeout", _timeout);
            ApplyLatency();
            MirrorFacade.RegisterSpawnable(_trapPrefab);
            MirrorFacade.RegisterSpawnable(_activatorPrefab);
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

        private GameObject Spawn(GameObject prefab)
        {
            var spawned = Instantiate(prefab);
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
