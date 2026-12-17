---
epic: EP-0055-navigation-commands
story: EP-0055-US-0018-campaign
ticket: EP-0055-US-0018-TK-0008-balance-registry
title: "Использовать один каталог для контрольного мира и стратегий"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0018-TK-0004-trade-trip]
files_touched: 1
serves: [AC-3]
approval: workflow
---

# Использовать один каталог для контрольного мира и стратегий

## Why

Исправление по результатам [истории](../EP-0055-US-0018-campaign.md) и [тикета](../../EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0004-trade-trip/EP-0055-US-0018-TK-0004-trade-trip.md). На 56a013a8a37680b260b26b301dd2642ce7508a5f история 16 PASS (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8036a3d4e2/DeepSpaceSaga.Engine.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/8036a3d4e2/DeepSpaceSaga.Client.Tests0.trx) и точки 4 PASS (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/e522b09294/DeepSpaceSaga.Engine.Tests0.trx). Оба теста BalanceRunTests остановились на чтении контекста ещё до полёта (D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/d8e275924c/DeepSpaceSaga.EconomyBalance.Tests0.trx, 2 FAIL, без пропусков). Стенд экономики создавал эталон с контекстом сценария и читал его как исходную карту без контекста.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.EconomyBalance/BalanceRun.cs` | Расширение при исполнении | Использовать один каталог для контрольного мира и стратегий |

## Implementation steps

1. Использовать один каталог для контрольного мира и стратегий.
2. Повторить набор истории после публикации, сверить с AC-3.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0018-TK-0004-trade-trip и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Пассивная ветка стенда и контрольные клоны строятся из одного каталога. Середина пути читается с признаком сохранения. Правила загрузки игровых профилей не менялись.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0018. Игра — оператор.

Регрессия в наборе истории на b98ee68ccf9db9565d643039722948d5a446cf4b — PASS. См. [реестр](../../Tickets.md).
