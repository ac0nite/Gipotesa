# com.template.traps

Сетевая система ловушек и активаторов на Mirror. Сервер считает датчики,
урон и эффекты; клиенты видят состояние (SyncVar, SyncList) и разовые
визуальные события (reliable ClientRpc).

Слои (по asmdef):

- `Template.Traps.Core`: ядро, plain C#, без Mirror. Сигналы, связи,
  правила, машина состояний ловушки, интерфейсы модулей, шина событий.
- `Template.Traps.Net`: NetworkBehaviour-обвязка и SO-профили:
  `NetworkTrap`, `NetworkActivator`, `SensorVolume`, `TrapTarget`,
  `TrapsRoot`, `TrapPlacer`, `TrapProfile`, `SensorProfile`.
- `Template.Traps.Content`: готовые модули (`ZoneTargets`,
  `NearestTarget`, `FlatDamage`, `EffectSpec`), конфиги, префабы,
  материалы.
- `Template.Traps.Editor`: инспекторы, валидация конфигов, гизмо.
- `Template.Traps.Scenario`: приёмочный автосценарий, в бою не нужен.
- `Template.Traps.Tests`: EditMode-тесты ядра.

## Установка

1. Unity 6000.3.x.
2. Поставить Mirror 96.11.x в проект отдельно (.unitypackage в
   `Assets/Mirror`). Пакет не объявляет зависимостей: asmdef ссылается на
   сборку `Mirror` по имени. `com.unity.nuget.newtonsoft-json` Mirror
   ставит сам.
3. Подключить пакет: `Packages/com.template.traps` в проекте или Package
   Manager, Add package from disk.

Форма поставки по вопросу Q1 заказчика не отвечена; пакет собран по
допущению «отдельный UPM-пакет».

## Сцена

1. `NetworkManager` + транспорт (в демо `KcpTransport`). `playerPrefab`
   обязателен вместе с autoCreatePlayer: без объекта игрока поздний
   клиент не получает спавны (Mirror не отсылает снапшот до
   `conn.identity`).
2. `TrapsRoot` на сценовом объекте. Владеет шиной событий, фазой
   предподготовки и валидацией команд. Поля: `Setup Phase`,
   `Max Commands Per Second`, `Max Command Distance`. Фазой управляет
   режим игры заказчика через `ServerSetSetupPhase(bool)`: при
   выключенной фазе команды постановки и связывания отклоняются.
3. `TrapPlacer` + `NetworkIdentity` на сценовом объекте: постановка
   ловушек игроками (`CmdPlaceTrap`, сервер проверяет фазу, частоту и
   дистанцию от игрока до точки постановки). Поле `Trap Prefab` должно
   указывать на префаб с `NetworkTrap`.
4. Все префабы, которые спавнятся в рантайме, занести в
   `NetworkManager.spawnPrefabs`. Регистрация из `Awake` сценового
   объекта недетерминирована и не используется.
5. На сценовых `NetworkTrap`, `NetworkActivator`, `TrapTarget`,
   `TrapPlacer` заполнить поле `Root` ссылкой на `TrapsRoot`
   (валидатор помечает пропуск как Error). Объекты, созданные
   `TrapPlacer`, получают root через `ServerInit` до спавна, поле в
   префабе не заполняется.

## Новый тип ловушки из готовых модулей

Ноль файлов кода: префаб + два SO-конфига.

1. Assets, Create, Template/Traps/Trap Profile. Поля:
   `Trigger Duration`, `Cooldown Duration`, `Keep Own Sensor` (свой
   датчик работает при наличии связей; без флага ловушка со связями ждёт
   только сигнал), `Link Rule` (Any, All, Single) и `Max Links`,
   `Held Signal Policy`, `Damage Amount`, `Effect Id`,
   `Effect Duration`, `Effect Tick Interval`.
2. Assets, Create, Template/Traps/Sensor Profile. Поля: `Layers`,
   `Min Speed`, `Min Mass`, `Weight Mode` (`AnySingle` или
   `SumOccupants`).
