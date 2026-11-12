# stage-log

## Текущее состояние

Этапы 0-4 закрыты (ревью gate passed на каждом). Следующий по плану 02: этап 5
(контент и SO-профили: TrapConfig из инспектора, профили ловушек/активаторов,
набор типов из ТЗ: рычаг, кнопка, датчик движения, шипы и т.п. - см. таблицу этапов).

Pending из этапов:
- Этап 3: late-клиент ассертит только SyncList, состояние ловушки расширить на этапе 7.
- Этап 4: rate-limit не покрыт end-to-end сценарием (юнит-тесты TrapSetupGate есть);
  payload визуального RPC только серийник (расширить с новыми визуальными событиями);
  тайминги драйвера в SerializeField до SO-профилей этапа 5;
  SyncVar-эффектов в Net нет (этап 5, Q5); урон/эффекты в Net на этапе 5-6.
- Поставка по Q1 не отвечена; README и тест расширения AC-09 на этапе 8.

## Проверки последнего прогона (этап 4)

- recompile: чисто.
- EditMode: 51/51 Passed (Logs/stage4-editmode-tests3.ndjson).
- Билд macOS: Succeeded, 0 errors (Builds/stage4/template.app).
- Автосценарий 3 процесса: TRAP SCENARIO RUN PASS на localhost.conf
  (Logs/stage4-scenario-localhost6) и localhost-latency.conf latency=50 jitter=10
  (Logs/stage4-scenario-latency4).
- Отказы в host.log обоих прогонов: phase or rate, distance (place+link), self loop.
- Ревью gate: passed (3 итерации, исправлены M-1 деспавн-приёмник, M-2 дистанция не проверялась,
  N-1 фантомный триггер правила All при деспавне).

## Состав системы сейчас

- Core: Trap (FSM + связи + правила Any/All/Single + модули урона/эффектов),
  TrapActivator, DirectLink, TrapEventBus, интерфейсы (закрытый список).
- Net: NetworkTrap (+Commands partial), NetworkActivator, TrapsRoot (гейт фазы/частоты,
  дистанция, корень связей, unlink по деспавну), TrapSetupGate, TrapPlacer, MirrorFacade.
- Scenario: TrapScenarioDriver (host/client/late, partial: Steps/Probes/Lookup),
  ScenarioArgs, префабы, сцена HostClient (spawnPrefabs: trap+activator).
- Tests: 51 EditMode (ядро + TrapSetupGate).
