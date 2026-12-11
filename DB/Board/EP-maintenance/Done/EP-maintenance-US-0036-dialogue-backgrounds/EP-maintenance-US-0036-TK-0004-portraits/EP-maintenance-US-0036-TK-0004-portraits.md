---
ticket: EP-maintenance-US-0036-TK-0004
story: EP-maintenance-US-0036
stage: done
layer: client
files_touched: 2
---

# Отрисовка фона обоих собеседников

Фон заполняет внутреннюю часть рамки под портретом каждого участника. По умолчанию использовать background-command-deck.png. Проверить оба кадра, прозрачные области, зеркалирование персонажа справа, нижнюю границу и повторное открытие.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs`
- `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs`

## Приёмка

Проверить передачу настройки из JSON до экрана на реальных данных пролога и штатный фон у диалога с пропущенным полем.

Прошли [22 теста клиента](D:/DeepSpaceSaga/artifacts/validation/dialogue-background/20261208-01a25522/Client.trx), включая фон по умолчанию, смену фона и сравнение пикселей обоих портретных окон.
