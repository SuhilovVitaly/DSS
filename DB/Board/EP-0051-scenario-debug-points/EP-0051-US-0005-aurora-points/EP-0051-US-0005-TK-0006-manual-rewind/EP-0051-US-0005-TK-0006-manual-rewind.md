---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0006-manual-rewind
title: Продолжать старые ручные слоты после отката
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0005-TK-0005-console-acceptance]
files_touched: 5
serves: [AC-02]
---

# Продолжать старые ручные слоты после отката

## Why

[AC-02](../EP-0051-US-0005-aurora-points.md). При анализе после us5 обнаружен отказ записи из ручного слота прежнего поколения и риск смешения двух спасений.

## Decisions

Отдельное исправление после 892fe08f2fb7a7e1b80544deefa1b81066c8007f по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/DebugBranchStorage.cs` | См. воспроизведение | Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | См. воспроизведение | Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs` | См. воспроизведение | Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения. |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs` | См. воспроизведение | Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0004Tests.cs` | См. воспроизведение | Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения. |

## Public API after the change

Без изменений.

## Implementation steps

Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

ResumeManualAcrossRollback и AllSevenDurable. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Развести поколения при первой записи из явного ручного слота с защитой от старых сессий и независимой копией спасения.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
