---
epic: EP-0048-aurora-system
story: EP-0048-US-0001-scenario-selection
ticket: EP-0048-US-0001-TK-0006-unique-owner
title: Проверить единственного владельца до запуска
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0048-US-0001-TK-0005-profile-assumptions]
files_touched: 9
serves: [AC-02]
---

# Проверить единственного владельца до запуска

## Why

[AC-02](../EP-0048-US-0001-scenario-selection.md). Ревью. Скрытый или повреждённый дубль делал новый слот нечитаемым. Рабочая кнопка использовала подпись Demo, а ключ цели не проверялся при загрузке.

## Decisions

Отдельное исправление после f46f55ced156934bc68f921003fda6d50f25bd35 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/MainMenu/MainMenuScreen.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Client/Program.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0048Us0001Tk0004MenuTests.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Engine.LocalClient/ScenarioRepository.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Engine/Content/ScenarioContent.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `src/DeepSpaceSaga.Engine/Content/EngineContentLoader.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |
| `tests/DeepSpaceSaga.Engine.Tests/Ep0048Us0001Tk0001CatalogTests.cs` | См. воспроизведение | Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота. |

## Public API after the change

Без изменений.

## Implementation steps

Разделить подписи и проверить уникальность тем же поиском, что и при чтении слота.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

VerifyCatalog, VerifyMenu, review1. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Общий поиск по метаданным. Чтение сохранения не зависит от видимости старта. Уточнены ключи цели и рабочего меню.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
