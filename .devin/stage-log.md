# stage-log

## Текущее состояние

Этапы 0-8 закрыты (ревью gate passed на каждом; этап 8 с первой итерации).
План 02 выполнен целиком: AC-01..AC-10 проверены.

Pending:
- Поставка по Q1 не отвечена, допущение «отдельный UPM-пакет» сохранено
  в README.
- Визуал срабатывания вручную через Multiplayer Play Mode: ручной пункт
  на заказчике.
- Rpc-гонка стартовых триггеров задокументирована (визуал первых
  self-fire на хосте может быть vis=0, повторные доходят); payload
  визуального Rpc = triggerId, не расширялся.

## Проверки последнего прогона (этап 8)

- recompile: чисто.
- EditMode: 63/63 Passed (Logs/stage8-editmode-tests.ndjson), новых тестов
  нет (runtime-код не менялся).
- Валидатор по новым префабам расширения: 0 замечаний
  (Logs/stage8-validate.txt).
- Билд и автосценарий не прогонялись: изменены только README и ассеты
  (prefab/SO), runtime-файлы не тронуты.
- Ревью gate: passed с первой итерации, исправлены 3 Info по
  формулировкам README.

## Состав системы сейчас

- Core: Trap (FSM + связи + правила Any/All/Single + модули урона/эффектов),
  TrapActivator, DirectLink, TrapEventBus, интерфейсы (закрытый список, 11 штук).
- Net: NetworkTrap (+Commands partial, конфиг из TrapProfile), NetworkActivator
  (SensorProfile), TrapsRoot, TrapSetupGate, TrapPlacer, MirrorFacade, TrapProfile,
  SensorProfile, SensorVolume, TrapTarget, WeightSource, WeightMode.
- Content: ZoneTargets, NearestTarget, FlatDamage, EffectSpec; SO-конфиги, материалы,
  6 префабов (3 ловушки + 3 активатора из Q7), демо-сцена TrapsDemo.
- Editor: TrapConfigValidator + TrapIssue (plain C#, валидация конфигов),
  10 инспекторов компонентов (HelpBox + блок состояния в Play Mode, Mirror-
  инспектор сохранён), TrapInspectorSections, TrapStateReport + CONTEXT-меню
  Log Trap State, SensorVolumeGizmos.
- Scenario: TrapScenarioDriver (host/client/late + приёмочные шаги
  rate-burst/link-motion/walk-in/orbit-keeper), ScenarioArgs, префабы
  (ScenarioPlayer +CharacterController +NetworkTransformReliable C2S,
  ScenarioTarget), профиль ScenarioTrap, сцена HostClient (контентные
  MotionSensor/SpikeFloorTrap/GasFlaskTrap в спавне драйвера).
- Tests: 63 EditMode (ядро + TrapSetupGate + слои + валидация конфигов).
- Docs: Packages/com.template.traps/README.md (установка, рецепты типов,
  ограничения).
- Расширение AC-09 в Assets/TrapsExtension/: PoisonDartTrap (зона +
  NearestTarget + EffectSpec), HeavyMotionSensor (скорость + вес).
