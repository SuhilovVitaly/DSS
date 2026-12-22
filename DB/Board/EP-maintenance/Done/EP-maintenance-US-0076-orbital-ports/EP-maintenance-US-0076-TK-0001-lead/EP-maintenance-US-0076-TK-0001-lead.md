---
ticket: EP-maintenance-US-0076-TK-0001
story: EP-maintenance-US-0076
stage: done
---

# Рассчитать вход в зону станции за горизонтом одних суток

[История](../EP-maintenance-US-0076-orbital-ports.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Для AutoDock учесть движение станции и время на разворот. Проверить ближнюю орбиту и удалённый кластер. Сохранить предел 600 с для обычного перехвата.

## Code context

- src/DeepSpaceSaga.Motion/DockPlan.cs

- src/DeepSpaceSaga.Motion/CoastIntercept.cs
- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/PortGuidance.cs
- tests/DeepSpaceSaga.Motion.Tests/OrbitalPortTests.cs

## Результат

Ограничение в сутки снято для более медленной станции. Для двух направлений поворота поиск начинается со времени прямого перехвата. Контроллер в зоне сохраняет незаконченный шаг.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/PortMotion.trx`.
