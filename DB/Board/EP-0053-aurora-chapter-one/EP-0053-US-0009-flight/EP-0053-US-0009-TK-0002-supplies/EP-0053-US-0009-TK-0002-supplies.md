---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0009-flight
ticket: EP-0053-US-0009-TK-0002-supplies
title: "Обеспечить двенадцать дней питания"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0009-TK-0001-route]
files_touched: 7
serves: [AC-2]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Обеспечить двенадцать дней питания

## Why

[Учебный перелёт на три дня](../EP-0053-US-0009-flight.md). Лейтенант выбирает сигнал станции и учится менять скорость времени. Прямой полёт на максимуме проходит спокойно и приводит к границе зоны стыковки.

## Decisions

D4 · «Планеты и малые планеты. Они сразу будут отображаться на карте.»

D5 · «Думаю сам полет на максимальной скорости должен занять 30-40 секунд и пройти без проишествий.»

## Assumptions

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs:17` · Создание и расход запасов шаттла | Обеспечить двенадцать дней питания |
| `src/DeepSpaceSaga.Engine/SimulationEngine.MarketTime.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.MarketTime.cs:18` · private readonly record struct MarketItemLimits(long Target, long MaxStock); | Обеспечить двенадцать дней питания |
| `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs:13` · private long AvailableFuelTankCapacity(string moduleId, long capacity) | Обеспечить двенадцать дней питания |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs` | Существующий файл | Календарный цикл и расчёт свободной каюты должны учитывать расход в человеко-днях вместо двух порций в сутки. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.PassengerCapacity.cs` | Существующий файл | Календарный цикл и расчёт свободной каюты должны учитывать расход в человеко-днях вместо двух порций в сутки. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0002Tests.cs` | Новый файл по плану | Проверить AC-2 через SuppliesAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Отделить аварийную еду от трюмов, считать человеко-дни и дробный расход по календарю.
2. Учитывать пассажира и пополнение, исключить двойное списание топлива при резерве.
3. Проверить остаток 38,6 кг по дробному счётчику и расход при двух людях. Не делать питание торговым грузом. На нулевом остатке не допустить отрицательных запасов и скрытой заправки.

## Out of scope

A1. Скорость времени и тяга двигателя различаются. Отклонение от курса меняет остаток и время. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-2** Один герой стартует с 12 днями питания, после прямого полёта остаётся 9. Пассажир увеличивает расход, длинный обход может исчерпать топливо.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `SuppliesAcceptance` для AC-2. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0009Tk0002Tests.SuppliesAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs','src/DeepSpaceSaga.Engine/SimulationEngine.MarketTime.cs','src/DeepSpaceSaga.Engine/SimulationEngine.VoyageFuel.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0002Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-2. Один герой стартует с 12 днями питания, после прямого полёта остаётся 9. Пассажир увеличивает расход, длинный обход может исчерпать топливо.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0009-flight.md#approved-ticket-map). Результат проверяется по AC-2.

## Уточнение перед реализацией

Календарный цикл и расчёт свободной каюты должны учитывать расход в человеко-днях вместо двух порций в сутки.

## Исполнение

Раздельный календарный расход на всех пассажиров шаттла. Остаток доли дня сохраняется, пополнение учитывается с имеющимся остатком. Штатный резерв рейса исключает повторный расход топлива.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0009 пройдена на a183ce1058e543c98788c14e0f9cb2988b209032. Игра не запускалась.
