---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0007-debug-isolation
ticket: EP-0051-US-0007-TK-0004-recover-pointer
title: Восстанавливать ручные записи при повреждении указателя
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0007-TK-0003-active-generation]
files_touched: 3
serves: [AC-02]
---

# Восстанавливать ручные записи при повреждении указателя

## Why

[AC-02](../EP-0051-US-0007-debug-isolation.md). Ревью P2. Утрата или повреждение current делали недоступными корректные ручные и быстрые записи.

## Decisions

Отдельное исправление после 699bfb9cb9a53ac48d56465eca8cfd04cdad126b по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | См. воспроизведение | Разделить версию указателя и безопасный ключ поколения. Для явного выбора ручного слота разрешить восстановление по его собственному поколению и проверять неизменность указателя до фиксации. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | См. воспроизведение | Разделить версию указателя и безопасный ключ поколения. Для явного выбора ручного слота разрешить восстановление по его собственному поколению и проверять неизменность указателя до фиксации. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0007Tk0001Tests.cs` | См. воспроизведение | Разделить версию указателя и безопасный ключ поколения. Для явного выбора ручного слота разрешить восстановление по его собственному поколению и проверять неизменность указателя до фиксации. |

## Public API after the change

Без изменений.

## Implementation steps

Разделить версию указателя и безопасный ключ поколения. Для явного выбора ручного слота разрешить восстановление по его собственному поколению и проверять неизменность указателя до фиксации.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

TwoIndependentRoots, ResumeManualAcrossRollback. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Разделить версию указателя и безопасный ключ поколения. Для явного выбора ручного слота разрешить восстановление по его собственному поколению и проверять неизменность указателя до фиксации.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0007 по разделу Tests. [Реестр](../../Execution.md).
