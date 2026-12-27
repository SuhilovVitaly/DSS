---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0005-restart-tests
stage: ready
layer: client
depends_on: []
files_touched: 2
serves: ["AC-05"]
---
# Проверять собственную запись операции в тестах перезапуска

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0003](../../../EP-0060-alpha-recovery/EP-0060-US-0003-continuity)

## Why

`AlphaRestartPath.Act()` после успешной команды вызывает `Check()`, а тот начинается с `Local.SaveAsync(...)`. Тест сам перезаписывает файл, который должна создать обязательная запись операции; если она сломается при `Applied = true`, тест всё равно пройдёт.

## Decisions

Разделить проверку ручного сохранения и проверку обязательного checkpoint: для операций с обязательной записью закрывать соединение и читать файл, созданный самой операцией.

## Assumptions

Нет.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/AlphaRestartPath.cs` | `Check()` всегда сохраняет вручную | Отдельный путь без ручного сохранения |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6031.cs` | Использует `AlphaRestartPath` | Перевести операции с обязательной записью на новый путь |

## Public API after the change

Без изменений.

## Implementation steps

Изменить тесты; проверить чувствительность временным отключением обязательной записи (не коммитить, без изменения production-файлов в коммите).

## Out of scope

Production-код.

## Invariants

Остальные тесты `Alpha603*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha603"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.
