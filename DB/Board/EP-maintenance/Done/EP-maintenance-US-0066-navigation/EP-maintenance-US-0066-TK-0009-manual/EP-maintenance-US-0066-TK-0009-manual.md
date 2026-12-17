---
ticket: EP-maintenance-US-0066-TK-0009
story: EP-maintenance-US-0066
stage: done
layer: Engine Client
---

# Ручное управление после ухода теряет маршрут

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0020-escape/EP-0055-US-0020-TK-0006-restart/EP-0055-US-0020-TK-0006-restart.md)

## Критерий приёмки

Вернуть маршрут явным Resume после смены скорости. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Приказ скорости или курса переносит отложенный маршрут. Возврат остаётся явным.

- `Engine.Tests/Ep0055ReviewTests.EscapeManualSaveAndReturn` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
