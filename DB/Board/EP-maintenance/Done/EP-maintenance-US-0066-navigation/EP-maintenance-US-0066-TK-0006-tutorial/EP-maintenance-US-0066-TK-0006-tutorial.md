---
ticket: EP-maintenance-US-0066-TK-0006
story: EP-maintenance-US-0066
stage: done
layer: Engine
---

# Автоматика обходит обучение у станции Авроры

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0018-campaign/EP-0055-US-0018-TK-0001-lesson/EP-0055-US-0018-TK-0001-lesson.md)

## Критерий приёмки

Исключить автоматическое выравнивание до первой стыковки. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Проверка обучения действует до первого причаливания, в том числе при ранней отправке и продолжении приказа.

- `Engine.Tests/Ep0055ReviewTests.AuroraRejectsPrearmedStationMatch` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
