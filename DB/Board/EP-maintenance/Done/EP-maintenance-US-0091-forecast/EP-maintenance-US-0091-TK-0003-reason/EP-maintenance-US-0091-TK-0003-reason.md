---
story: EP-maintenance-US-0091-forecast
ticket: EP-maintenance-US-0091-TK-0003-reason
stage: done
layer: Client
depends_on: []
---
# Согласовать состояние недостижимости с новым прогнозом прибытия.

[История](../EP-maintenance-US-0091-forecast.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

GameSessionScreen.NavigationHints.cs, SolarProjectionTests.cs

## Проверка

На seq50 подсказка согласована с расчётом 141,751 с. На seq117 без решения состояние недоступности сохранено. На семи снимках при семи режимах нет мигания на паузе в проверке состояния клиента.

Сводка проверок в истории.
