---
ticket: EP-maintenance-US-0035-TK-0003
story: EP-maintenance-US-0035
stage: done
layer: client
files_touched: 2
---

# Нижний край диалоговых портретов

На экране диалога под костюмом Астрид видна полоса фона. Совместить нижнюю видимую строку каждого портрета с внутренней кромкой рамки. Сохранить масштаб, горизонтальное центрирование, отражение правого участника и подписи. Определять границу при загрузке портрета.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs`
- `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs`

## Приёмка

Проверить оба кадра пролога, нижний ряд пикселей фигур, область рамки и отображение прежних портретов в headless-тестах клиента.

Прошла 21 проверка клиента. Сравнение пикселей подтвердило совмещение костюма с нижней внутренней строкой рамки у Астрид и Веры на обеих сторонах диалога. [Кадр инженера](D:/DeepSpaceSaga/artifacts/validation/dialogue-portrait-bottom/20261208-01a25522/engineer.png), [кадр оператора сканера](D:/DeepSpaceSaga/artifacts/validation/dialogue-portrait-bottom/20261208-01a25522/scanner.png), [тесты](D:/DeepSpaceSaga/artifacts/validation/dialogue-portrait-bottom/20261208-01a25522/dialogue.trx).
