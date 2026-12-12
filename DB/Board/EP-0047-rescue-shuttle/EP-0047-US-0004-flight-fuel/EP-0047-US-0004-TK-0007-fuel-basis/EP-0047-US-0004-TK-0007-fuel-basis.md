---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0004-flight-fuel
ticket: EP-0047-US-0004-TK-0007-fuel-basis
title: Стабилизировать стоимость остатка
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0047-US-0004-TK-0006-fresh-market]
files_touched: 2
serves: [AC-02]
---

# Стабилизировать стоимость остатка

## Why

[AC-02](../EP-0047-US-0004-flight-fuel.md). При четырёх кг с себестоимостью 41, дроби 0,9 и пути 11 км одно списание оставляло 20, а два 21.

## Decisions

Отдельное исправление после 08bbb28375865b0e3e2f3fc7b1bb3cb136b4f8f2 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.RescueShuttle.cs` | См. воспроизведение | Распределять стоимость по последовательным границам целых кг независимо от снимков. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0047Us0004Tk0002Tests.cs` | См. воспроизведение | Распределять стоимость по последовательным границам целых кг независимо от снимков. |

## Public API after the change

Без изменений.

## Implementation steps

Распределять стоимость по последовательным границам целых кг независимо от снимков.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0047Us0004Tk0002Tests.PreservesSubKilogramFuel. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Стоимость остатка теперь округляется по каждому пройденному килограмму с ограничением на ёмкость бака. Добавлен тест обоих разбиений.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0004 по разделу Tests. [Реестр](../../Execution.md).
