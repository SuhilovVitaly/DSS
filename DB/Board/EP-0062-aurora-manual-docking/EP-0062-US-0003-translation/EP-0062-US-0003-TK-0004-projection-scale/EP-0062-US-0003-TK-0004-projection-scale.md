---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0003-translation
ticket: EP-0062-US-0003-TK-0004-projection-scale
title: Сравнить проекции на одной дальности
layer: client
serves: [AC-04]
stage: implemented
depends_on: [EP-0062-US-0003-TK-0003-translation-hud]
test_project: tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj
files_touched: 1
---
# projection-scale

AC-04. На 3307f4054 в 3-Client-582a90.trx прошло 37 из 38, Dock33Tests сравнивал пиксели на разной дистанции. Сравнить с контрольным полётом без импульсов на той же дальности, отдельно проверить перспективу.

## Code context

| File | Change |
|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Dock33Tests.cs` | Исправить причину сбоя |

## Tests

Повторить полный набор истории, проверить итоговый diff и сохранить обе записи проверки.

## Исполнение

Сравнивать снос на одинаковой дальности и проверить перспективу

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
