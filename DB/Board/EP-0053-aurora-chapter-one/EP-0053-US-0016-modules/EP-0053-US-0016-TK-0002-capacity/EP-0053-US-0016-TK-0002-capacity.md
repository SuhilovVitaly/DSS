---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0016-modules
ticket: EP-0053-US-0016-TK-0002-capacity
title: "Применить возможности модулей"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0016-TK-0001-fit]
files_touched: 7
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Применить возможности модулей

## Why

[Две платформы и установка сканера](../EP-0053-US-0016-modules.md). Игрок комплектует купленный корабль и устанавливает сканер обломков на свободную платформу. Он видит, как замена модулей меняет возможности корабля и список заказов.

## Decisions

D9 · «Свободная платформа под сканер - да.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

G4. Покупка и установка ловушки входят в главу. Разработка новых правил действия ловушек отложена. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs:12` · private const string FoodRationsItemTypeId = "item.food-rations"; | Применить возможности модулей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:25` · Доступность и публикация предложений | Применить возможности модулей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs:13` · private long AvailableFuelTankCapacity(string moduleId, long capacity) | Применить возможности модулей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs` | Вводится в US-0014-TK-0003 | Применить возможности модулей |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerContracts.cs` | Существующий файл | Приём пассажиров проверяет фактические места. Снимок слота передаёт исправность установленного модуля. |
| `src/DeepSpaceSaga.Contracts/AuroraShop.cs` | Существующий файл | Приём пассажиров проверяет фактические места. Снимок слота передаёт исправность установленного модуля. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0016Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через CapacityAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Пересчитать места, груз, топливо и доступное оборудование по установленным модулям.
2. Развести посадочные места и универсальные крепления.
3. Учитывать неисправность.

## Out of scope

G4. Покупка и установка ловушки входят в главу. Разработка новых правил действия ловушек отложена. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Каюта, бак и грузовая платформа меняют только свой предел. Ловушка и сканер занимают слот, пустая площадка дрона его не заменяет.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `CapacityAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0016Tk0002Tests.CapacityAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs','src/DeepSpaceSaga.Engine/SimulationEngine.AuroraShop.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0016Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Каюта, бак и грузовая платформа меняют только свой предел. Ловушка и сканер занимают слот, пустая площадка дрона его не заменяет.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0016-modules.md#approved-ticket-map). Результат проверяется по AC-2.

## Уточнение перед реализацией

Приём пассажиров проверяет фактические места. Снимок слота передаёт исправность установленного модуля.

## Исполнение

Приём пассажира проверяет свободную каюту и питание всего состава. Снимок разделяет работоспособность, бак, склад и места.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0016 пройдена на 73f4199c4224cb2c108cd460ddd6482f653fbc67. Игра не запускалась.
