---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0003-sabotage-scene
ticket: EP-0049-US-0003-TK-0009-course-speeds
title: Дать доступ к 2× на паузе
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0049-US-0003-TK-0008-modal-save]
files_touched: 2
serves: [AC-01]
---

# Дать доступ к 2× на паузе

## Why

[AC-01](../EP-0049-US-0003-sabotage-scene.md). После доклада текущая скорость нулевая. Обычная панель скрывала 2×, клавиша 2 задавала 5×.

## Decisions

Отдельное исправление после 0ad27b8ab57e7a09c8132685f35f253f09b91a95 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | См. воспроизведение | Показывать расширенную шкалу в фазе course и проверять выбор 2× мышью и клавиатурой с паузы. |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0049Us0003Tk0005Tests.cs` | См. воспроизведение | Показывать расширенную шкалу в фазе course и проверять выбор 2× мышью и клавиатурой с паузы. |

## Public API after the change

Без изменений.

## Implementation steps

Показывать расширенную шкалу в фазе course и проверять выбор 2× мышью и клавиатурой с паузы.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0049Us0003Tk0005Tests.FrameIdentity. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Показывать расширенную шкалу в фазе course и проверять выбор 2× мышью и клавиатурой с паузы.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0003 по разделу Tests. [Реестр](../../Execution.md).
