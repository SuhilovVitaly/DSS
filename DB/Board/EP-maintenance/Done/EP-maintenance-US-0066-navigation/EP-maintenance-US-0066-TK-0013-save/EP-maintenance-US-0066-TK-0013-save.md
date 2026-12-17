---
ticket: EP-maintenance-US-0066-TK-0013
story: EP-maintenance-US-0066
stage: done
layer: Engine
---

# Загрузка принимает несовместимые фазы и оси

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0017-resume/EP-0055-US-0017-TK-0002-compatibility/EP-0055-US-0017-TK-0002-compatibility.md)

## Критерий приёмки

Отклонить повреждённые продолжения до замены мира. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Проверены оси, фаза, тип порта, активный цикл и сохранённые параметры перехвата. Некорректная загрузка не меняет мир.

- `Engine.Tests/Ep0055ReviewTests.RejectCorruptContinuationBeforeReplacingWorld` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
