---
ticket: EP-maintenance-US-0066-TK-0016
story: EP-maintenance-US-0066
stage: done
layer: Client
---

# Приказ остановки скрывает необходимость повторного захода

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0005-goto/EP-0055-US-0005-TK-0004-show-goto/EP-0055-US-0005-TK-0004-show-goto.md)

## Критерий приёмки

Показать предупреждение до подтверждения. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

В черновике остановки выводится локализованное предупреждение при превышении тормозного пути.

- `Client.Tests/Ep0055ReviewTests.DraftWarnsOnlyForUnavoidableOvershoot` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