3. Префаб: `NetworkIdentity` + `NetworkTrap` (поле `Profile`) +
   триггерный `BoxCollider` или `SphereCollider` + `SensorVolume`
   (поле `Profile` = Sensor Profile) + селектор + модули урона/эффекта.
   - Селектор: `ZoneTargets` (все цели в зоне) или `NearestTarget`
     (ближайшая цель). Требуют `SensorVolume` на том же объекте и берут
     целей только из него.
   - `FlatDamage`: урон из `Trap Profile`, поле `Damage Amount`.
   - `EffectSpec`: эффект из `Trap Profile` (`Effect Id`, длительность,
     интервал тика).
   - В `FlatDamage` и `EffectSpec` указать ту же `Trap Profile`, что и в
     `NetworkTrap`: валидатор ловит расхождение.
   - Ловушка без селектора и модулей срабатывает, но никого не поражает:
     годится как ретранслятор сигнала в цепочке.
4. Пресет-связи для сценовых ловушек: массив `Initial Sources` у
   `NetworkTrap` (ссылки на `NetworkIdentity` активаторов или других
   ловушек; сервер линкует с дедлайном 5 с). Связи в игре создают
   `CmdLink`/`CmdUnlink`.
5. Сценовый тип: расставить и назначить `Root`. Спавнимый тип: занести в
   `spawnPrefabs` и назначить в `TrapPlacer`.
6. Проверка: инспектор компонентов показывает ошибки валидации
   (`Root`, профили, триггерный коллайдер, селектор без `SensorVolume`,
   расхождение профилей). Контекстное меню компонента, Log Trap State,
   выводит состояние в Play Mode.

## Новый тип активатора из готовых модулей

Ноль файлов кода: префаб + один SO-конфиг.

1. `Sensor Profile` с фильтром (слои, скорость, вес, режим суммы весов).
2. Префаб: `NetworkIdentity` + `NetworkActivator` + триггерный
   `BoxCollider` или `SphereCollider` + `SensorVolume` (профиль). Сигнал
   включается при занятой зоне и выключается при её освобождении;
   команда игрока не нужна, срабатывание от физики на сервере.
3. Сценовый объект: расставить и назначить `Root` на `TrapsRoot`.
   Спавнимый объект: занести в `spawnPrefabs`.
4. Свой способ детекта (не зона): компонент на том же объекте вызывает
   `NetworkActivator.ServerSetSignal(bool)` строго на сервере (внутри
   метода проверки `isServer` нет).

## Новая логика модуля

Один новый класс + префаб + конфиг, правки Core и Net не нужны.
`NetworkTrap` подбирает модули с того же объекта через
`GetComponent<I...>()` при старте на сервере.

- `ITriggerCondition` (`Activated`, `Tick(dt)`, `Stimulate()`): свой
  датчик вместо `SensorVolume`.
- `ITargetSelector` (`CollectDamageables`, `CollectEffectReceivers`):
  свой способ выбора целей.
- `IDamageModule.Apply(IDamageable, Trap, ITrapEventBus)`: публикуйте
  `DamageAppliedEvent`.
- `IEffectModule.Apply(IEffectReceiver, Trap, ITrapEventBus)`: свой вид
  эффекта, публикуйте `EffectAppliedEvent`.

Место класса: свой asmdef со ссылкой на `Template.Traps.Core` (плюс
`Template.Traps.Net`, если модуль читает `TrapProfile` или
`SensorVolume`), или `Template.Traps.Content`.

Ядро принимает любые `ILink` и `ILinkRule` (`Trap.Connect` без
ограничений), но точки их выбора сейчас в Net: новая реализация связи
подключается в `NetworkTrap.ConnectSource` (там прямая `DirectLink`),
новый `ILinkRule` добавляется значением `LinkRuleKind` и веткой в
`NetworkTrap.BuildConfig`. Ядро при этом не меняется.

## Цели и вес

- Цель: `IDamageable.ApplyDamage(float)` и/или
  `IEffectReceiver.ApplyEffect(effectId, duration, tickInterval)` на
  объекте цели (может быть выше по иерархии, поиск в
  `GetComponentInParent`). Готовая реализация для проверки и демо:
  `TrapTarget` (SyncVar здоровья, SyncList активных эффектов).
