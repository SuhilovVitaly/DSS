---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0007-legacy-income
title: Стабильный повтор сохранения вне Demo
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0005-TK-0006-legacy-observations]
files_touched: 2
serves: [AC-02]
---

# Стабильный повтор сохранения вне Demo

## Why

[AC-02](../EP-0050-US-0005-scenario-save.md). На d8167d79 архив со стыковкой восстановлен, повторный Save22 превращает GrossMarketSales из null в 0. D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us5-obs-engine/us5-obs-engine.trx — 12 из 13.

## Decisions

Исправляющий тикет по разделу 3 промта. Не ослаблять сравнение JSON.

## Assumptions

Учитывать показатель продаж только при известном владельце Demo, как в SimulationEngine.TradeExecution.cs.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | LoadScenarioCore восстанавливает доход в любом мире с секцией кампании | Проверка фактического Demo |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0005LegacyMarketTests.cs` | Проверка двух загрузок | Проверить отсутствие чужого дохода |

## Public API after the change

Без изменений.

## Implementation steps

Сверить владельца до инициализации показателя. Проверить байты повторного сохранения.

## Out of scope

Расчёт дохода и цены.

## Invariants

Не создавать доход у мира без кампании, сохранять заданное значение.

## Tests

Engine.Tests, Ep0050Us0005, SaveFixturesTests.HistoricalWriterFixtures, SaveMigration20Tests.MigratedSave19WithStationDialogue. Лимит 300000 мс, TRX в validation.

## Definition of Done

Сохранение после миграции и повторного открытия совпадает побайтно.

## Self-containment check

Архивы и тест сравнения доступны.

## Реализация

Восстановление дохода ограничено Demo по владельцу или отпечатку. Несюжетный мир после второго сохранения сохраняет отсутствие показателя.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
