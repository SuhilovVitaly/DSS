---
epic: EP-maintenance
story: EP-maintenance-US-0046-longley
ticket: EP-maintenance-US-0046-TK-0005-route
title: "Проверить переходы, локализацию и восстановление кадров"
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0046-TK-0004-comic]
files_touched: 4
serves: [AC-5]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Проверить переходы, локализацию и восстановление кадров

## Why
[Пять окон до боя у червоточины](../EP-maintenance-US-0046-longley.md), AC-5. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0004Tk0003Tests.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0004Tk0005Tests.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0005Tk0002Tests.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0001Tests.cs` | Проверить результат |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Проверить переходы, локализацию и восстановление кадров. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.Client.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-5. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
