---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0005-restart-tests
stage: done
layer: client
depends_on: []
files_touched: 2
serves: ["AC-05"]
---
# Проверять собственную запись операции в тестах перезапуска

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0003](../../../../EP-0060-alpha-recovery/EP-0060-US-0003-continuity)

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

## Проверка

`CheckCheckpoint` закрывает соединение и дважды читает файл операции. Проверены итог засады, профиль, завершение диалога охраны, магазин и сканирование. `CheckManualSave` оставлен для ручных точек, включая `HandoffCommand`, у которого нет обязательной записи.

Временный вызов Engine в тестовом коде применял команды без записи LocalClient. На устаревшем файле упали `OpeningAndPilot`, `HullAndScan` и `DefeatAndBase` (3 из 10). При пропуске только записи сканирования упал `HullAndScan` (1 из 10). После удаления обеих подмен прошли 10 из 10 тестов. Production-код не менялся.

TRX и логи — `D:/DeepSpaceSaga/artifacts/validation/us0101-ep60-review/20261227-214222/tk5-*`. Фильтр из раздела Tests. `git diff --cached --check` прошёл.

## Совместимость с ручной стыковкой EP-0062

При объединении с [EP-0062](../../../../EP-0062-aurora-manual-docking/Documentation.md) проверка `Alpha6031.OpeningAndPilot` теперь читает файл самой операции после назначения шлюза, после захвата и при завершении разговора с охраной. После первого перезапуска тест также сверяет допуск. Ручное сохранение остаётся перед запросом.

Сборка Client.Tests прошла без предупреждений и ошибок. Фильтр `FullyQualifiedName~Alpha60|FullyQualifiedName~Alpha58|FullyQualifiedName~.Dock` прошёл 144 из 144 проверок без пропусков.
