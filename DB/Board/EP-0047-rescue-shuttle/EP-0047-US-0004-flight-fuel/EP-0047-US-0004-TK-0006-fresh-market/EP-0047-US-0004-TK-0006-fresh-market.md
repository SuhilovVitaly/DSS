---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
ticket: EP-0047-US-0004-TK-0006-fresh-market
title: Восстановить создание независимого рынка
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0047-US-0004-TK-0005-module-order]
files_touched: 1
serves: [AC-02]
---

# Восстановить создание независимого рынка

## Why

[AC-02](../EP-0047-US-0004-flight-fuel.md). us4-Engine. MarketTemplate обнулял версию сохранения и торговый манифест, но сохранял контекст Demo в новом мире без пакета. До проверки резервирования происходил отказ владельца.

## Decisions

Отдельное исправление после 725a8c64a6b02e95c1ff36d4607254db69c095de по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/QuotedTradeExecutionTests.cs` | См. воспроизведение | Убрать контекст источника только в конструкторе нового рынка вместе с остальными полями продолжения. |

## Public API after the change

Без изменений.

## Implementation steps

Убрать контекст источника только в конструкторе нового рынка вместе с остальными полями продолжения.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

QuotedTradeExecutionTests, VoyageFuelAccountingTests и Ep0047. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Сборка и проверка формата. Снята привязка шаблона к исходному пакету в момент создания нового мира. Производственная валидация прежняя.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
