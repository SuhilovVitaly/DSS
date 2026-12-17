---
ticket: EP-maintenance-US-0066-TK-0007
story: EP-maintenance-US-0066
stage: done
layer: Motion Engine Client
---

# Прогноз одиночного пролёта расходится с циклом двигателя

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0004-pass/EP-0055-US-0004-TK-0004-pass-input/EP-0055-US-0004-TK-0004-pass-input.md)

## Критерий приёмки

Сравнить время входа в точку позади корабля и траекторию. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Черновик и активный прогноз используют фазы разворота, прямые участки и первое пересечение. Контрольное время составляет 121 083 мс.

- `Engine.Tests/Ep0055ReviewTests.BehindPassFirstEntry` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
- `Client.Tests/Ep0055ReviewTests.BehindPassMatchesEngineEntry` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
