# Gipotesa

Русский | [English](README.en.md)

Unity-проект с **универсальной серверно-авторитарной системой ловушек
и активаторов для Mirror**, реализованной как встроенный UPM-пакет:
[`Packages/com.template.traps`](Packages/com.template.traps).

Задача поставлена по ТЗ заказчика: ловушки работают самостоятельно или
подключаются к одному/нескольким активаторам, реагируют на сигналы,
несут собственную логику урона и эффектов и взаимодействуют с игровыми
объектами через унифицированную систему событий, без изменения базовой
архитектуры при добавлении новых типов. Референсы заказчика: Rust,
Fallout 3/4.

## Структура репозитория

- `Packages/com.template.traps`: сама система, разбитая на asmdef-слои
  (Core / Net / Content / Editor / Tests). Архитектура описана в
  [README пакета](Packages/com.template.traps/README.md).
- `Assets/TrapsExtension`: демо-контент, конфиги и префабы.
- `Assets/Scenes`: `TrapsDemo` (песочница) и `HostClient`
  (хост в Editor Play Mode, headless-сборка подключается клиентом).
- `docs/trap-system`: процесс работы над задачей: бриф, вопросы
  заказчику, план реализации, оценка, архитектурные решения.
- `tools/trap-scenario`: инструменты приёмочного сценария.
- `.devin`: конфигурация агентного harness, использованного при
  разработке ([devin-gamedev-harness](https://github.com/ac0nite/devin-gamedev-harness)).

## Стек

Unity 6000.3.28f1 (URP), Mirror 96.11.4, UniTask, NUnit EditMode-тесты.

## Быстрый запуск

1. Открыть проект в Unity 6000.3.x.
2. Убедиться, что Mirror 96.11.x подключён в проекте. В этом репозитории
   Mirror лежит в `Assets/Mirror`.
3. Открыть `Assets/Scenes/TrapsDemo.unity` и нажать Play.
