---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0009-resume
ticket: EP-0062-US-0009-TK-0004-sight-layout
title: Вернуть обзор шлюзов после загрузки
layer: client
serves: [AC-01, AC-02]
stage: implemented
depends_on: [EP-0062-US-0009-TK-0003-resume-ui]
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 4
---
# sight-layout

Ревью US-0009 и US-0002. После восстановления оси перекрывали доки 04 и 05 при назначении 01. Проверить видимость в готовности, читаемость кнопок и последний замок, убрать повтор команды диспетчера.

## Code context

| File | Change |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockControls.cs` | Исправить причину сбоя |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockingView.cs` | Исправить причину сбоя |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DockInstruments.cs` | Исправить причину сбоя |
| `tests/DeepSpaceSaga.Client.Tests/Dock93Tests.cs` | Исправить причину сбоя |

## Tests

Повторить полный набор истории, проверить итоговый diff и сохранить обе записи проверки.

## Исполнение

Открыть обзор шести шлюзов после загрузки и уточнить индикацию визира

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
