# Промт: обновление lib-mirror и Mirror

Промт на разовую работу после обновления плагина lib-mirror (0.2.0, документация
целится в Mirror v96.11.4) и конфигов devin. Не этап плана, слот между этапами
4 и 5. Запускать в сессии в корне проекта `/Users/andrey.sachuk/template`.

## Как запустить

«Работай по docs/trap-system/06-mirror-update.md (блок промта). Этап 4 закрыт,
этап 5 не начинать. Обновление Mirror до 96.11.4 подтверждаю.»

Запуск раньше 14.11.2026: строку подтверждения убрать, решение по версии
дать в отчёте и остановиться перед шагом обновления.

```
Задача: привести проект к обновлённой документации lib-mirror 0.2.0 и обновить
Mirror с 96.11.3 до 96.11.4. Разовая работа между этапами 4 и 5, не этап плана.
Контекст: план docs/trap-system/02-implementation-plan.md, итоги этапов в
.devin/workflow-log.md, правила в AGENTS.md.

Исходные факты (проверить, а не принять на веру):
- В проекте Mirror 96.11.3 (.unitypackage в Assets/Mirror, коммит 5455a7b).
- Последний GitHub-релиз Mirror: v96.11.4 от 07.11.2026, фиксы #4125 и #4131.
- lib-mirror 0.2.0. Файлы правил: rules/mirror-conventions.md,
  rules/mirror-deprecated-api.md, rules/mirror-security.md в кэше плагинов
  ~/.local/share/devin/cli/plugins/cache/github.com_ac0nite_devin-gamedev-harness_plugins_lib-mirror-42e48c2d/0.2.0/.
- Незакоммиченные правки: .devin/config.json (из requiredPlugins выпал
  process-story), Packages/packages-lock.json (хеш git-зависимости),
  ProjectSettings/ProjectSettings.asset (preloadedAssets очищен).

Шаги:
1. Прочитать rules/mirror-*.md и заголовки версий в SKILL.md плагина lib-mirror
   0.2.0. Проверить код Net и Scenario (Packages/com.template.traps) на
   соответствие: поиск по deprecated API из mirror-deprecated-api.md,
   конвенции из mirror-conventions.md, требования mirror-security.md
   (requiresAuthority, серверная валидация команд, недоверие к данным клиента).
   Найденные нарушения исправить, каждое с записью в отчёт (файл:строка,
   было, стало, на какое правило опирается).
2. Обновить Mirror 96.11.3 -> 96.11.4: скачать Mirror-96.11.4.unitypackage с
   GitHub-релиза, сверить sha256, удалить Assets/Mirror, импортировать через
   AssetDatabase.ImportPackage как на этапе 0. recompile чисто. Проверить, что
   спам #4131 в консоли ушёл (загрузка префабов с NetworkIdentity после
   domain reload).
3. Сверить changelog 96.11.3 -> 96.11.4 с кодом этапов 3-4: #4131 (domain
   reload, _connectionToClient) и #4125 (возврат writer'ов unbatcher'а при
   disconnect) относительно деспавна, отключения клиента и автосценария.
   Поведенческие правки только если changelog требует.
4. Обновить документы: AGENTS.md (версия Mirror, убрать или переформулировать
   запись про спам #4131), 02-implementation-plan.md (целевая версия),
   03-implementation-prompt.md (строка Mirror в промте, пороговая дата).
5. Разобрать незакоммиченные диффы: осмысленные закоммитить отдельным
   коммитом (обновление списка плагинов в .devin/config.json), случайные
   (preloadedAssets, хеш packages-lock если это шум запуска) откатить.
6. Проверки: unity recompile чисто; EditMode `unity command test run --mode
   editor --filter Template.Traps.Tests --filter-type Assembly --format json`
   база 51/51; билд `unity command build run --target StandaloneOSX` ->
   Succeeded, 0 errors; автосценарий tools/trap-scenario/run-trap-scenario.sh
   -> TRAP SCENARIO RUN PASS на localhost.conf и localhost-latency.conf.
   Логи в Logs/.
7. Записать итог в .devin/workflow-log.md датированным блоком по образцу
   существующих записей. Коммиты без трейлеров, стиль как «Конфигурация: ...»
   и «workflow-log: ...», без префикса этапа (работа вне этапов).

Рамки:
- Правки кода только под требования обновлённых правил lib-mirror и
  changelog 96.11.4. Рефакторинг и «заодно улучшу» запрещены.
- Если правило требует изменения архитектуры или расширяет объём, не делать
  молча: записать в отчёт отдельным пунктом и остановиться по нему.
- Этап 5 не начинать.

Отчёт остановки:
- Список нарушений правил и что исправлено (файл:строка).
- Результат обновления Mirror: версия в Assets, спам #4131, поведенческие
  правки.
- Статус проверок из шага 6 с путями логов.
- Список правок документов и судьба незакоммиченных диффов.
- Пункты «не сделано, выходит за рамки» если есть.
```
