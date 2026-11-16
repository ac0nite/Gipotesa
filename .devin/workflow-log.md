# workflow-log

## 2026-11-10: trap-system, анализ ТЗ, TDD, вопросы

- Документы: docs/trap-system/01-analysis-questions.md (R1-R7, Q1-Q9, D1-D10), 02-gdd.md (AC-01..AC-12), 03-tdd.md, questions.csv.
- Ревью 1 (process-verify:reviewer): gate failed. F1 Major (AC-08 нельзя проверить в host-режиме), F2-F9 Low/Info. Все исправлены.
- Ревью 2 (тот же reviewer, повторно): gate passed. G1, G2 Info исправлены.
- Ловушка: в одном процессе Mirror даёт только host, проверка «чистый клиент» (AC-08, AC-09) только двумя процессами.
- CSV: UTF-8 с BOM, разделитель «;», колонки «Номер; Вопрос (пояснение); Ответ», только Q1-Q9. Генерируется из раздела 3 файла 01 скриптом python (парсинг ### Qn). После правок 01 пересобирать CSV.
- Проверка тире: grep по [—–] в docs/trap-system пусто.

## 2026-11-10: trap-system, сверка с исходным ТЗ

- 00-brief был пересказом: не хватало оговорки R3 «в зависимости от предусмотренной архитектурой логики» и фразы R8 «позволять создавать различные типы ловушек». Бриф заменён дословным текстом.
- Вопрос о сочетании сигналов удалён (ТЗ отдаёт логику архитектуре), вместо него D11 (ILinkRule на типе ловушки) и сигнал с состоянием в ядре. Вопросы перенумерованы: Q1-Q8. Добавлены D12, AC-13, AC-14.
- Ревью 1: gate failed (F1 Major: ядро и типы Mirror, F2 Major: Trap.Receive без команды), F3-F7 Low/Info. Исправлены.
- Ревью 2: gate passed, I1-I2 Info исправлены.
- Ловушка: перед анализом сверять бриф с исходным текстом ТЗ заказчика.

## 2026-11-10: trap-system, план реализации (пересборка)

- Каталог docs/trap-system отсутствовал, собран заново: 00-brief (дословное ТЗ), 01-analysis-questions (R1-R8, D1-D10, Q1-Q8, вне рамок), 02-implementation-plan (слои, этапы 0-8 с дефолтами, AC-01..AC-10, риски), questions.csv.
- Ревью (reviewer в чистом контексте): gate passed. L-2 (R4 в Q4) и I-1 (дефолты этапов) исправлены, CSV пересобран.
- Ловушка: grep по [—–] через shell на macOS даёт ложные совпадения (байтовый диапазон), проверять инструментом grep.
- Q8 (масштаб) удалён: ответ не меняет систему. Interest management настраивается в NetworkManager проекта, ловушка в покое трафика не шлёт. Вместо вопроса D11 (совместимость с interest management). Вопросы: Q1-Q7, CSV пересобран.
- Ревью после удаления Q8: gate passed. Low исправлены: AC-02 уточнён режимом «только сигнал» (D4), опора D10 расширена до R4, R8. Метку R4 в Q4 оставили: на Q4 ссылается D10. Вопросы не менялись, CSV актуален.
- Формат CSV изменён: колонки «№; Вопрос; Ответ». В ячейке «Вопрос»: текст вопроса (до последней строки с «?»), пустая строка, пояснение. Заголовок вопроса и метки R в CSV не идут. UTF-8 с BOM, «;», многострочные ячейки в кавычках. Генерация из раздела 3 файла 01.

## 2026-11-12: trap-system, этап 0 (подготовка)

- Проект пересоздан `unity projects create` на 6000.3.28f1 (com.unity.template.urp-blank) во временной папке, перенесены Assets, Packages, ProjectSettings. Cinemachine из manifest убран, harness возвращён.
- На проекте был открыт Editor 6000.6.2f1 (pid 17164): по решению пользователя завершён kill, без сохранения.
- Mirror 96.11.3 с GitHub (sha256 сверен), импорт через AssetDatabase.ImportPackage. Ошибки #4131 в консоли ожидаемы до 96.11.4.
- Пакет com.template.traps: 5 asmdef, LayerDependencyTests 3/3. Пробой проверено: Net из Packages компилируется против Mirror из Assets, Weaver отрабатывает (пробные файлы удалены).
- Сцена HostClient: хост в Editor + headless-сборка клиентом, connections=2.
- Ревью в чистом контексте: Minor (лишние ссылки Tests) исправлен; headlessStartMode=AutoStartClient пересмотреть на этапе 3.
- Переименование: проект productName = template, пакет com.gipotesa.traps -> com.template.traps, слои Gipotesa.Traps.* -> Template.Traps.* (asmdef, namespace, тесты, docs, AGENTS.md). Тесты 3/3 после переименования.
- Перед этапом 1: переименовать папку проекта Gipotesa -> template (Editor закрыт, unity open по новому пути, unity status проверить).

## 2026-11-12: trap-system, этап 1 (ядро)

- Ядро в Packages/com.template.traps/Runtime/Core: Trap (FSM Armed/Triggered/Cooldown/Disabled), связи ILink/DirectLink, правила Any/All/Single, TrapActivator как эталонный ISignalSource, модули IDamageModule/IEffectModule/ITargetSelector, TrapEventBus. Часть объёма этапа 2 ушла в этап 1 (IDamageable, IEffectReceiver, события урона/эффекта): без них сигнатуры модулей не собираются.
- Ревю (process-verify:reviewer, коммит ef9b305): gate passed, Blocker/Major нет.
- Low исправлены: несогласованность level/edge удержанного сигнала -> HeldSignalPolicy (None/FireOnEnable/RetriggerWhileHeld, D15, решение пользователя: конфигурируемо); Activator -> TrapActivator (коллизия с System.Activator, .meta guid сохранён git mv); закрыты слепые зоны тестов (датчик без связей при keepOwnSensor=false, стимул в Cooldown, оба режима удержанного сигнала); SensorDoesNotRetriggerDuringCooldown переименован по смыслу в SensorRetriggersAfterCooldown.
- Принято без действий (Info): исключение подписчика шины прерывает TryTrigger (fail-fast, контракт «подписчик не бросает»); событие SignalChangedEvent уходит в шину раньше распространения по связям (зафиксированный порядок); Sensor.Tick работает в Disabled; tickInterval в IEffectReceiver не ассертится (закрыть на этапе 2); ITargetSelector не разделён по семействам целей; SameTickSignalBurst не ловит удаление LastTick-гейта.
- Проверки: unity recompile (чисто), `unity command test run --mode editor --filter Template.Traps.Tests --filter-type Assembly --format json` -> 29/29 Passed, лог Logs/stage1-editmode-tests.ndjson.
- Ловушка: Enable() искусственно создавал фронт удержанного сигнала (сброс _linksSatisfied), выход из кулдауна нет: два пути в Armed давали разное поведение. После D15 оба пути идут через AreLinksSatisfied() по флагам политики.
- Аудит guard'ов (process-verify:guard-reachability) по Runtime/Core: мёртвых нет, degrade/remove не требуется. Все проверки достижимы через публичный API, доменные условия или контракты на границах. Самый слабый signal.Source == null в OnSignal оставлен: без него словарь бросает ArgumentNullException на чужом событии.
- Аудит аллокаций: горячие пути (Tick, сигналы, срабатывание, шина) без GC alloc, подтверждено тестом TrapAllocationTests.TickSignalAndFireCycleDoNotAllocate через Is.Not.AllocatingGCMemory() (UTF, Recorder "GC.Alloc"). Аллокации только на топологии: SourceState на источник, Delegate.Combine на подписке, рост списка связей. sealed на Trap/правилах даёт девиртуализацию в IL2CPP.
- Ловушка: GC.GetAllocatedBytesForCurrentThread() в этом рантайме всегда 0 (sanity-check на byte[4096] даёт дельту 0), для alloc-тестов только констрейнт UTF. Is.Not.AllocatingGCMemory() требует using UnityEngine.TestTools.Constraints (extension на ConstraintExpression), одного alias на Is мало.

## 2026-11-12: trap-system, этап 2 (цели и события)

- Модуль эффектов с длительностью в Core: ActiveEffect (struct-запись), EffectReceiver (IEffectReceiver: ApplyEffect с refresh при повторе, RemoveEffect, Tick с EffectTickedEvent по интервалу, авто-снятие с EffectRemovedEvent), EffectModule (IEffectModule, валидация в конструкторе). Тестовый дабл TestEffectModule удалён, тесты идут на боевом EffectModule. Семантика: повтор = refresh без стекинга, тик на границе истечения срабатывает до снятия (NextTick <= Remaining), тики позже истечения не стреляют.
- Владелец жизненного цикла EffectReceiver (кто вызывает Tick) появится на этапе 3 в Net. SyncVar-эффектов там же (Q5).
- Ревью (process-verify:reviewer): gate passed, Blocker/Major нет. Исправлены Low: реентерабельность Tick (события публикуются после мутации списка через FIFO-очередь _pending: подписчик может снимать и обновлять эффекты из обработчиков), NaN-валидация (!(x > 0) вместо x <= 0), поздняя валидация в EffectModule (перенесена в конструктор). Закрыты пробелы тестов: payload событий, валидация параметров, порядок «тик -> снятие», refresh/remove из обработчика тика.
- Принято без действий (Info): лимита тиков за вызов нет (патологический tickInterval это ошибка конфига, семантика «каждый интервал = событие» сохранена); Duration в EffectAppliedEvent оставлен (payload, симметрия с DamageAppliedEvent.Amount); ActiveEffects отдаёт внутренний List как IReadOnlyList (стандартный риск); EffectRemovedEvent не различает ручное снятие и истечение (ТЗ «снятие» покрыто).
- Проверки: unity recompile (чисто), `unity command test run --mode editor --filter Template.Traps.Tests --filter-type Assembly --format json` -> 45/45 Passed, лог Logs/stage2-editmode-tests.ndjson. Аллокационный тест расширен: EffectReceiver.Tick с тикающим эффектом внутри Is.Not.AllocatingGCMemory().
- Pending этапа 1 закрыт: tickInterval ассертится (TrapFireTests.EffectModuleAppliesEffectToReceiver, LastTickInterval в TestEffectReceiver).
- Аудит guard'ов по диффу этапа 2: мёртвых нет, degrade/remove не требуется. Все throw на границах (ctor EffectReceiver/EffectModule, параметры ApplyEffect) и под Assert.Throws; index < 0 в RemoveEffect это Try-API. IsActive/RemoveEffect с null возвращают false, а не бросают: осознанная асимметрия Try-API. Tick(deltaTime < 0) не валидируется, как и Trap.Tick.

## 2026-11-12: подключён UniTask

- Решение пользователя: async-фреймворк проекта это UniTask. Правило в AGENTS.md: Coroutine и async Task не использовать, спорное спрашивать. Core остаётся чистым синхронным C#.
- manifest: `"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11"`. Ловушка: путь из скилла `src/UniTask/Assets/UniTask` на теге 2.5.11 не существует (pathspec error), пакет живёт в `src/UniTask/Assets/Plugins/UniTask`.
- Установка: `unity command package add --name <git-url> --confirm true --wait true` (package resolve сам новую git-зависимость не дотянул). recompile чисто, recompile_status без ошибок.
- Если asmdef пакета позже сошлётся на UniTask, он станет зависимостью поставки: в README (этап 8) рядом с Mirror добавить шаг установки.

## 2026-11-12: trap-system, этап 3 (сеть, Mirror)

- Слой Net: NetworkTrap (SyncVar состояния и IsOn, SyncList<uint> источников связей, CmdLink/CmdUnlink с requiresAuthority=false и серверной валидацией, надёжный ClientRpc визуала с серийным номером), NetworkActivator (SyncVar IsOn, ServerSetSignal), TrapsRoot (владелец шины и корня связей), MirrorFacade (вся статика Mirror внутри Net), LinkRuleKind.
- Слой Scenario (Template.Traps.Scenario): TrapScenarioDriver на три роли (host/client/late), ScenarioArgs (парсинг -trap* аргументов), LatencySimulation из conf, префабы ScenarioTrap/ScenarioActivator/ScenarioPlayer. Сцена HostClient: NetworkManager + KcpTransport (debugLog=0), TrapsRoot, драйвер, headlessStartMode=DoNothing, playerPrefab=ScenarioPlayer, autoCreatePlayer=1.
- Корневая причина долгого FAIL: в Mirror 96.11.3 NetworkServer.SetClientReady вызывает SpawnObserversForConnection только при conn.identity != null. Без player у нового соединения снапшот спавнов не отправляется: поздний клиент получал 0 объектов, а подключившийся до спавна - только голые SpawnMessage без обёртки Started/Finished, объекты навсегда в deferred с netId=0 (CmdLink отбрасывался). Чинится минимальным player-префабом и autoCreatePlayer: AddPlayerForConnection ставит conn.identity, после чего уходит Started/Spawn/Finished.
- Ловушка: «localhost» на macOS ресолвится в ::1, ответы KCP терялись; адрес клиента в conf = 127.0.0.1.
- LatencySimulation живёт в сборке Mirror.Transports, ссылка добавлена в asmdef Scenario.
- Ревью (process-verify:reviewer): gate passed, Blocker/Major нет. Исправлены: late-клиент проверял связь только при SyncedState==Triggered (к моменту входа ловушка уже в Armed, проверка никогда не выполнялась) - ветка late вынесена и проверяет SyncList без привязки к состоянию; TickConnected разбит на TickLate/TickMain; KcpTransport.debugLog в сцене снят.
- Принято без действий: F1 (late ассертит только SyncList, проверку состояния расширить на этапе 7: сейчас ловушка ко входу в Armed, дефолт SyncVar), F2 (FindSpawned опрашивает spawned в Update - драйвер приёмки, не фиче-код), F3/F5 (валидация CmdLink по дистанции/частоте/фазе - результат этапа 4), F4 (тайминги в SerializeField до появления SO-профилей этапа 5), F6 (payload RPC только серийник - тип один, расширить с новыми визуальными событиями), F8 (урона/эффектов в Net пока нет, AC-05/AC-08 проверены как репликация состояния и Rpc), F13 (очистка связей при деспавне - в API отвязывания этапа 4).
- Проверки: unity recompile чисто; EditMode `unity command test run --mode editor --filter Template.Traps.Tests --filter-type Assembly --format json` -> 45/45 Passed (Logs/stage3-editmode-tests.log); билд `unity command build run --target StandaloneOSX --output-path Builds/stage3/template.app --options '["Development"]'` -> Succeeded, 0 errors; автосценарий `tools/trap-scenario/run-trap-scenario.sh` в трёх процессах -> TRAP SCENARIO RUN PASS на localhost.conf (Logs/stage3-scenario-final2) и на localhost-latency.conf latency=50 jitter=10 (Logs/stage3-scenario-final-lat).
- Замечание по профилю latency: весь трафик сценария reliable, поэтому LOSS=0 покрытия потерь не даёт (проверяется только задержка), параметр джиттера у LatencySimulation - не миллисекунды, а амплитуда перлин-джиттера.

## 2026-11-12: trap-system, этап 4 (связи, серверная валидация)

- Net: TrapSetupGate (фаза предподготовки D14 + окно частоты по connectionId, 6 EditMode-тестов), TrapsRoot (гейт, ServerSetSetupPhase, ServerAllowCommand, ServerPlayerWithin по player conn.identity, ServerUnlinkSource, подписка на NetworkServer.OnDisconnectedEvent через фасад), TrapPlacer (CmdPlaceTrap с валидацией фазы/частоты/дистанции, спавн из префаба), MirrorFacade (+ServerDisconnected, ServerSpawned, ServerDestroy, TryGet*Spawned).
- NetworkTrap partial: команды вынесены в NetworkTrap.Commands.cs. Порядок валидации CmdLink: null-guard -> гейт (фаза+rate, ест спам любых команд) -> self-link -> resolve источника -> дистанция до ловушки и источника -> Connect. CmdUnlink: гейт -> существование связи -> дистанция -> ServerUnlink. OnStopServer: Disable() ядра, отцепление входящих связей, ServerUnlinkSource для исходящих, отписка от шины.
- Сцена: TrapsRoot поля (setupPhase, maxCommandsPerSecond, maxCommandDistance), TrapPlacer + NetworkIdentity на Traps GO, NetworkManager.spawnPrefabs += ScenarioTrap/ScenarioActivator.
- Ловушка Mirror: сценовые NetworkIdentity на клиенте деактивируются до своего SpawnMessage (NetworkClient.DestroyObject -> SetActive(false), ApplySpawnPayload -> SetActive(true)), Awake сценового объекта срабатывает отложенно и порядок с другими спавнами не гарантирован. Регистрация спавнимых префабов из Awake сценового NI недетерминирована: только NetworkManager.spawnPrefabs (регистрация в RegisterClientMessages до Connect).
- Ловушка сценария: SyncList add+remove одного элемента может сбатчиться в одну посылку, транзиентное «2 связи» клиент не видит. Условие строить на факте деспавна объекта (TryGetClientSpawned), а не на промежуточном состоянии списка.
- Ревью (process-verify:reviewer), итерация 1: gate failed. M-1: при деспавне ловушки её входящие связи не отцеплялись, источники держали делегат на мёртвый Trap (фантомные события, утечка) -> DisconnectSources() в OnStopServer. M-2: отказ по дистанции никогда не доходил, все пробы падали в phase-off окно -> третий активатор на x=3*MaxCommandDistance, шаг StepDistanceProbe при включённой фазе (far place, far link, self-link) + assert. Low: Remove гейта подключён к OnDisconnectedEvent; невалидные команды переставлены за гейт (rate ест весь поток); CmdPlaceTrap проверяет prefab; clamp maxCommandsPerSecond; SetupPhaseEnabled удалён; MaxCommandDistance публичный геттер вместо хардкода в пробах.
- Итерация 2: gate failed, N-1 Major: Disconnect вызывает EvaluateLinks, правило All на деспавнящейся ловушке могло фантомно сработать и распространить сигнал в живой граф -> _trap.Disable() перед отцеплением (TryTrigger заблокирован State != Armed, signal-off уходит вниз по цепи).
- Итерация 3: gate passed, Blocker/Major нет. Побочное поведение по дизайну: деспавнящийся источник снимается у живых ловушек в IsOn=false, правило All живого приёмника может сработать (семантика ручного CmdUnlink).
- Принято без действий: rate-limit не покрыт end-to-end (клиент шлёт ~4/с при лимите 8/с, гейт покрыт юнит-тестами); статическая подписка OnDisconnectedEvent безвредна; Mirror.NetworkClient напрямую в драйвере (Scenario и так ссылается на Mirror); константные тайминги шагов драйвера (структура приёмки); WindowSeconds/MaxTrackedConnections как структурные; GetComponent в Update драйвера (принято этапом 3).
- Проверки: recompile чисто; EditMode -> 51/51 Passed (Logs/stage4-editmode-tests3.ndjson); билд -> Succeeded, 0 errors (Builds/stage4); автосценарий -> TRAP SCENARIO RUN PASS на localhost.conf (Logs/stage4-scenario-localhost6) и localhost-latency.conf (Logs/stage4-scenario-latency4). Все причины отказов в host.log: phase or rate, distance (place+link), self loop.
- Скрипт сценария: порядок аргументов run-trap-scenario.sh <conf> <logdir> [app].

## 2026-11-13: trap-system, проверка lib-mirror 0.2.0 и Mirror 96.11.4 (между этапами 4 и 5)

- Разовый анализ по docs/trap-system/06-mirror-docs-check.md, код не тронут.
- Rules lib-mirror 0.2.0 (conventions/deprecated-api/security) целятся в Mirror v96.11.4. Все версионные пометки в правилах и скиллах <= 96.9.x: новых требований, недоступных на установленной 96.11.3, нет.
- Проверка Net и Scenario (Packages/com.template.traps): deprecated API из mirror-deprecated-api.md не найдено (grep по всей таблице). Конвенции соблюдены: Cmd/Rpc-префиксы, requiresAuthority=false с sender-параметром и серверной валидацией, SyncVar пишет только сервер, SyncList<uint> readonly, netId+spawned вместо GameObject-ссылок. Безопасность: команды за гейтом TrapSetupGate (фаза+rate по connectionId), дистанция по sender.identity, валидация на сервере. Замечаний нет; прямые NetworkClient.isConnected/ready и StartHost/StartClient в TrapScenarioDriver приняты ревью этапов 3-4 (драйвер приёмки, не фиче-код).
- Changelog 96.11.3 -> 96.11.4 подтверждён на GitHub (v96.11.4 от 07.11.2026): #4131 не сериализовать NetworkIdentity._connectionToClient при domain reload (наш спам из AGENTS.md, только editor-шум), #4125 возврат writer'ов unbatcher'а в пул при disconnect и client reinitialize (утечка pooled-объектов, не корректность). На код Net/Scenario не влияет, автосценарий переподключений не прогоняет.
- Версионные источники: Assets/Mirror/version.txt = 96.11.3 (установлено). AGENTS.md:49-50 запись про #4131 устареет после обновления. 03-implementation-prompt.md:19-21 строка Mirror станет 96.11.4 с 14.11.2026 по собственной инструкции. 02-implementation-plan.md целится в 96.11.4, без правок.
- Диффы: .devin/config.json (выпал plugins/process-story, reorder ключей) и packages-lock.json (новый hash git-зависимости com.ac0nite.devin-harness) согласованы с обновлением harness: коммитить. ProjectSettings.asset: preloadedAssets очищен, но Input System инжектит project-wide actions в preloadedAssets на билде из EditorBuildSettings-ключа com.unity.input.settings.actions (запись на месте, проверено в исходниках пакета 1.20.1): ручная запись была избыточной, коммитить.
- Вердикт: правок кода не требуется. Mirror не обновлять до 14.11.2026 (7-дневный порог), дальше по плану: обновление до 96.11.4 перед этапом 7 вместе с правкой AGENTS.md и 03-implementation-prompt.md. Этапы 5-6 не сетевые, порог достигается до них.

## 2026-11-13: trap-system, обновление Mirror до 96.11.4 (между этапами 4 и 5)

- Разовая работа по docs/trap-system/06-mirror-update.md. Пользователь подтвердил обновление до порога 14.11.2026.
- Проверка Net/Scenario по rules lib-mirror 0.2.0: deprecated API из mirror-deprecated-api.md не найдено (grep по всей таблице), конвенции и требования безопасности соблюдены. Нарушений нет, правок кода нет.
- Mirror 96.11.3 -> 96.11.4: Mirror-96.11.4.unitypackage с GitHub-релиза v96.11.4, размер сверен с API (14260455 байт), sha256 4427a467304a61396be219a4f05977fcbf31014ee33989e850c5979a31c7c31d, tar-архив читается. Assets/Mirror удалён через AssetDatabase.DeleteAsset, импорт AssetDatabase.ImportPackage(interactive=false). version.txt = 96.11.4.
- Спам #4131 ушёл: 0 вхождений `get_time is not allowed` в Editor.log и Editor-prev.log при domain reload и загрузке префабов с NetworkIdentity (сценарные префабы загружены через LoadAssetAtPath). В диффе виден фикс: [NonSerialized] _connectionToClient в NetworkIdentity.
- Changelog 96.11.4 против кода этапов 3-4: #4131 editor-шум, #4125 unbatcher.Clear() при disconnect и client reinitialize (утечка pooled writer'ов, не корректность). Оба фикса внутренние, поведенческих правок в Net/Scenario не требуют.
- Документы: AGENTS.md (версия 96.11.4, запись про спам #4131 убрана), 03-implementation-prompt.md (строка Mirror: 96.11.4, пороговая дата убрана). 02-implementation-plan.md уже целился в 96.11.4, без правок.
- Диффы: .devin/config.json + packages-lock.json закоммичены (harness 0.2.0). Очищенный preloadedAssets в ProjectSettings.asset оказался шумом сериализации: билд вернул запись, файл совпал с HEAD, коммитить нечего.
- Проверки: recompile чисто; EditMode 51/51 Passed (Logs/mirror-update-editmode-tests.ndjson); билд Builds/mirror-update -> Succeeded, 0 errors, 1 warning (пустой Content asmdef, как на этапе 4); автосценарий TRAP SCENARIO RUN PASS на localhost.conf (Logs/mirror-update-scenario-localhost) и localhost-latency.conf latency=50 jitter=10 (Logs/mirror-update-scenario-latency).
- Замечание: .mat-файлы Mirror Examples после переимпорта вернулись к upstream-сериализации (serializedVersion 6), на этапе 0 в коммит попали пересериализованные Unity v8. Семантики нет, при следующем сохранении могут снова пересериализоваться.

## 2026-11-14: trap-system, этап 5 (контент и SO-профили)

- Настраиваемые параметры NetworkTrap переехали в SO (F4 ревью этапа 3): TrapProfile (длительности, keepOwnSensor, правило/лимит связей, held-политика, урон, эффект) и SensorProfile (слои, minSpeed, minMass). Из NetworkTrap удалены поля _triggerDuration/_cooldownDuration/_keepOwnSensor/_linkRule/_maxLinks/_heldSignalPolicy, добавлены _profile и _initialSources (пресет-связи для демо-сцены, серверный ServerLink с дедлайном 5 с).
- Net: SensorVolume (проброс физики в ITriggerCondition: occupants, скорость по дельте позиции - покрывает kinematic NetworkTransform и CharacterController без rigidbody, N4), TrapTarget (IDamageable + IEffectReceiver, SyncVar здоровья, SyncList эффектов), NetworkActivator принимает SensorProfile и стимулирует ядро на Entered.
- Content (ссылка asmdef на Net, Mirror по-прежнему не виден): модули ZoneTargets (область), NearestTarget (ближайшая цель), FlatDamage, EffectSpec. Профиль в модулях урон/эффект задаётся той же TrapProfile (двойная ссылка - осознанный компромисс границы Content↛NetworkTrap).
- Набор Q7 из шести типов (AC-10): SpikeFloorTrap (зона+урон), SawnOffTrap (датчик движения+ближайшая цель), GasFlaskTrap (зона+эффект gas); активаторы MotionSensor, PressurePlate, WeightPlate. Префабы, материалы, 9 SO-конфигов, сцена Assets/Scenes/TrapsDemo.unity с целями и предметом на весовой плите.
- Проверки в живом Editor (Play Mode): связь сцены links=1 у всех ловушек; движение куба -> MotionSensor -> SawnOffTrap триггер (Rpc vis пришёл); CharacterController без Rigidbody нажал PressurePlate -> SpikeFloorTrap -> SpikeTarget hp 100->75->50; вывод и возврат цели в газ -> GasFlaskTrap триггер, GasTarget fx=1/gas; WeightPlate включён лежащим предметом.
- Наблюдение: стартовые триггеры в момент спавна могут уйти Rpc до готовности локального клиента хоста (vis=0 при старте) - ограничение окна готовности Mirror, повторные срабатывания доходят.
- Ревью (process-verify:reviewer), итерация 1: gate failed. H-1: SensorVolume терял объекты, пересекающие зону до старта сервера (ручной StartHost в демо) - добавлен засев occupants через OverlapBox/OverlapSphere на первом серверном кадре, проверено повторением сценария ревьюера (host запущен после входа в Play: WeightPlate on, урон и газ сработали). Low: скорость считалась со смешанным deltaTime из Update и физических колбэков -> Refresh только в Update, enter/exit только меняют список; LinkInitialSources ретраил вечно -> дедлайн 5 с + одно предупреждение; EffectSpec валидировал duration/interval в конструкторе (exception в Awake) -> LogError до создания модуля.
- Info без действий: семантика фронта занятости (стоящий occupant не ретриггерирует зону урона); вес считается по одному rigidbody, а не суммарно; размещение SO-типов в Net вынуждено направлением зависимости; _assetId:0 в ScenarioTrap.prefab - сериализационный churn, Mirror перезаписывает при обработке.
- Проверки: recompile чисто; EditMode 51/51 Passed (Logs/stage5-tests2.txt, ndjson); билд Builds/trap-scenario -> Succeeded, 0 errors; автосценарий TRAP SCENARIO RUN PASS на localhost.conf (Logs/trap-scenario-localhost2) и localhost-latency.conf (Logs/trap-scenario-latency2) после правок ревью.
- Запреты: deprecated Mirror API не найдено (grep по таблице rules), Mirror-статики только в MirrorFacade, корутин/Task/ThrowIfNull/legacy Input нет, новых интерфейсов нет (11 как было).

## 2026-11-14: trap-system, гибкий весовой датчик (дополнение к этапу 5)

- По запросу пользователя реализовано гибкое решение веса. SensorProfile: _weightMode (AnySingle/SumOccupants) поверх _minMass. SensorVolume: проверка веса перенесена из Admits в Refresh, occupant кэширует Weight при входе (WeightSource из parent-цепочки, fallback на attachedRigidbody.mass, иначе 0). WeightMode=AnySingle сохраняет старую семантику; SumOccupants суммирует вес квалифицированных жильцов.
- Новые типы Net: WeightMode (enum), WeightSource (MonoBehaviour: _weight + флаг _useRigidbodyMass для чтения массы тела).
- WeightPlate.asset переведён на SumOccupants (порог 5): два предмета по 3 кг давят плиту, один нет. CC без маркера весит 0, CC с WeightSource(75) нажимает.
- Проверки: recompile чисто; EditMode 51/51 Passed (Logs/stage5-weight-tests.txt); живая проверка Play Mode на TrapsDemo (ручной StartHost): тяжёлый предмет on, пустая плита off, 3+3 кг on, один 3 кг off, голый CC off, CC+WeightSource on. Автосценарий не гонялся: сценарные префабы SensorVolume не используют, сетевых членов в новом коде нет.
- Аудит guard'ов (process-verify:guard-reachability) по диффу этапа 5: мёртвых нет, remove не требуется. Degrade 1 место: SeedOccupants молча пропускал засев на коллайдере не Box/Sphere и при отсутствующем коллайдере, тихая регрессия фикса H-1 (occupants до старта сервера терялись без диагностики); добавлено одно предупреждение за флагом _seeded. Остальное keep: startup-валидация конфига (LogError в Awake/OnStartServer), fallback-дефолты неназначенных профилей, серверные проверки авторитета и неинициализированного состояния через публичное API, fake-null уничтоженных коллайдеров, доменные фильтры и дедуп. Проверки: recompile чисто, EditMode 51/51 Passed.

## 2026-11-14: trap-system, этап 6 (инструменты)

- Editor-слой (Template.Traps.Editor, +refs Mirror и Mirror.Editor): TrapConfigValidator (plain C# статик, Collect(GameObject, List<TrapIssue>) читает приватные SerializeField через SerializedObject), TrapIssue (struct с MessageType), TrapStateReport (строка состояния компонента + HasState), TrapInspectorSections (общий отрисовщик секций), 10 инспекторов компонентов (CustomEditor не разрешает несколько атрибутов на класс в 6000.3, поэтому по классу на тип; сетевые наследуют Mirror.NetworkBehaviourInspector - Sync Settings и SyncObject-коллекции сохранены), SensorVolumeGizmos ([DrawGizmo] зоны), TrapDebugMenu (CONTEXT Log Trap State).
- Валидация ловит: _root на сценовых объектах (NetworkTrap/NetworkActivator/TrapTarget/TrapPlacer, префаб-ассеты и Prefab Mode пропускаются - _root приходит через ServerInit), TrapProfile у NetworkTrap (Warning - runtime берёт дефолты), mismatch TrapProfile модуля и ловушки (только при заданном профиле ловушки), модуль без профиля, SensorVolume без trigger Box/Sphere, селекторы без SensorVolume, SensorProfile не задан (Warning), _trapPrefab пустой или без NetworkTrap, невалидный эффект в EffectSpec (id, длительность, интервал) - дублирует runtime LogError.
- Runtime-правки минимальны: SensorVolume.OccupantCount (для отладочного вывода), тултипы о кэше веса occupant при входе (WeightSource._weight, SensorProfile._minMass/_weightMode).
- Проверки: recompile чисто; EditMode 63/63 Passed (Logs/stage6-editmode-tests.ndjson); билд Builds/trap-scenario Succeeded 0 errors; автосценарий TRAP SCENARIO RUN PASS на localhost.conf (Logs/stage6-scenario-localhost) и localhost-latency.conf (Logs/stage6-scenario-latency); живая проверка в Editor - валидатор на TrapsDemo 0 замечаний, HelpBox на битом объекте (Logs/stage6-inspector-helpbox.png), гизмо зон (Logs/stage6-gizmo-wide.png), SpikeFloorTrap в Prefab Mode 0 замечаний.
- Ревью (process-verify:reviewer), итерация 1: gate failed. Major M-1: _root-проверка ложно горела в Prefab Mode (IsPersistent не покрывает preview-сцену) - заменено на PrefabStageUtility.GetPrefabStage, тест через реальный OpenPrefab. Low: mismatch только при заданном профиле ловушки; TrapPlacer проверяет NetworkTrap на префабе; Gizmos.matrix восстанавливается; дыры в тестах закрыты (модуль без профиля, trigger-сфера, prefab-stage, гард null); стиль _camelCase у static-полей; TrapStateReport.Build разбит. Info: блок State только для компонентов с состоянием (HasState). Итерация 2: gate passed, новых проблем нет.
- Принято без действий: Warning (не Error) за неназначенный TrapProfile у NetworkTrap - runtime осознанно берёт дефолты; [CanEditMultipleObjects] не добавлен - секции per-object при мультивыделении вводили бы в заблуждение; ссылка Mirror в Tests asmdef обязательна (CS0012 на NetworkBehaviour в сигнатурах Net-типов); крайний случай порядка коллайдеров; SerializedObject по строковым именам - санкционированная замена рефлексии.
- Запреты: новых интерфейсов нет (11 как было), deprecated Mirror API не найдено, Mirror-статики только в MirrorFacade, корутин/Task нет. Файл SensorVolume.cs = 222 строки (был 220 до этапа, рос на весовой логике этапа 5: Occupant-записи, засев, фильтры - разделение на файлы не приносит смысла, причина зафиксирована).
- Pending закрыт этапом: несовпадение TrapProfile модуля и ловушки теперь ловится валидацией; кэш веса occupant задокументирован тултипами.

## 2026-11-14: trap-system, этап 7 (сетевые AC, автосценарий)

- Автосценарий покрывает AC-05/AC-07/AC-08 и rate-limit end-to-end. Спавн хоста (t=1): зонд-объекты (ScenarioTrap, 3x ScenarioActivator) и контентные объекты: MotionSensor (0,0,8), связанная ловушка SpikeFloorTrap (0,0,-4, зона пустая), SpikeFloorTrap+TrapTarget (-7,0,3), GasFlaskTrap+TrapTarget (-7,0,-4). Ловушки с целями самосрабатывают при спавне (keepOwnSensor=1, minSpeed=0) - канал AC-05.
- AC-08: ручной сигнал выключен (SIGNAL_AT=-1 в обоих conf, SignalWhenDue игнорирует signalAt<=0, рычаг отладки сохранён). Клиент в шаге StepWalkIn ведёт своего игрока через границу зоны датчика и по орбите r=3 (скорость по дельте позиций ~2.7 > minSpeed 0.5). Причинность доказана: зона связанной ловушки пуста, иных стимулов нет, чек "walk in: motion on" предшествует "ac08 triggered visual=1".
- AC-05: урон и эффект только на сервере, клиенты читают TrapTarget.Health<100 и "gas" в ActiveEffects (защёлкнутые латчи - газ живёт 5с, окно наблюдения ~t1-t6).
- AC-07: late-клиент ждёт три условия: связь ловушки на ЖИВОЙ NetworkActivator через TryGetClientSpawned (деспавнутый источник не засчитывается), IsOn любого активатора (сигнал держит keeper), урон на любой цели.
- Keeper: после срабатывания связанной ловушки хост гоняет своего игрока по орбите в зоне датчика, чтобы IsOn жил до прихода late (игрок клиента уходит вместе с процессом, occupancy чисто серверная).
- Rate-limit e2e: StepRateBurst шлёт 25 CmdUnlink подряд (~20 отказов "rejected command: unlink rate limit" в host.log, лимит 8/с), пауза 1.5с, валидный CmdLink восстанавливает связь. Скрипт требует >=5 rate-отказов, иначе FAIL. Причины отказов разделены: ServerAllowCommand отдаёт out reason ("phase off"/"rate limit"/"no sender"), RejectLink/Reject пишут её в лог.
- Префабы: ScenarioPlayer +CharacterController +NetworkTransformReliable (syncDirection=ClientToServer - единственный клиентский авторитетный канал, движение для входа в зону); новый ScenarioTarget (NetworkIdentity+kinematic Rigidbody+BoxCollider+TrapTarget). Сцена: spawnPrefabs += 4, поля драйвера, _signalAt=-1, _duration=30, _timeout=22.
- Conf: SIGNAL_AT=-1 (комментарий о выключенном ручном стимуле), HOST_DURATION=30, CLIENT_TIMEOUT=22, LATE_TIMEOUT=15. Задержка/потери/таймауты только в conf, не в коде.
- Ловушка: MotionSensor minSpeed=0.5 - телепорт в зону не квалифицирует occupant, нужно непрерывное движение (орбита). IsOn мерцает между NT-снапшотами, но стабилен по наблюдению в обоих прогонах.
- Ловушка: на хосте "ac08 linked trap fired" может писаться до "ac08 motion signal on" - SyncVar _isOn лагает на кадр относительно _core.IsOn, ловушка реагирует на ядро напрямую. Ложного fired нет: писателей сигнала только Entered/Emptied.
- Ревью (process-verify:reviewer), итерация 1: gate failed. Major M-1: place-чек TrapCount()>=2 стал вакуумным (4 ловушки со спавна) - baseline-счётчик на входе в шаг, успех только при росте. Low: RateBurstCount 17->25 + порог скрипта >=5; _duration/_timeout в сцене под conf; _keeperInside->_keeperOrbit; латч "ac08 motion signal on" на хосте. Итерация 2: gate passed, новых проблем нет.
- Принято без действий: стартовые Rpc до готовности клиента хоста - документированное ограничение (self-fire vis=0 на старте, повторные доходят; событие в состояние SyncVar не переводили, payload Rpc не расширялся - новых визуальных событий нет); late не проверяет газ (5с истекает до входа) и транзиентный SyncedState - постоянных свидетельств достаточно; IsOn-мерцание от ступенек NT-синка - наблюдаемо стабильно; RateRecoverWait от входа в шаг - ретраи покрывают; GetComponent в Update драйвера - принято этапом 3 (драйвер приёмки).
- Запреты: интерфейсов 11 (список закрыт, новых нет), deprecated Mirror API не найдено, Mirror-статики в Net только в MirrorFacade (Scenario-драйвер напрямую - принятое исключение приёмки), корутин/Task нет, новых asmdef-ссылок нет. Файлы >200 строк: SensorVolume.cs 222 (зафиксировано ранее), тесты 265/246 (как было).
- Проверки: recompile чисто; EditMode 63/63 Passed (Logs/stage7-editmode-tests.ndjson); билд Builds/trap-scenario Succeeded 0 errors; автосценарий TRAP SCENARIO RUN PASS на localhost.conf и localhost-latency.conf latency=50 jitter=10 (Logs/stage7-scenario-*, checks=13, rate rejects=20 на обоих).
- Pending закрыт этапом: late-клиент проверяет состояние (link+IsOn+урон); rate-limit покрыт e2e; Rpc-гонка и payload - зафиксированные решения без кода.
- Визуал вручную через Multiplayer Play Mode не выполнен - ручной пункт на заказчике (в отчёте этапа отмечено).

## 2026-11-15: trap-system, этап 8 (документация, AC-09, AC-10)

- README пакета Packages/com.template.traps/README.md: установка (Mirror 96.11.x ставится отдельно, пакет без объявленных зависимостей), сцена (NetworkManager + обязательный playerPrefab, TrapsRoot, TrapPlacer, spawnPrefabs, Root на сценовых объектах), рецепты нового типа ловушки и активатора из готовых модулей и с новой логикой, цели и вес, связи и команды, шина событий и VisualTriggered, ограничения (стартовый Rpc, payload = triggerId, топология хост, вне объёма). Допущение Q1 «отдельный UPM-пакет» сохранено. UniTask зависимостью поставки не является (ни один asmdef на него не ссылается).
- Тест расширения AC-09 в Assets/TrapsExtension/ (пространство проекта, пакет не тронут): PoisonDartTrap (SensorVolume + NearestTarget + EffectSpec, комбинация модулей вне набора Q7) и HeavyMotionSensor (minSpeed + minMass одновременно, AnySingle). Созданы по README: 2 префаба + 3 SO-ассета, 0 новых .cs, 0 изменённых файлов в Runtime/Core и Runtime/Net. Валидатор: 0 замечаний на обоих (Logs/stage8-validate.txt).
- AC-10 итоговая сверка: AC-01..AC-04, AC-06 по EditMode-тестам (63/63), AC-05/AC-07/AC-08 по автосценарию этапа 7 (localhost и latency=50/jitter=10, checks=13, rate rejects=20), AC-09 тестом расширения, AC-10 шесть типов Q7 с инстансами в TrapsDemo.
- Создание ассетов через unity command script eval против живого Editor: приватные SerializeField через SerializedObject, CreatePrimitive + isTrigger, SaveAsPrefabAsset. Debug.Log из eval наружу не доходит, результат писать в файл.
- Проверки: recompile чисто; EditMode 63/63 Passed (Logs/stage8-editmode-tests.ndjson); билд и автосценарий не прогонялись, runtime-код не менялся.
- Ревью (process-verify:reviewer): gate passed с первой итерации. Исправлены 3 Info: дистанция place это «от игрока до точки», телепорт «в зону снаружи», в рецепт активатора добавлен шаг Root/spawnPrefabs.
- Pending: визуал вручную через MPPM на заказчике; Q1 не отвечена; Rpc-гонка и payload задокументированы.

## 2026-11-16: trap-system, mutation check EditMode-набора

- Протокол process-verify/mutation-check. Worktree detached на a379fd1 в /tmp/template-mut-a379fd1 (не удалён, логи и диффы на месте). Прогоны batch: `unity test /tmp/template-mut-a379fd1 --mode EditMode --output Logs/mut-<id>.xml`, отчёты NUnit XML.
- Baseline до: 70/70 Passed (Logs/mut-baseline-1.xml). Baseline после на немутированной копии: 70/70 Passed (Logs/mut-baseline-2.xml). Рабочая копия пользователя не задета.
- Одна мутация на прогон, после каждой git checkout файла. Засчитаны только поведенческие падения тестов.

| # | Файл: что изменено | Ожидаемое падение (тесты, AC) | Факт |
|---|---|---|---|
| M1 | Core/Trap.cs: убран guard `State != Armed` в TryTrigger | повторный триггер в Cooldown/Disabled, AC-01/AC-04 | поймана: SensorStimulusDuringCooldownIsIgnored, DisabledTrapIgnoresSensorAndStaysQuiet, ClosedChainDoesNotLoop |
| M2 | Core/Trap.Links.cs: убран лимит `_links.Count >= rule.MaxLinks` в Connect | вторая связь у SingleLinkRule, AC-03 | поймана: SingleLinkRuleRejectsSecondLink |
| M3 | Core/Trap.Links.cs: убрана `source.SignalChanged -= OnSignal` в Disconnect | утечка подписки, AC-02/AC-03 | ВЫЖИЛА, пробел G1 |
| M4 | Core/Trap.cs: убран `SetSignal(false)` при Triggered->Cooldown | сигнал не гаснет в Cooldown, AC-01/AC-04 | поймана: SensorTriggerDamagesTargetAndCyclesStates |
| M5 | Core/Trap.cs: убран guard `_sources.Count > 0 && !KeepOwnSensor` в OnSensorActivated | сенсор в signal-only режиме, AC-02 | поймана: LinkedTrapInSignalOnlyModeIgnoresOwnSensor |
| M6 | Core/EffectReceiver.cs: убрано `NextTick <= Remaining` из while тиков | тик после истечения эффекта | поймана: LargeDeltaFiresOnlyTicksDueBeforeExpiry |
| M7 | Net/TrapSetupGate.cs: убрана проверка PhaseEnabled в TryConsume | команды вне фазы постановки | поймана: PhaseDisabledRejectsCommands |
| M8 | Core/TrapEventBus.cs: Unsubscribe в no-op | обработчик после отписки, AC-06 | поймана: UnsubscribedHandlerStopsReceiving |
| M9 | Core/Trap.Links.cs: убран дедуп `LastTick == _tick` в OnSignal | двойная обработка сигнала в тик, AC-03 | ВЫЖИЛА, пробел G2 |
| M10 | Net/TrapTarget.cs: убран `Mathf.Max(0f, ...)` в ApplyDamage | отрицательное здоровье, AC-05 | ВЫЖИЛА, граница G3 |

- Выжившие мутации и пробелы:
  - G1 (M3): отписка в Disconnect поведенчески невидима через публичный API: OnSignal рано выходит по `_sources.TryGetValue`, тест DisconnectStopsSignalsAndDropsSourceState проверяет только состояние ловушки. Утечка делегата и двойная подписка при повторном Connect не ловятся. Пробел: нет проверки, что источник перестал держать обработчик или что повторный Connect не накапливает вызовы.
  - G2 (M9): дедуп по `_tick` откладывает повторную оценку на следующий Tick. SameTickSignalBurstIsProcessedOncePerReceiver проходит и без него: после первого сигнала ловушка уже Triggered и повторный TryTrigger режет guard состояния, а не дедуп. Пробел: нет сценария «второй источник доводит правило до срабатывания в том же тике» и нет проверки границы тика.
  - G3 (M10): ApplyDamage за guard `isServer`, в EditMode недостижим (NetworkBehaviour без сети). Clamp до 0 покрывается только автосценарием этапа 7. Это зафиксированная граница EditMode-набора, не провал тестов.
- Итог: 7 из 10 мутаций убиты, 3 выжили. Убитые подтверждают, что набор ловит регрессии в state-машине, связях, эффектах, gate и шине. Выжившие зафиксированы выше, молча не закрыты.

### Закрытие пробелов G1 и G2 (2026-11-16)

- Новый дабл Tests/Editor/TestSignalSource.cs: ISignalSource с явными add/remove и счётчиком SubscriberCount. Позволяет проверять факт отписки без рефлексии.
- Тест TrapLinkTests.DisconnectUnsubscribesFromSource: после Disconnect подписчиков 0, после повторного Connect ровно 1 (ловит и утечку, и накопление обработчиков), связь после reconnect работает. На мутации M3 падает (Logs/mut-m3-recheck.xml).
- Тест TrapChainTests.SameTickSignalFlipDefersRetriggerToNextTick: после цикла Armed сигнал off->on в одном тике не даёт повторного срабатывания до следующего Tick (отложенная оценка через _linksDirty). На мутации M9 падает (Logs/mut-m9-recheck.xml).
- Проверки: обе мутации теперь убиваются в worktree; живой Editor на рабочей копии: recompile чисто, EditMode 72/72 Passed (Logs/mutation-newtests.ndjson).
- G3 (TrapTarget.ApplyDamage за isServer) остаётся зафиксированной границей EditMode-набора: покрытие только автосценарием.
