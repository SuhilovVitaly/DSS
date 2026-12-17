---
epic: EP-maintenance
story: EP-maintenance-US-0046-longley
ticket: EP-maintenance-US-0046-TK-0002-opening
title: "Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек"
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0046-TK-0001-shot]
files_touched: 5
serves: [AC-2]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек

## Why
[Пять окон до боя у червоточины](../EP-maintenance-US-0046-longley.md), AC-2. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs` | Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек |
| `src/DeepSpaceSaga.Engine/SimulationEngine.ScenarioPoints.cs` | Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0005Tk0003Tests.cs` | Проверить результат |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Поддержать бортовой журнал, проверить ключ ответа и прохождение контрольных точек. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.Engine.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-2. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
