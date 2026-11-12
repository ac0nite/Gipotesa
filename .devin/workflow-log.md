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
