---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0006-legacy-observations
title: Восстановление исторических наблюдений рынка
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0005-TK-0005-legacy-market]
files_touched: 2
serves: [AC-02]
---

# Восстановление исторических наблюдений рынка

## Why

[AC-02](../EP-0050-US-0005-scenario-save.md). На 89ff7b05 проверка профиля прошла. Следующий отказ в InitializeOrLoadMarketKnowledge, старые наблюдения не знают новые позиции. D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us5-fix-engine/us5-fix-engine.trx — 7 из 13.

## Decisions

Отдельный исправляющий тикет по разделу 3 промта после публикации пяти плановых и корректирующих изменений.

## Assumptions

Для нового нулевого запаса применима обычная классификация нулевого остатка. Нельзя пересчитывать наблюдение по скрытому складу.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.MarketKnowledge.cs` | InitializeOrLoadMarketKnowledge проверяет только современный набор | Восстановить добавленные позиции для точного прежнего профиля |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0005LegacyMarketTests.cs` | Проверка профиля | Сохранность наблюдений и отказ при удалении старой позиции |

## Public API after the change

Без изменений.

## Implementation steps

1. Проверить исходный отпечаток и полный набор прежних позиций.
2. Добавить только новые позиции с оценкой нулевого запаса. Проверить загрузку и повторное сохранение.

## Out of scope

Отображение рынка, цены и инвентарь.

## Invariants

Не выдавать свежие сведения и не менять время наблюдения.

## Tests

Engine.Tests, Ep0050Us0005, SaveFixturesTests.HistoricalWriterFixtures, SaveMigration20Tests.MigratedSave19WithStationDialogue. Лимит 300000 мс, TRX в validation.

## Definition of Done

Архивные миры открываются, пропажа наблюдения старого товара запрещена.

## Self-containment check

Проверка использует существующие архивы и реестр.

## Реализация

Для старых профилей восстановлены только отсутствовавшие в каталоге позиции с оценкой нулевого запаса. Время, ревизия и наблюдения не пересчитываются. Потеря исторической позиции остаётся ошибкой.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
