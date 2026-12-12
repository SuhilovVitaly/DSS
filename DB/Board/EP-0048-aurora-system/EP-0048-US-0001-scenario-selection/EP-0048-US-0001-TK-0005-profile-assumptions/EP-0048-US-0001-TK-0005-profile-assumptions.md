---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0005-profile-assumptions
title: Проверить обе политики запуска и явные импорты
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0048-US-0001-TK-0004-menu]
files_touched: 3
serves: [AC-01]
---

# Проверить обе политики запуска и явные импорты

## Why

[AC-01](../EP-0048-US-0001-scenario-selection.md). us1-Engine ожидал задание Demo при выборе новой игры Aurora. В тесте меню число слотов не влияло на проверку.

## Decisions

Отдельное исправление после cd1016e61af17ca8dfb72259634fbe80086e3b20 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Ep0050Us0007Tk0001SharedImportTests.cs` | См. воспроизведение | Развести импорты сценариев и проверить производственную развилку слотов. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | См. воспроизведение | Развести импорты сценариев и проверить производственную развилку слотов. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0004MenuTests.cs` | См. воспроизведение | Развести импорты сценариев и проверить производственную развилку слотов. |

## Public API after the change

Без изменений.

## Implementation steps

Развести импорты сценариев и проверить производственную развилку слотов.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifySharedImport, VerifyMenu, us1b и public. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Явно проверены оба реестра, общая стыковка, отсутствие задания в Aurora, политика слотов.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
