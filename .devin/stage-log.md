# stage-log

## Текущее состояние

Этапы 0-7 закрыты (ревью gate passed на каждом; этап 7 после одной итерации
правок по ревью). Следующий по плану 02: этап 8 (README, тест расширения
AC-09, итоговая проверка набора AC-10).

Pending из этапов:
- Закрыто на этапе 7: late-клиент проверяет состояние (живая связь, IsOn,
  урон на цели), не только SyncList; rate-limit покрыт end-to-end (бёрст
  25 команд, ~20 отказов в host.log, восстановление окна); стартовые
  триггеры Rpc до готовности клиента хоста - принято решение
  документировать ограничение (визуал первых self-fire на хосте может
  быть vis=0, повторные доходят); payload визуального Rpc не расширялся:
  новых визуальных событий в этапе не появилось.
- Закрыто на этапе 6: несовпадение TrapProfile модуля и NetworkTrap ловится валидацией
  в инспекторе; кэш веса occupant'а при входе задокументирован тултипами.
- Поставка по Q1 не отвечена; README и тест расширения AC-09 на этапе 8.

## Проверки последнего прогона (этап 7)

- recompile: чисто.
- EditMode: 63/63 Passed (Logs/stage7-editmode-tests.ndjson), новых тестов
  нет (изменения только в сценарии приёмки и сигнатуре ServerAllowCommand).
- Билд macOS: Succeeded, 0 errors (Builds/trap-scenario/template.app).
- Автосценарий 3 процесса: TRAP SCENARIO RUN PASS на localhost.conf
  (Logs/stage7-scenario-localhost) и localhost-latency.conf latency=50
  jitter=10 (Logs/stage7-scenario-latency). checks=13, rate rejects=20
  на обоих прогонах.
- Визуал вручную через Multiplayer Play Mode: не выполнен, ручной пункт
  на заказчике.
- Ревью gate: passed после одной итерации (Major: place-чек был вакуумным
  при 4 предсуществующих ловушках, исправлено baseline-счётчиком).
- Живая проверка в Editor: валидатор по всей сцене TrapsDemo - 0 замечаний;
  HelpBox на битом конфиге (Logs/stage6-inspector-helpbox.png); гизмо зон
  (Logs/stage6-gizmo-wide.png, stage6-gizmo-sensor.png); SpikeFloorTrap в
  Prefab Mode - 0 замечаний.
- Ревью gate: passed после одной итерации (Major: _root-проверка в Prefab Mode
  исправлена через PrefabStageUtility; Low-фиксы и тесты дополнены).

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
