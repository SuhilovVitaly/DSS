---
epic: EP-maintenance
story: EP-maintenance-US-0063-aurora-comms
ticket: EP-maintenance-US-0063-TK-0001-station
title: Бордовые скафандры фрипорта и портрет Рафаэля M10
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 4
serves: [AC1]
created: 2026-12-17T08:01:00Z
revision: 2
---

# Бордовые скафандры фрипорта и портрет Рафаэля M10

## Why
[История](../EP-maintenance-US-0063-aurora-comms.md), AC1.

## Decisions
Марина Айяла ведёт стыковку, Вера Лисова ведёт обучение в бою. Персонал носит третий комплект. Рафаэль использует новый мужской портрет.

## Assumptions
Использовать один готовый кадр M10 и штатный архив W10.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json` | Бордовые скафандры фрипорта и портрет Рафаэля M10 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json` | Бордовые скафандры фрипорта и портрет Рафаэля M10 |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Images/officer.png` | Étienne Morel, M10 OXBLOODAEGIS |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/StationCastTests.cs` | Проверка AC1 |

## Public API after the change
Без изменений.

## Implementation steps
Сохранить asset:officer и заменить officer.png кадром Etienne_Morel в OXBLOODAEGIS. Для dispatch, buyer и collector выбрать OXBLOODAEGIS в ScenarioContent.json. В scenario.json согласовать портрет диспетчера. Проверить декодирование четырёх портретов и имя Рафаэля.

## Out of scope
Сохранения, механика боя и перелёта, перерисовка изображений.

## Invariants
Решения о перемещении и доступе принимает движок. Подтверждение текста не выполняет команд.

## Tests
`dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/build --results-directory D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged --filter "FullyQualifiedName~StationCastTests"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC1 проверен, сборка и git diff --check проходят.

## Self-containment check
Область, зависимости и тесты заданы.

## Результат
Проверены четыре портрета и [сцена знакомства](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/rafael.png). [47 из 47 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-comms-push/20261217-082207/staged/tests.trx). git diff --check прошёл.
