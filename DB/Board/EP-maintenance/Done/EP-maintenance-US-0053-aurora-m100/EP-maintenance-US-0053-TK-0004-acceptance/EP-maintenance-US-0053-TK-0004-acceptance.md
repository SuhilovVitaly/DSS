---
epic: EP-maintenance
story: EP-maintenance-US-0053-aurora-m100
ticket: EP-maintenance-US-0053-TK-0004-acceptance
title: Проверить координаты, 72 часа полёта и обе прежние карты
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0053-TK-0001-system]
files_touched: 4
serves: [AC4]
created: 2026-12-15T12:47:05.126Z
revision: 1
---

# Проверить координаты, 72 часа полёта и обе прежние карты

## Why
[История](../EP-maintenance-US-0053-aurora-m100.md), AC4. На M100 орбиты пропорциональны образцу от 15 декабря. Центр фрипорта лежит у края отмеченного круга по направлению движения планет. Полёт от 17б до зоны стыковки длится 72 игровых часа.

## Decisions
Сохранить правила [первой главы](../../../../EP-0053-aurora-chapter-one/Documentation.md) и прежние карты при загрузке.

## Code context
| Файл | Область |
|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0004Tk0001Tests.cs` | Проверить координаты, 72 часа полёта и обе прежние карты |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0002Tests.cs` | Проверить координаты, 72 часа полёта и обе прежние карты |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0008Tk0003Tests.cs` | Проверить координаты, 72 часа полёта и обе прежние карты |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0009Tk0001Tests.cs` | Проверить координаты, 72 часа полёта и обе прежние карты |

## Public API after the change
Без изменения формата сохранений.

## Implementation steps
Проверить координаты, 72 часа полёта и обе прежние карты. Сверить с координатами в сценарии.

## Out of scope
Другие сценарии и баланс топлива.

## Invariants
Путь до стыковки 864 км, расстояние до центра станции 1064 км.

## Tests
Тесты главы EP-0053 клиента и движка. Лимит 300000 мс.

## Definition of Done
AC4 проверен на AuroraV2.

## Self-containment check
Исходный сценарий и область изменений указаны.

## Результат

Выполнено. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/Validation.md) и [кадр M100](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/M100.png). Прошли 65 проверок движка и 111 проверок клиента. Рендер выполнен без нативного окна.
