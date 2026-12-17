---
epic: EP-maintenance
story: EP-maintenance-US-0053-aurora-m100
ticket: EP-maintenance-US-0053-TK-0001-system
title: Масштабировать орбиты и разместить станцию по ходу движения
stage: done
approval_kind: workflow
layer: engine
depends_on: []
files_touched: 5
serves: [AC1]
created: 2026-12-15T12:47:05.126Z
revision: 1
---

# Масштабировать орбиты и разместить станцию по ходу движения

## Why
[История](../EP-maintenance-US-0053-aurora-m100.md), AC1. На M100 орбиты пропорциональны образцу от 15 декабря. Центр фрипорта лежит у края отмеченного круга по направлению движения планет. Полёт от 17б до зоны стыковки длится 72 игровых часа.

## Decisions
Сохранить правила [первой главы](../../../../EP-0053-aurora-chapter-one/Documentation.md) и прежние карты при загрузке.

## Code context
| Файл | Область |
|---|---|
| `src/DeepSpaceSaga.Engine/Scenario/AuroraSystem.cs` | Масштабировать орбиты и разместить станцию по ходу движения |
| `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs` | Масштабировать орбиты и разместить станцию по ходу движения |
| `src/DeepSpaceSaga.Engine/Content/DemoCampaignDefinitions.cs` | Масштабировать орбиты и разместить станцию по ходу движения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Масштабировать орбиты и разместить станцию по ходу движения |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Масштабировать орбиты и разместить станцию по ходу движения |

## Public API after the change
Без изменения формата сохранений.

## Implementation steps
Масштабировать орбиты и разместить станцию по ходу движения. Сверить с координатами в сценарии.

## Out of scope
Другие сценарии и баланс топлива.

## Invariants
Путь до стыковки 864 км, расстояние до центра станции 1064 км.

## Tests
Тесты главы EP-0053 клиента и движка. Лимит 300000 мс.

## Definition of Done
AC1 проверен на AuroraV2.

## Self-containment check
Исходный сценарий и область изменений указаны.

## Результат

Выполнено. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/Validation.md) и [кадр M100](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/M100.png). Прошли 65 проверок движка и 111 проверок клиента. Рендер выполнен без нативного окна.
