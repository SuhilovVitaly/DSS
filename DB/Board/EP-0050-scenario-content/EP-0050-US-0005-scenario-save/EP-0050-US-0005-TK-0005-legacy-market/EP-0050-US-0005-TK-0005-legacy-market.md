---
epic: EP-0050-scenario-content
story: EP-0050-US-0005-scenario-save
ticket: EP-0050-US-0005-TK-0005-legacy-market
title: Чтение прежних рынков при восстановлении стыковки
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0005-TK-0004-continue-owner]
files_touched: 3
serves: [AC-02]
---

# Совместимость профилей рынка

## Why

[AC-02](../EP-0050-US-0005-scenario-save.md). На 07049104 SaveMigration20Tests.MigratedSave19WithStationDialogueAndIncidentLoadsWithoutReferencesToTheRemovedHostile остановлен в ResolveMarketProfiles из-за market.transit. Доказательство — D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us5-Engine/us5-Engine.trx (7 из 8). В базе 9a5fba89 те же профиль, алгоритм сравнения и архив. Разница с ac565d15 затрагивает также market.industrial.

## Decisions

Сохранить проверку отпечатка, архив и существующие assertions.

## Assumptions

У отсутствующего в прежнем профиле товара нулевой остаток. Выдача стартового запаса недопустима.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/LootCatalogCompatibility.cs` | IsPrevious снимает только EP-0036 | Вычислить профиль до добавления сервисного товара |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | ResolveProfileStationInventory заполняет начальные остатки | Нулевая инициализация только отсутствующего нового товара |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0005Tk0005LegacyMarketTests.cs` | Новый | Восстановление и отказ подмене |

## Public API after the change

Без изменений.

## Implementation steps

1. Сопоставить два прежних профиля после исключения добавленных записей.
2. Восстановить пустой остаток и проверить повторное сохранение.

## Out of scope

Баланс, цены и выдача имущества.

## Invariants

Не изменять файл, неизвестный отпечаток запрещён.

## Tests

Engine.Tests, фильтры Ep0050Us0005, SaveFixturesTests.HistoricalWriterFixtures и SaveMigration20Tests.MigratedSave19WithStationDialogue. Лимит 300000 мс, TRX в уникальном каталоге validation.

## Definition of Done

Архивные миры открываются, произвольный отпечаток отвергается.

## Self-containment check

Нужные профили и исходные архивы присутствуют в checkout. Проверка выполняется вместе с историей.

## Реализация

Сравнение реконструирует структуру профиля до добавления сервисного товара и добычи. Только при совпадении отпечатка отсутствующий новый товар получает нулевой остаток. Собственные данные слота имеют приоритет. Архив не менялся.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
