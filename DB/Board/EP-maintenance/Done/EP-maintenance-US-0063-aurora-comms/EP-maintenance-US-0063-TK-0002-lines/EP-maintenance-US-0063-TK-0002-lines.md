---
epic: EP-maintenance
story: EP-maintenance-US-0063-aurora-comms
ticket: EP-maintenance-US-0063-TK-0002-lines
title: Подсказки Веры на русском и английском
stage: done
approval_kind: workflow
layer: client
depends_on: []
files_touched: 3
serves: [AC2, AC5]
created: 2026-12-17T08:01:00Z
revision: 2
---

# Подсказки Веры на русском и английском

## Why
[История](../EP-maintenance-US-0063-aurora-comms.md), AC2.

## Decisions
Вера Лисова ведёт обучение. Персонал носит третий комплект. Рафаэль использует новый мужской портрет.

## Assumptions
Использовать поставляемые архивы M10 и W10, существующие команды и журнал связи.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Подсказки Веры на русском и английском |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Подсказки Веры на русском и английском |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/AuroraDockHintTests.cs` | Проверка AC2 |

## Public API after the change
Без изменений.

## Implementation steps
AC5. В обеих локалях указать кнопку 100× и объяснить, что она максимально ускоряет время перелёта.

В Aurora.Dock описать перелёт, зону 200 км, ручные шаги и автодок. Убрать подпись Марины из реплики инструктора. Проверить обе локали в TutorialCommsPanel.Wrap.

## Out of scope
Сохранения, механика боя и перелёта, изменение изображений.

## Invariants
Решения о перемещении и доступе принимает движок. Подтверждение текста не выполняет команд.

## Tests
`dotnet test tests/DeepSpaceSaga.Client.Tests -c Release --artifacts-path D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/build --results-directory D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/verified --filter "FullyQualifiedName~AuroraDockHintTests"`. Лимит дерева процессов 300000 мс.

## Definition of Done
AC2 проверен, сборка и git diff --check проходят.

## Self-containment check
Область, зависимости и тесты заданы.

## Результат
Реплики в обеих локалях укладываются в две строки. [62 из 62 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-comms/20261217-0801-724c/verified/tests.trx). git diff --check прошёл.

AC5 выполнен. Русский и английский тексты с 100× укладываются в две строки. [30 проверок Release](D:/DeepSpaceSaga/artifacts/validation/aurora-speed/20261217-081824/run/tests.trx) прошли, git diff --check без ошибок.
