---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0007-debug-isolation
ticket: EP-0051-US-0007-TK-0003-active-generation
title: Проверять путь активного поколения
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0007-TK-0002-branch-picker]
files_touched: 1
serves: [AC-01]
---

# Проверять путь активного поколения

## Why

[AC-01](../EP-0051-US-0007-debug-isolation.md). После US5 TK6 us5b-Engine искал продолжение по пути прежнего поколения и получил отсутствие файла.

## Decisions

Отдельное исправление после e101066f057d462f7bb0c952dbb7954d628db44f по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs` | См. воспроизведение | Получить путь через тот же указатель, что и селектор загрузки, сохранить проверки mtime и подмены. |

## Public API after the change

Без изменений.

## Implementation steps

Получить путь через тот же указатель, что и селектор загрузки, сохранить проверки mtime и подмены.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

TwoIndependentRoots. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Получить путь через тот же указатель, что и селектор загрузки, сохранить проверки mtime и подмены.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
