---
ticket: EP-maintenance-US-0085-TK-0002
story: EP-maintenance-US-0085
stage: done
---

# Проверка сохранения в перелёте

[История](../EP-maintenance-US-0085-navigation-frame-evidence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить состояние карты после сохранения в полёте, у причала и на паузе. Взять доступный с начальным запасом топлива межкластерный маршрут V2, сохранить проверки недостатка топлива.

## Code context

- tests/DeepSpaceSaga.Engine.Tests/FullMapLocalLoadTests.cs
- tests/DeepSpaceSaga.Engine.Tests/MapEnvironmentSaveTests.cs

## Результат

Проверены маршрут между кластерами, загрузка в полёте и после стыковки, приостановленная сессия и сохранение полей, объектов и траекторий.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/ResumeFinalEngine.trx`.