- Occupant зоны: `Rigidbody` (kinematic подходит) или
  `CharacterController`, не триггерный коллайдер, слой в маске
  `Sensor Profile`. `Min Speed` считается по дельте позиции за кадр:
  телепорт в зону снаружи не квалифицирует occupant, нужно
  непрерывное движение.
- Вес: `WeightSource` на объекте или родителе (свой вес или масса тела
  по флагу), fallback на `rigidbody.mass`, без источника вес 0. Вес
  фиксируется при входе в зону и не перечитывается, пока occupant
  внутри.

## Связи, сигналы, состояния

- Связь: логическая запись «источник -> приёмник» за `ILink`
  (реализация `DirectLink`, проводов как объектов нет). На сервере
  разрешается в живые объекты, на клиентах видна как `SyncList` netId
  (`NetworkTrap.LinkSourceIds`) только для отображения.
- Источником может быть активатор или ловушка (цепочки). Правило
  сочетания и лимит: `Link Rule` + `Max Links` в `Trap Profile`
  (Any: хотя бы один, All: все, Single: ровно одна связь).
- Команды `CmdLink`/`CmdUnlink(sourceNetId)` на `NetworkTrap`, без
  владения объектом. Отказы: фаза выключена, лимит частоты на
  соединение, самосвязь, лимит связей, дистанция от игрока до ловушки
  и до источника.
- Состояние на клиенте: `SyncedState` (Armed, Triggered, Cooldown,
  Disabled) и `IsOn` через SyncVar.
- `Held Signal Policy` для удержанного сигнала: `FireOnEnable`
  (сработать при включении под удержанным сигналом),
  `RetriggerWhileHeld` (пересрабатывать после каждого кулдауна, пока
  сигнал держится; замкнутая цепочка в этом режиме крутится по
  кулдауну, осознанная настройка типа).

## События

Шина на сервере: `TrapsRoot.Events` (`ITrapEventBus`). События:
`SignalChangedEvent`, `TrapTriggeredEvent`, `DamageAppliedEvent`,
`EffectAppliedEvent`, `EffectTickedEvent`, `EffectRemovedEvent`.
Подписка безопасна из `Awake` и позже: `Events` создаётся в конструкторе
`TrapsRoot` при десериализации объекта, до любого `Awake`. Отписка в
`OnDisable`/`OnDestroy`. Обработчик не должен бросать исключения
(подписчик ломает вызов срабатывания, контракт fail-fast).

Визуал на клиенте: событие `NetworkTrap.VisualTriggered(triggerId)` и
`LastVisualTriggerId`. Приходит reliable Rpc; в обработчике не читать
SyncVar, Rpc может прийти раньше обновления состояния.

## Обязательные ссылки

Поле `[SerializeField] private` на ссылку помечается `[RequiredReference]`,
если компоненту она нужна для работы:

- Инспектор подсвечивает пустое поле красным.
- Валидатор выдаёт Error на сценовых объектах и на префабах. Исключение:
  поле с `RuntimeAssigned = true` на префабе не проверяется, оно приходит
  через `ServerInit` до спавна (`Root` у `NetworkTrap`, `NetworkActivator`,
  `TrapTarget`).
- При старте компонент вызывает `RequiredReferences.Check(this)`: при
  пустой ссылке пишет `LogError` и выключает компонент, игра не падает.
  Одинаково ловит и незаполненное поле в инспекторе, и пропуск
  `ServerInit`. Код после проверки работает со ссылкой без null-проверок.

Поля без атрибута допускают null: это осознанная настройка
(`Initial Sources`), а не забытая ссылка.

## Ограничения

- Стартовые срабатывания в момент спавна могут уйти до готовности
  клиента хоста: первый self-fire на хосте может остаться без визуала,
  повторные доходят.
- Payload визуального Rpc: только серийный номер срабатывания. Новые
  визуальные события: расширение Rpc, отдельная работа.
- Права на ловушки (владелец, команда), UI строительства и провода,
  сохранение/загрузка, логические элементы схемы, питание, износ,
  обезвреживание: вне объёма.
- Топология: игрок-хост. Interest management настраивается в
  `NetworkManager` проекта, система с ним совместима: логика связей на
  сервере, клиенту не нужно видеть связанные объекты.
