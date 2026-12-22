---
story: EP-maintenance-US-0096-approach-control
ticket: EP-maintenance-US-0096-TK-0003-pause
layer: Client
stage: done
---
# Согласование остановки с картой

[История](../EP-maintenance-US-0096-approach-control.md) · [Правило выбора](../../EP-maintenance-US-0086-approach-wake/EP-maintenance-US-0086-approach-wake.md)

## Code context

GameSessionScreen.cs, NavigationTimingTests.cs, ApproachToThrottleForecastTests.cs

## Проверка

Не продвигать прогноз от старого снимка после подтверждения паузы. Проверить продолжение на всех скоростях без изменения часов движка. Зависит от TK-0002.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
