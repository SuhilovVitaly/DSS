---
epic: EP-0055-navigation-commands
story: EP-0055-US-0021-fuel-preview
ticket: EP-0055-US-0021-TK-0006-same-inputs
title: "Сравнить точки прогноза по значениям"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0021-TK-0005-view]
files_touched: 2
serves: [AC-3]
approval: workflow
---

# Сравнить точки прогноза по значениям

## Why

Исправление по результатам [истории](../EP-0055-US-0021-fuel-preview.md) и [тикета](../../EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0005-view/EP-0055-US-0021-TK-0005-view.md). На ae25df6cfd028ccec55253d451a40f198db2a983 StaleEstimateHidden отклоняет заново созданный эквивалентный массив точек. Contracts, Motion и Engine по 3 PASS, Client 5 PASS, 1 FAIL, пропусков нет. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5a53105bd1/DeepSpaceSaga.Contracts.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5a53105bd1/DeepSpaceSaga.Motion.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5a53105bd1/DeepSpaceSaga.Engine.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/5a53105bd1/DeepSpaceSaga.Client.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightEstimate.cs` | Расширение при исполнении | Сравнить точки прогноза по значениям |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0021Tk0005Tests.cs` | Расширение при исполнении | Сравнить точки прогноза по значениям |

## Implementation steps

1. Сравнить точки прогноза по значениям.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0021-TK-0005-view и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Новый массив равных точек допускается, смещение одной точки делает оценку недействительной.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0021. Игра — оператор.

Регрессия в наборе истории на 1de14ad680e0233ff69946f405b16d62e495a7ed — PASS. См. [реестр](../../Tickets.md).
