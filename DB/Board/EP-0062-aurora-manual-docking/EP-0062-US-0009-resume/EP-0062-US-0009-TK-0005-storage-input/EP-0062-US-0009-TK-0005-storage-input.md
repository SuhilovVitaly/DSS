---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0009-resume
ticket: EP-0062-US-0009-TK-0005-storage-input
title: Блокировать управление при записи
layer: client
serves: [AC-02, AC-03]
stage: implemented
depends_on: [EP-0062-US-0009-TK-0004-sight-layout]
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 3
---
# storage-input

Ревью US-0009. После отказа при задержке записи пробел мог запустить полёт под окном записи, а фокус возобновлял часы. Закрыть нативный ввод и возобновление до подтверждения, в том числе при ошибке.

## Code context

| File | Change |
|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Исправить причину сбоя |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Исправить причину сбоя |
| `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs` | Исправить причину сбоя |

## Tests

Повторить полный набор истории, проверить итоговый diff и сохранить обе записи проверки.

## Исполнение

Блокировать манёвры и возобновление часов до завершения записи

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
