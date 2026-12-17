---
ticket: EP-maintenance-US-0066-TK-0014
story: EP-maintenance-US-0066
stage: done
layer: Client
---

# Уход от угрозы запускается без подтверждения

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0020-escape/EP-0055-US-0020-TK-0004-view/EP-0055-US-0020-TK-0004-view.md)

## Критерий приёмки

Показать направление и риск до отправки. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Перед отправкой выводятся выбранный курс, минимальная дистанция и риск захвата. При потере цели отправка блокируется.

- `Client.Tests/Ep0055ReviewTests.EscapeProposalShowsRiskBeforeDispatch` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
