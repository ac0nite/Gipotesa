# stage-log

## Текущее состояние

Этапы 0-6 закрыты (ревью gate passed на каждом; этап 6 после одной итерации
правок по ревью). Следующий по плану 02: этап 7 (расширенная сетевая
синхронизация и приёмочный сценарий по AC-05/AC-07/AC-08 - см. таблицу этапов).

Pending из этапов:
- Этап 3: late-клиент ассертит только SyncList, состояние ловушки расширить на этапе 7.
- Этап 4: rate-limit не покрыт end-to-end сценарием (юнит-тесты TrapSetupGate есть);
  payload визуального RPC только серийник (расширить с новыми визуальными событиями).
- Этап 5: стартовые триггеры могут уйти Rpc до готовности клиента хоста (vis=0 на старте).
- Закрыто на этапе 6: несовпадение TrapProfile модуля и NetworkTrap ловится валидацией
  в инспекторе; кэш веса occupant'а при входе задокументирован тултипами.
- Поставка по Q1 не отвечена; README и тест расширения AC-09 на этапе 8.

## Проверки последнего прогона (этап 6)

- recompile: чисто.
- EditMode: 63/63 Passed (Logs/stage6-editmode-tests.ndjson), включая 12 новых
  тестов валидации и отчёта состояния.
- Билд macOS: Succeeded, 0 errors (Builds/trap-scenario/template.app).
- Автосценарий 3 процесса: TRAP SCENARIO RUN PASS на localhost.conf
  (Logs/stage6-scenario-localhost) и localhost-latency.conf latency=50 jitter=10
  (Logs/stage6-scenario-latency).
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
- Scenario: TrapScenarioDriver (host/client/late), ScenarioArgs, префабы,
  профиль ScenarioTrap, сцена HostClient.
- Tests: 63 EditMode (ядро + TrapSetupGate + слои + валидация конфигов).
