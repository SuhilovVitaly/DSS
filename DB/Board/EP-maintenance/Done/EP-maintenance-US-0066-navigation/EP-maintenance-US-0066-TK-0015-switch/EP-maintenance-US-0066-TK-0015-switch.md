---
ticket: EP-maintenance-US-0066-TK-0015
story: EP-maintenance-US-0066
stage: done
layer: Client
---

# Для перехвата и стыковки недоступны помощники времени

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0022-time-assist/EP-0055-US-0022-TK-0004-view/EP-0055-US-0022-TK-0004-view.md)

## Критерий приёмки

Применять переключатели к подтверждаемому запросу. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Переключатели меняют запрос перехвата или стыковки до подтверждения. Проверены обе настройки и границы области ввода.

- `Client.Tests/Ep0055ReviewTests.ProposalSupportsIndependentArrivalToggles` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
