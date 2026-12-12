---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0005-aurora-points
ticket: EP-0051-US-0005-TK-0007-dialogue-progress
title: Отражать вторую реплику как продвижение
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0051-US-0005-TK-0006-manual-rewind]
files_touched: 2
serves: [AC-01]
---

# Отражать вторую реплику как продвижение

## Why

[AC-01](../EP-0051-US-0005-aurora-points.md). При сверке на Aurora обнаружена нулевая начальная ревизия диалога. Ревизия 1 уже не вход в точку.

## Decisions

Отдельное исправление после 625b089687712809150116b77766bc8714ef6624 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | См. воспроизведение | Считать промежуточным состоянием вторую и последующие реплики, сохраняя прошлый номер и запрет перехода. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0051Us0005Tk0002Tests.cs` | См. воспроизведение | Считать промежуточным состоянием вторую и последующие реплики, сохраняя прошлый номер и запрет перехода. |

## Public API after the change

Без изменений.

## Implementation steps

Считать промежуточным состоянием вторую и последующие реплики, сохраняя прошлый номер и запрет перехода.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

ChosenPrisonerAndScene и проверка второй реплики. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Считать промежуточным состоянием вторую и последующие реплики, сохраняя прошлый номер и запрет перехода.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0005 по разделу Tests. [Реестр](../../Execution.md).
