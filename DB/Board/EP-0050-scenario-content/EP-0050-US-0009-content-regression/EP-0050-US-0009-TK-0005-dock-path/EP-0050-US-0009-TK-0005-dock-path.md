---
epic: EP-0050-scenario-content
story: EP-0050-US-0009-content-regression
ticket: EP-0050-US-0009-TK-0005-dock-path
title: Канонический путь диалога стыковки
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0050-US-0009-TK-0004-ending-fixtures]
files_touched: 1
serves: [AC-01, AC-03]
---

# Канонический путь диалога стыковки

## Why

[AC-01, AC-03](../EP-0050-US-0009-content-regression.md). На Windows сравнение пути к переименованному диалогу различает разделители. D:/DeepSpaceSaga/artifacts/validation/ep-0050/20261212-01a2697f/us9-Engine/us9-Engine.trx — 12/13.

## Decisions

Отдельное исправление после 7fa6728da1f4187d4652ce54f037cb9b47d69fc0 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/DialogueTests.cs` | См. воспроизведение | Нормализовать путь в ResolveDocking через Path.GetFullPath до сравнения. |

## Public API after the change

Без изменений.

## Implementation steps

Нормализовать путь в ResolveDocking через Path.GetFullPath до сравнения.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyDockFixture и DialogueTests. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Путь папки нормализован перед перечислением. Равенство полного пути к переименованному файлу и отрицательная проверка сохранены.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0009 по разделу Tests. [Реестр](../../Execution.md).
