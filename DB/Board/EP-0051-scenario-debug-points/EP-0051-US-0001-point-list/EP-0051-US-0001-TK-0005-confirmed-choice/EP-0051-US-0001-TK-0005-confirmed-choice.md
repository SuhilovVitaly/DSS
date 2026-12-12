---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0001-point-list
ticket: EP-0051-US-0001-TK-0005-confirmed-choice
title: Проверять курсор после закрытия диалога
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0001-TK-0004-console-list]
files_touched: 1
serves: [AC-01]
---

# Проверять курсор после закрытия диалога

## Why

[AC-01](../EP-0051-US-0001-point-list.md). us1-Engine ожидал вход в узел уже на промежуточной реплике.

## Decisions

Отдельное исправление после c0df6a5e2d8b6e8214296e028288402b214d704d по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0001Tk0002Tests.cs` | См. воспроизведение | Проверить отсутствие продвижения до последнего continue и подтверждение после него. |

## Public API after the change

Без изменений.

## Implementation steps

Проверить отсутствие продвижения до последнего continue и подтверждение после него.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

ProgressWithoutMutation. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Проверить отсутствие продвижения до последнего continue и подтверждение после него.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
