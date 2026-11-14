# stage-log

## Текущее состояние

Этапы 0-5 закрыты (ревью gate passed на каждом). Следующий по плану 02: этап 6
(расширенная сетевая синхронизация и приёмочный сценарий по AC-05/AC-07/AC-08 -
см. таблицу этапов).

Pending из этапов:
- Этап 3: late-клиент ассертит только SyncList, состояние ловушки расширить на этапе 7.
- Этап 4: rate-limit не покрыт end-to-end сценарием (юнит-тесты TrapSetupGate есть);
  payload визуального RPC только серийник (расширить с новыми визуальными событиями).
- Этап 5: стартовые триггеры могут уйти Rpc до готовности клиента хоста (vis=0 на старте);
  FlatDamage/EffectSpec держат вторую ссылку на TrapProfile (несоответствие с NetworkTrap
  возможно ошибкой конфига); вес occupant'а кэшируется при входе в зону (WeightSource,
  добавленный после входа, не пересчитывается).
- Поставка по Q1 не отвечена; README и тест расширения AC-09 на этапе 8.

## Проверки последнего прогона (этап 5)

- recompile: чисто.
- EditMode: 51/51 Passed (Logs/stage5-tests2.txt).
- Билд macOS: Succeeded, 0 errors (Builds/trap-scenario/template.app).
- Автосценарий 3 процесса: TRAP SCENARIO RUN PASS на localhost.conf
  (Logs/trap-scenario-localhost2) и localhost-latency.conf latency=50 jitter=10
  (Logs/trap-scenario-latency2).
- Живая проверка Play Mode (TrapsDemo): датчик->связь->триггер->урон, CharacterController
  нажимает плиту без Rigidbody, газовый эффект на цели, засев occupants при ручном
  StartHost.
- Ревью gate: passed (1 итерация с правками: H-1 засев occupants до старта сервера,
  Low: Refresh только в Update, дедлайн связей, валидация EffectSpec).

## Состав системы сейчас

- Core: Trap (FSM + связи + правила Any/All/Single + модули урона/эффектов),
  TrapActivator, DirectLink, TrapEventBus, интерфейсы (закрытый список, 11 штук).
- Net: NetworkTrap (+Commands partial, конфиг из TrapProfile), NetworkActivator
  (SensorProfile), TrapsRoot, TrapSetupGate, TrapPlacer, MirrorFacade, TrapProfile,
  SensorProfile, SensorVolume, TrapTarget.
- Content: ZoneTargets, NearestTarget, FlatDamage, EffectSpec; SO-конфиги, материалы,
  6 префабов (3 ловушки + 3 активатора из Q7), демо-сцена TrapsDemo.
- Scenario: TrapScenarioDriver (host/client/late), ScenarioArgs, префабы,
  профиль ScenarioTrap, сцена HostClient.
- Tests: 51 EditMode (ядро + TrapSetupGate + слои).
