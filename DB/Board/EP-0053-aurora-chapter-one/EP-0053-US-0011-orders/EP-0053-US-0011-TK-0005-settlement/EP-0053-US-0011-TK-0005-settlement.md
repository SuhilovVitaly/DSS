---
epic: EP-0053-aurora-chapter-one
story: EP-0053-US-0011-orders
ticket: EP-0053-US-0011-TK-0005-settlement
title: "Начислить токены и лояльность"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0053-US-0011-TK-0004-markers]
files_touched: 7
serves: [AC-5]
created: 2026-12-14T10:27:42Z
revision: 2
---

# Начислить токены и лояльность

## Why

[Общая доска заданий «Авроры»](../EP-0053-US-0011-orders.md). Игрок выбирает задания разных типов и заранее видит, какие из них ему по силам. При изменении оснащения условия доступности пересчитываются.

## Decisions

D7 · «задания должны быть общие, зависят от обвеса корабля.»

D10 · «Установка сканера и путешествия до маяка республиканского корабля»

## Assumptions

A1. Доска действует без обязательной очереди сюжетных поручений. См. [договорённости по реализации](../../Documentation.md#условия-реализации).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs:25` · Доступность и публикация предложений | Начислить токены и лояльность |
| `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageLedger.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.VoyageLedger.cs:9` · internal sealed record VoyageLedgerEntry(VoyageFinanceSnapshot Finance, ImmutableHashSet<string> PostingId | Начислить токены и лояльность |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs:7` · public sealed record AuroraRescueData(string BattleId, string OldShipId, string NewShipId, string CaptainI | Сохранить и проверить факты этапа при загрузке |
| `src/DeepSpaceSaga.Engine/SimulationEngine.TransportFailure.cs` | `src/DeepSpaceSaga.Engine/SimulationEngine.TransportFailure.cs:24` · private const int DefaultTransportPenaltyPermille = 250; | Начислить токены и лояльность |
| `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs` | Существующий файл | Записать расчёт в журнал главы и проверять при загрузке согласованность с опубликованными условиями. |
| `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs` | Существующий файл | Записать расчёт в журнал главы и проверять при загрузке согласованность с опубликованными условиями. |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0011Tk0005Tests.cs` | Новый файл по плану | Проверить AC-5 через SettlementAcceptance |

## Public API after the change

Внешний API не меняется.

## Implementation steps

1. Учесть завершённый заказ одной проводкой и изменением счётчика «Авроры».
2. Сохранять дедлайн, отмену и факт выплаты.
3. Публиковать обе суммы в проекции.
4. Проверить выплату через изолированный подтверждённый результат. Действительные доставки, осмотр и база подключают ту же операцию в US-0012, US-0013 и US-0018. Привязать проводку к contractId и исходу.

## Out of scope

A1. Доска действует без обязательной очереди сюжетных поручений. Границы записи определяет таблица Code context.

## Invariants

Миром владеет Engine, UI читает подтверждённое состояние. Сбой и повтор не дублируют событие, новый пакет проверяется до подмены сессии. См. DB/Documentation/01-Requirements/EngineRequirements.md:13, :44, :156.

## Tests

**AC-5** Повтор прибытия и загрузка не удваивают награду, просрочка не приносит лояльности. Изменение лояльности не открывает товары или заказы.

Проект `tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj`. Добавить одиночный тест `SettlementAcceptance` для AC-5. Выполнить после истории в [подготовленном окружении с лимитом 300000 мс](../../Documentation.md#проверки-при-исполнении).

~~~powershell
Invoke-AuroraCheck tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj DeepSpaceSaga.Engine.Tests.Ep0053Us0011Tk0005Tests.SettlementAcceptance 'src/DeepSpaceSaga.Engine/SimulationEngine.StationJobs.cs','src/DeepSpaceSaga.Engine/SimulationEngine.VoyageLedger.cs','src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs','src/DeepSpaceSaga.Engine/SimulationEngine.TransportFailure.cs','tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0011Tk0005Tests.cs'
~~~

## Definition of Done

- Выполнены все шаги в пределах Code context и соблюдены инварианты.
- Подтверждён AC-5. Повтор прибытия и загрузка не удваивают награду, просрочка не приносит лояльности. Изменение лояльности не открывает товары или заказы.
- Проверки функциональности, сборки и формата выполнены на версии истории. Отдельно указать исходные сбои и проверки оператора.
- Фактический результат и оставшиеся ограничения записаны в Board.

## Self-containment check

Условия и контрольные значения — [в эпике](../../Documentation.md#условия-реализации). Порядок указан в [карте истории](../EP-0053-US-0011-orders.md#approved-ticket-map). Результат проверяется по AC-5.

## Уточнение перед реализацией

Записать расчёт в журнал главы и проверять при загрузке согласованность с опубликованными условиями.

## Исполнение

Закрытый договор служит чеком и источником сумм. Восстановление сверяет условия и сумму с исходным календарным выпуском.

Сборка Debug прошла. Формат C# проверен с исходными замечаниями VoyageLedger. Проверка истории US-0011 пройдена на ef0196ebd34dda88dbb3af3672ee7e9692a3e7f0. Игра не запускалась.
