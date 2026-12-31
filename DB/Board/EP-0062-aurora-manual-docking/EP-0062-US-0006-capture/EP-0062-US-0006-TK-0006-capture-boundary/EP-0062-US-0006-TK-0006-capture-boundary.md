---
epic: EP-0062-aurora-manual-docking
story: EP-0062-US-0006-capture
ticket: EP-0062-US-0006-TK-0006-capture-boundary
title: Зафиксировать включённый радиус на пересечении
layer: motion
serves: [AC-01, AC-02]
stage: implemented
depends_on: [EP-0062-US-0006-TK-0005-commit]
test_project: tests/DeepSpaceSaga.Motion.Tests/DeepSpaceSaga.Motion.Tests.csproj
files_touched: 2
---
# capture-boundary

Ревью US-0006. X=0,32 и Vx=0,1 за 1 с давали 0,42000000000000004 и удар на разрешённой границе. Сравнить квадраты без округления точки пересечения и проверить оба края допуска.

## Code context

| File | Change |
|---|---|
| `src/DeepSpaceSaga.Motion/DockContact.cs` | Исправить причину сбоя |
| `tests/DeepSpaceSaga.Motion.Tests/Dock61Tests.cs` | Исправить причину сбоя |

## Tests

Повторить полный набор истории, проверить итоговый diff и сохранить обе записи проверки.

## Исполнение

Проверять радиус при дробном времени контакта в целых единицах

Debug build, scoped dotnet format whitespace, проверка diff и границ слоёв выполнены. Тесты на момент коммита NOT RUN до проверки истории по Tests. Окно проверяет оператор.

Проверено в составе истории. [Реестр](../../Tickets.md).
