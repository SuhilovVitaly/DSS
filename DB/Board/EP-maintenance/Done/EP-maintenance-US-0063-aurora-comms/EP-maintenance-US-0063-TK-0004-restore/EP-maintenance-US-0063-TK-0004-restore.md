---
epic: EP-maintenance
story: EP-maintenance-US-0063-aurora-comms
ticket: EP-maintenance-US-0063-TK-0004-restore
title: Совместимость портретов при загрузке
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0063-TK-0001-station]
files_touched: 3
serves: [AC4]
created: 2026-12-17T08:10:00Z
revision: 2
---

# Совместимость портретов при загрузке

## Why
[История](../EP-maintenance-US-0063-aurora-comms.md), AC4. Проверка кадра сравнивает пути портретов с текущим сценарием.

## Decisions
Распознавать только прежние штатные значения героев первой главы.

## Assumptions
Новые пути берутся из установленного сценария.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Загрузка персонала и диалога |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Прежние значения |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs` | Проверка AC4 |

## Public API after the change
Без изменений.

## Implementation steps
При загрузке согласовать портрет Марины на станции и оба поля портрета собеседника до проверки сохранённого кадра.

## Out of scope
Изменение файлов сохранений на диске, прочих персонажей и сценариев.

## Invariants
Полная проверка кадра и выборов остаётся обязательной.

## Tests
`dotnet test tests/DeepSpaceSaga.Engine.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/build --results-directory D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/engine --filter "FullyQualifiedName~AuroraDockTests|FullyQualifiedName~Ep0049Us0003Tk0002Tests"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC4 проверен, сборка и git diff --check проходят.

## Self-containment check
Область, зависимости и тесты заданы.

## Результат
Загрузки с прежними портретами Марины и Рафаэля продолжают диалог. Проверены asset:officer и прежний путь M10. Подмена имени отклоняется. [8 из 8 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/engine/tests.trx). git diff --check прошёл.
