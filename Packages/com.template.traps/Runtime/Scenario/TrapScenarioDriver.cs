using Mirror;
using Template.Traps.Net;
using UnityEngine;

namespace Template.Traps.Scenario
{
    public sealed partial class TrapScenarioDriver : MonoBehaviour
    {
        private const float WalkSpeed = 2.5f;
        private const float WalkOrbitRadius = 3f;
        private const float WalkOrbitSpeed = 0.9f;

        private static readonly Vector3 MotionPosition = new(0f, 0f, 8f);
        private static readonly Vector3 LinkedTrapPosition = new(0f, 0f, -4f);
        private static readonly Vector3 DamageTrapPosition = new(-7f, 0f, 3f);
        private static readonly Vector3 GasTrapPosition = new(-7f, 0f, -4f);
        private static readonly Vector3 WalkInPosition = new(0f, 0.5f, 8f);
        private static readonly Vector3 WalkEntryPosition = new(0f, 0.5f, 2f);
        [SerializeField] [RequiredReference] private GameObject _activatorPrefab;
        [SerializeField] [RequiredReference] private GameObject _damageTrapPrefab;

        [Tooltip("Длительность сценария на хосте в секундах. Аргумент -trapDuration.")] [SerializeField]
        private float _duration = 20f;

        [SerializeField] [RequiredReference] private GameObject _gasTrapPrefab;
        [SerializeField] [RequiredReference] private GameObject _linkedTrapPrefab;
        [SerializeField] [RequiredReference] private NetworkManager _manager;
        [SerializeField] [RequiredReference] private GameObject _motionPrefab;

        [Tooltip("Секунда повторного включения фазы предподготовки после выключения на старте. "
                 + "Меньше 0: шаг отключён. Аргумент -trapPhaseOnAt.")]
        [SerializeField]
        private float _phaseOnAt = 4f;

        [SerializeField] [RequiredReference] private TrapsRoot _root;

        [Tooltip("Секунда подачи сигнала первого активатора. 0 и меньше: шаг отключён. "
                 + "Аргумент -trapSignalAt.")]
        [SerializeField]
        private float _signalAt = -1f;

        [Tooltip("Секунда от старта, когда хост спавнит тестовые объекты. Аргумент -trapSpawnAt.")] [SerializeField]
        private float _spawnAt = 1f;

        [SerializeField] [RequiredReference] private GameObject _targetPrefab;

        [Tooltip("Таймаут сценария на клиенте в секундах, при истечении: FAIL. Аргумент -trapTimeout.")]
        [SerializeField]
        private float _timeout = 12f;

        [SerializeField] [RequiredReference] private GameObject _trapPrefab;
        private uint _act1NetId;
        private uint _act2NetId;
        private NetworkActivator _activator;
        private NetworkActivator _activator2;
        private int _burstSent;
        private TrapTarget _damageTarget;
        private bool _despawned;
        private float _diagAt;
        private bool _dmgSeen;
        private bool _done;
        private uint _farNetId;
        private bool _gasSeen;
        private TrapTarget _gasTarget;
        private Transform _keeper;
        private bool _keeperOrbit;
        private float _keeperPhase;
        private bool _linkedFired;
        private NetworkTrap _linkedTrap;
        private NetworkActivator _motion;
        private uint _motionNetId;
        private bool _motionSeen;
        private bool _phaseOff;
        private bool _phaseOn;
        private int _placeBaseline = -1;
        private TrapPlacer _placer;
        private NetworkIdentity _player;
        private bool _ready;

        private string _role;
        private float _sentAt = -1f;
        private bool _signalled;
        private bool _spawned;
        private int _step;
        private float _stepSince;
        private float _time;
        private NetworkTrap _trap;
        private bool _walkedIn;
        private bool _walkOrbit;
        private float _walkPhase;

        private Vector3 FarPlace => new(_root.MaxCommandDistance * 3f, 0f, 0f);

        private float FarX => _root.MaxCommandDistance * 1.5f;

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
            if (!RequiredReferences.Check(this))
            {
                return;
            }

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
            else if (network is TrapTarget target)
            {
                target.ServerInit(_root);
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

        private void Check(string name)
        {
            Log("CHECK " + name);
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
