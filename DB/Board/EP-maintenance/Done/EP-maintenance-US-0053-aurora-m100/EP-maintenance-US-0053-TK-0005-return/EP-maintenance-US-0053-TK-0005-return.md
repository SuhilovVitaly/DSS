---
epic: EP-maintenance
story: EP-maintenance-US-0053-aurora-m100
ticket: EP-maintenance-US-0053-TK-0005-return
title: Проверить возврат к 17б и стоимость маршрутов
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0053-TK-0001-system]
files_touched: 4
serves: [AC5]
created: 2026-12-15T12:47:05.126Z
revision: 1
---

# Проверить возврат к 17б и стоимость маршрутов

## Why
[История](../EP-maintenance-US-0053-aurora-m100.md), AC5. На M100 орбиты пропорциональны образцу от 15 декабря. Центр фрипорта лежит у края отмеченного круга по направлению движения планет. Полёт от 17б до зоны стыковки длится 72 игровых часа.

## Decisions
Сохранить правила [первой главы](../../../../EP-0053-aurora-chapter-one/Documentation.md) и прежние карты при загрузке.

## Code context
| Файл | Область |
|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs` | Проверить возврат к 17б и стоимость маршрутов |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0019Tk0002Tests.cs` | Проверить возврат к 17б и стоимость маршрутов |
| `tests/DeepSpaceSaga.Engine.Tests/Aurora/Ep0053Us0022Tk0002Tests.cs` | Проверить возврат к 17б и стоимость маршрутов |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0020Tk0002Tests.cs` | Проверить возврат к 17б и стоимость маршрутов |

## Public API after the change
Без изменения формата сохранений.

## Implementation steps
Проверить возврат к 17б и стоимость маршрутов. Сверить с координатами в сценарии.

## Out of scope
Другие сценарии и баланс топлива.

## Invariants
Путь до стыковки 864 км, расстояние до центра станции 1064 км.

## Tests
Тесты главы EP-0053 клиента и движка. Лимит 300000 мс.

## Definition of Done
AC5 проверен на AuroraV2.

## Self-containment check
Исходный сценарий и область изменений указаны.

## Результат

Выполнено. [Отчёт](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/Validation.md) и [кадр M100](D:/DeepSpaceSaga/artifacts/validation/aurora-m100/1797338825126/M100.png). Прошли 65 проверок движка и 111 проверок клиента. Рендер выполнен без нативного окна.
