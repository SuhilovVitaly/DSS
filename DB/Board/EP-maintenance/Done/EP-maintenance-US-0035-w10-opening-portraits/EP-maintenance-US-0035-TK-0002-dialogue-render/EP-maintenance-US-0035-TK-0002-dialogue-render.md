---
ticket: EP-maintenance-US-0035-TK-0002
story: EP-maintenance-US-0035
stage: done
layer: client
files_touched: 3
---

# Отрисовка диалога

Поставлять одиночные кадры W10/Whole и загружать готовые PNG. Слева рисовать исходное изображение, справа отразить только портрет по горизонтали. Проверить два кадра первого диалога, отрисовку капитана и повторное открытие экрана.

## Code context

- `src/DeepSpaceSaga.Client/UI/Portraits/DialoguePortraitComposer.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs`
- `tests/DeepSpaceSaga.Client.Tests/DialogueScreenTests.cs`

## Приёмка

Прогнать связанные тесты первого диалога из корня DSS в headless-режиме. Проверить изменения через `git diff --check`.

Прошли 25 проверок клиента, включая сравнение отрисованных кадров с поставляемыми PNG и проверку повторного открытия экрана. Действующее правило проекта копирует изображения из W10 в выходной каталог. Проверены [первый кадр](D:/DeepSpaceSaga/artifacts/validation/w10-opening/20261208-01a25522/engineer.png), [второй кадр](D:/DeepSpaceSaga/artifacts/validation/w10-opening/20261208-01a25522/scanner.png) и [результаты тестов](D:/DeepSpaceSaga/artifacts/validation/w10-opening/20261208-01a25522/client-final.trx).
