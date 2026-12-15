---
epic: EP-maintenance
story: EP-maintenance-US-0053-aurora-m100
ticket: EP-maintenance-US-0053-TK-0003-map
title: Настроить M100 и разделить соседние указатели
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0053-TK-0001-system]
files_touched: 5
serves: [AC3]
created: 2026-12-15T12:47:05.126Z
revision: 1
---

# Настроить M100 и разделить соседние указатели

## Why
[История](../EP-maintenance-US-0053-aurora-m100.md), AC3. На M100 орбиты пропорциональны образцу от 15 декабря. Центр фрипорта лежит у края отмеченного круга по направлению движения планет. Полёт от 17б до зоны стыковки длится 72 игровых часа.

## Decisions
Сохранить правила [первой главы](../../../../EP-0053-aurora-chapter-one/Documentation.md) и прежние карты при загрузке.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Client/UI/TacticalMapSettings.cs` | Настроить M100 и разделить соседние указатели |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Настроить M100 и разделить соседние указатели |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Настроить M100 и разделить соседние указатели |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0008Tk0004Tests.cs` | Настроить M100 и разделить соседние указатели |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0009Tk0003Tests.cs` | Настроить M100 и разделить соседние указатели |

## Public API after the change
Без изменения формата сохранений.

## Implementation steps
Настроить M100 и разделить соседние указатели. Сверить с координатами в сценарии.

## Out of scope
Другие сценарии и баланс топлива.

## Invariants
Путь до стыковки 864 км, расстояние до центра станции 1064 км.

## Tests
Тесты главы EP-0053 клиента и движка. Лимит 300000 мс.

## Definition of Done
AC3 проверен на AuroraV2.

## Self-containment check
Исходный сценарий и область изменений указаны.

## Результат

Выполнено. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/Validation.md) и [кадр M100](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/M100.png). Прошли 65 проверок движка и 111 проверок клиента. Рендер выполнен без нативного окна.
