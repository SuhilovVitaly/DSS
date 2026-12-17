---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0007-point-and-tools
title: "Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0004-trade-trip]
files_touched: 4
serves: [AC-1, AC-3]
approval: workflow
---

# Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ

## Why

Исправление по результатам [истории](../EP-0055-US-0018-campaign.md) и [тикета](../../EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md). Ревью после 532997b51 обнаружило прямой запуск запрещённой команды у перехода к точке Aurora, экономического стенда и замеров карты. Проверить длительность медленного пути, расход и прохождение рейса. Утилиту native только собрать, без запуска игры.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/ScenarioPointStoryActions.cs` | Расширение при исполнении | Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ |
| `tools/DeepSpaceSaga.EconomyBalance/BalanceRun.cs` | Расширение при исполнении | Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ |
| `tools/DeepSpaceSaga.Performance/Program.cs` | Расширение при исполнении | Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ |
| `tools/DeepSpaceSaga.Performance/V2NativeMapAcceptance.cs` | Расширение при исполнении | Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ |

## Implementation steps

1. Перевести рецепт прибытия и вспомогательные клиенты на актуальный приказ.
2. Повторить набор истории после публикации, сверить с AC-1, AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0018-TK-0004-trade-trip и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Рецепт approach сохраняет текущую скорость как потолок и измеряет фактическое первое пересечение. Стенды используют маршрут и Auto Dock. Собраны Performance и EconomyBalance.Tests. Нативный прогон открыт оператору.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Регрессия в наборе истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS. См. [реестр](../../Tickets.md).
