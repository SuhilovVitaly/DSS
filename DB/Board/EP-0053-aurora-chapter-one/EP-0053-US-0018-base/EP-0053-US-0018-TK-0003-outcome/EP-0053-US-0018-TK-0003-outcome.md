---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0018-base
ticket: EP-0053-US-0018-TK-0003-outcome
title: "Связать уничтожение с оплатой"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0018-TK-0002-engage]
files_touched: 8
serves: [AC-3]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Связать уничтожение с оплатой

## Why

[Боевой заказ на уничтожение базы ИИ](../EP-0053-US-0018-base.md). Игрок с боеспособным кораблём принимает задание против базы ИИ в поясе. Награда зависит от подтверждённого уничтожения цели.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D9 · «Свободная платформа под сканер - да.»

## Assumptions

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs:9` · private sealed record FrozenBattleResults(TacticalBattleSnapshot Map, BattleResultsSnapshot Results); | Связать уничтожение с оплатой |
| `src/DeepSpaceSaga.Engine/SimulationEngine.BountyPayment.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.BountyPayment.cs:9` · private BountyPaymentSnapshot BuildBountyPaymentProjection() => new(_demoCampaign.BountyOrders.Select(orde | Связать уничтожение с оплатой |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:25` · Доступность и публикация предложений | Связать уничтожение с оплатой |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraBase.cs` | Существующий файл | Рассчитать проводку до изменения мира и сохранить сверяемый результат вместе со штатным списанием потерь. Прекратить выдачу после уничтожения. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Существующий файл | Рассчитать проводку до изменения мира и сохранить сверяемый результат вместе со штатным списанием потерь. Прекратить выдачу после уничтожения. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs` | Существующий файл | Рассчитать проводку до изменения мира и сохранить сверяемый результат вместе со штатным списанием потерь. Прекратить выдачу после уничтожения. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0018Tk0003Tests.cs` | Новый файл по плану | Проверить AC-3 через OutcomeAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Зафиксировать уничтожение конкретной базы, потери и расход.
2. Исключить повторный заказ на уничтоженную цель и выплату за простой выход.
3. Сверять ID договора, встречи и фактически уничтоженной цели. При уцелевшем борте после неудачи вернуть управление с потерями, при гибели применить штатную гибель. Правило возврата в меню из D2 действует только в прологе.

## Out of scope

A9. Достаточно одной готовой машины с пилотом, вторая опциональна. Боевой путь не обязателен для финала. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-3** Оплата и лояльность выданы один раз за подтверждённое уничтожение назначенной базы. Обычная победа с уцелевшей базой, поражение и повтор результата не платят.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `OutcomeAcceptance` для AC-3. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0018Tk0003Tests.OutcomeAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs','src/DeepSpaceSaga.Engine/SimulationEngine.BountyPayment.cs','src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0018Tk0003Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-3. Оплата и лояльность выданы один раз за подтверждённое уничтожение назначенной базы. Обычная победа с уцелевшей базой, поражение и повтор результата не платят.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0018-base.md#approved-ticket-map). Результат проверяется по AC-3.

## Уточнение перед реализацией

Рассчитать проводку до изменения мира и сохранить сверяемый результат вместе со штатным списанием потерь. Прекратить выдачу после уничтожения.

## Исполнение

Заказ закрывается в транзакции вылета. Победа со снесённой базой даёт выплату и лояльность, выжившая база оставляет неудачу. Восстановление сверяет ID встречи.

Сборка Debug прошла. Формат C# проверен. Проверка истории US-0018 пройдена на 97ac4e56826e7d1cf675312d79e11ceaa4ab2192. Игра не запускалась.
